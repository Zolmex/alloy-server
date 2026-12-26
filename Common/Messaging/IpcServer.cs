using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.IO;
using System.IO.Pipes;
using System.Threading;
using System.Threading.Tasks;
using Common.Utilities;
using StreamJsonRpc;

namespace Common.Messaging;

public class IpcServer {
    public const string PIPE_NAME = "alloy_rpc";
    
    private static readonly Logger _log = new Logger(typeof(IpcServer));
    
    public static readonly ConcurrentDictionary<Guid, IGameServerRpc> Clients = new();

    public static async Task StartAsync<THandler>(CancellationToken ct = default) where THandler : IAccountServerHandler, new() {
        _log.Info($"[RPC] Starting IpcServer at pipe '{PIPE_NAME}'...");
        
        while (!ct.IsCancellationRequested)
        {
            // Named Pipe streams are single-use per connection.
            // Create a new stream for each incoming client.
            var pipeServer = new NamedPipeServerStream(
                PIPE_NAME,
                PipeDirection.InOut,
                NamedPipeServerStream.MaxAllowedServerInstances,
                PipeTransmissionMode.Byte,
                PipeOptions.Asynchronous);

            await pipeServer.WaitForConnectionAsync(ct);

            // Handle connection in background so the loop can accept new clients
            _ = HandleClientConnectionAsync<THandler>(pipeServer, ct);
        }
    }
    
    public static async Task<int> GetPlayerCountAsync() {
        var count = 0;
        foreach (var (guid, gameServer) in Clients) {
            try {
                var info = await gameServer.GetGameServer().WaitAsync(TimeSpan.FromSeconds(1));
                count += info.PlayerCount;
            }
            catch (Exception ex) { // Shouldn't keep anyone from getting the server list
                _log.Warn($"[RPC] GameServer {guid} didn't return its player count: {ex.Message}");
            }
        }

        return count;
    }

    // For players that just left the game
    public static async Task WaitForSaveAsync(int accountId) {
        foreach (var (guid, gameServer) in Clients) {
            try {
                await gameServer.WaitForSave(accountId).WaitAsync(TimeSpan.FromSeconds(2));
            }
            catch (Exception ex) { // What's in the database is better than nothing
                _log.Warn($"[RPC] GameServer {guid} didn't finish saving account {accountId}: {ex.Message}");
            }
        }
    }

    // While they're in game, the GameServer has its own copy of the account and would save it over ours.
    // Null if they aren't in any
    public static async Task<T?> ChangeInGameAsync<T>(Func<IGameServerRpc, Task<T?>> change) where T : struct {
        foreach (var gameServer in Clients.Values) {
            var status = await change(gameServer);
            if (status != null)
                return status;
        }

        return null;
    }

    private static async Task HandleClientConnectionAsync<THandler>(NamedPipeServerStream pipeStream, CancellationToken cancellationToken) where THandler : IAccountServerHandler, new() {
        await using (pipeStream)
        {
            // Bind for incoming calls from GameServer
            var handler = new THandler();
            var jsonRpc = new JsonRpc(pipeStream);
            jsonRpc.AddLocalRpcTarget<IAccountServerRpc>(handler, null);
            
            var gameServerProxy = jsonRpc.Attach<IGameServerRpc>();
            handler.Attach(gameServerProxy);

            jsonRpc.StartListening();

            // Completion waits until the client disconnects or the pipe breaks
            await jsonRpc.Completion;

            handler.Close();
            _log.Info($"[RPC] GameServer {handler.ServerId} has disconnected.");
        }
    }
}