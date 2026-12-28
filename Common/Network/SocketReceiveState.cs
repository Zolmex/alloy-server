using System;
using System.Buffers;
using System.Net.Sockets;
using System.Threading;

namespace Common.Network;

public class SocketReceiveState : IDisposable {
    private const int MAX_PACKET_SIZE = 0x1000000; // Only test maps are this big, see Hello

    private readonly int _bufferSize;
    private byte[] _buffer;
    private int _bytesAvailable;
    private int _bytesRead;

    public SocketReceiveState(int bufferSize) {
        // Rent memory from the shared pool
        _bufferSize = bufferSize;
        _buffer = ArrayPool<byte>.Shared.Rent(bufferSize);
    }

    public void Dispose() {
        // Return the buffer to the pool for other connections to use
        var buf = Interlocked.Exchange(ref _buffer, null);
        if (buf != null)
            ArrayPool<byte>.Shared.Return(buf);
    }

    public void Reset() {
        _bytesAvailable = 0;
        _bytesRead = 0;
        Shrink();
    }

    // Connections that sent something big don't keep the memory for it
    private void Shrink() {
        if (_buffer != null && _buffer.Length > _bufferSize * 2) // The pool can give a bigger one than what was asked for
            ReplaceBuffer(_bufferSize);
    }

    private void ReplaceBuffer(int size) {
        var buffer = ArrayPool<byte>.Shared.Rent(size);
        Buffer.BlockCopy(_buffer, _bytesRead, buffer, 0, _bytesAvailable);
        ArrayPool<byte>.Shared.Return(_buffer);
        _buffer = buffer;
        _bytesRead = 0;
    }

    public void PrepareSAEA(SocketAsyncEventArgs args) {
        if (_bytesRead > 0) {
            if (_bytesAvailable > 0)
                Buffer.BlockCopy(_buffer, _bytesRead, _buffer, 0, _bytesAvailable);
            _bytesRead = 0;
        }

        // Follows what was actually received and not the length of the packet, anyone can send a big number
        if (_bytesAvailable == _buffer.Length)
            ReplaceBuffer(_buffer.Length * 2);
        else if (_bytesAvailable == 0)
            Shrink();

        args.SetBuffer(_buffer, _bytesAvailable, _buffer.Length - _bytesAvailable);
    }

    public void OnDataReceived(int count) {
        _bytesAvailable += count; // Total bytes pending to read
        // Console.WriteLine($"RECEIVED {count} BYTES");
    }

    // Returns true when a whole packet is buffered. The length prefix comes from the client, so a bad one is
    // reported through 'malformed' instead of throwing on a network thread
    public bool PacketReady(out bool malformed) {
        malformed = false;
        if (_bytesAvailable < 4)
            return false;

        var span = _buffer.AsSpan(_bytesRead, _bytesAvailable);
        var rdr = new SpanReader(span);

        var length = rdr.ReadInt32();

        if (length < 5 || length > MAX_PACKET_SIZE) {
            malformed = true;
            return false;
        }

        return length <= _bytesAvailable;
    }

    public byte ReadPacket(out SpanReader bodyReader) {
        var span = _buffer.AsSpan(_bytesRead, _bytesAvailable);
        var rdr = new SpanReader(span);

        var length = rdr.ReadInt32();
        var packetId = rdr.ReadByte();

        _bytesAvailable -= length;
        _bytesRead += length;
        if (_bytesAvailable == 0)
            _bytesRead = 0;

        bodyReader = new SpanReader(span.Slice(5, length - 5));

        return packetId;
    }
}