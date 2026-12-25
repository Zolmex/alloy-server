using System;
using System.Buffers;
using System.IO;
using System.Net.Sockets;
using System.Threading;
using Common.Utilities;

namespace Common.Network;

public class SocketSendState : IDisposable {
    // Buffers start small and grow by GROWTH_FACTOR on demand, so there's at most 3 resizes until the limit
    private const int INITIAL_BUFFER_SIZE = 0x10000;
    private const int MAX_BUFFER_SIZE = 0x400000;
    private const int GROWTH_FACTOR = 4;

    private static readonly Logger _log = new(typeof(SocketSendState));

    // Set by the game thread and cleared by the network one. Has to be the last write of whoever changes it, since it
    // hands over the send buffer
    private volatile bool _pending;
    private byte[] _sendBuffer;
    private int _sendLength;
    private int _sendOffset;
    private byte[] _writeBuffer;

    private int _writeLength;

    public SocketSendState() {
        _sendBuffer = ArrayPool<byte>.Shared.Rent(INITIAL_BUFFER_SIZE);
        _writeBuffer = ArrayPool<byte>.Shared.Rent(INITIAL_BUFFER_SIZE);
    }

    public void Dispose() {
        // Return the buffer to the pool for other connections to use
        var buf = Interlocked.Exchange(ref _sendBuffer, null);
        if (buf != null)
            ArrayPool<byte>.Shared.Return(buf);
        buf = Interlocked.Exchange(ref _writeBuffer, null);
        if (buf != null)
            ArrayPool<byte>.Shared.Return(buf);
    }

    public void Reset() {
        _writeLength = 0;
        _sendLength = 0;
        _sendOffset = 0;
        _pending = false;

        ShrinkBuffer(ref _sendBuffer);
        ShrinkBuffer(ref _writeBuffer);
    }

    public void WritePacket<T>(in T pkt, byte pktId) where T : IWritable, allows ref struct {
        var start = _writeLength;

        while (true) {
            try {
                var writer = new SpanWriter(_writeBuffer.AsSpan());
                writer.Position = start + 5; // Leave space for the header

                pkt.Write(ref writer);

                var end = writer.Position;
                writer.Position = start;
                writer.Write(end - start);
                writer.Write(pktId);

                _writeLength = end;
                return;
            }
            // SpanWriter throws different exceptions depending on the value that didn't fit
            catch (Exception e) when (e is ArgumentException or IndexOutOfRangeException or InternalBufferOverflowException) {
                if (_writeBuffer.Length >= MAX_BUFFER_SIZE) {
                    _log.Error($"Dropped packet {pktId}, it doesn't fit in the send buffer ({start}/{_writeBuffer.Length} bytes used): {e}");
                    return;
                }
            }

            GrowBuffer(ref _writeBuffer, start);
        }
    }

    private static void GrowBuffer(ref byte[] buffer, int usedLength) {
        var newBuffer = ArrayPool<byte>.Shared.Rent(Math.Min(buffer.Length * GROWTH_FACTOR, MAX_BUFFER_SIZE));
        buffer.AsSpan(0, usedLength).CopyTo(newBuffer);
        ArrayPool<byte>.Shared.Return(buffer);
        buffer = newBuffer;
    }

    // Don't let idle connections hold on to big buffers
    private static void ShrinkBuffer(ref byte[] buffer) {
        if (buffer == null || buffer.Length <= INITIAL_BUFFER_SIZE)
            return;

        ArrayPool<byte>.Shared.Return(buffer);
        buffer = ArrayPool<byte>.Shared.Rent(INITIAL_BUFFER_SIZE);
    }

    public bool TryBeginSend(SocketAsyncEventArgs args) {
        if (_pending)
            return false;

        if (_writeLength == 0)
            return false;

        var tmp = _sendBuffer;
        _sendBuffer = _writeBuffer;
        _writeBuffer = tmp;

        _sendLength = _writeLength;
        _writeLength = 0;
        _sendOffset = 0;

        args.SetBuffer(_sendBuffer, 0, _sendLength);

        _pending = true;
        return true;
    }

    public bool OnDataSent(SocketAsyncEventArgs args) // If all bytes were transferred, lastvalidindex will be 0 again
    {
        _sendOffset += args.BytesTransferred;

        if (_sendOffset < _sendLength) {
            // continue sending remaining bytes
            args.SetBuffer(_sendBuffer, _sendOffset, _sendLength - _sendOffset);
            return true; // continue send
        }

        // done
        _sendLength = 0;
        _sendOffset = 0;

        _pending = false;
        return false;
    }
}