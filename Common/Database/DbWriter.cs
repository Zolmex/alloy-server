using System;
using System.Threading;
using System.Threading.Channels;
using System.Threading.Tasks;
using Common.Database.Models;

namespace Common.Database;

public static class DbWriter<T> where T : class {
    private static readonly Channel<(T Model, TaskCompletionSource<bool> Written)> _channel =
        Channel.CreateUnbounded<(T, TaskCompletionSource<bool>)>();
    private static Task _processingTask;
    
    public static void Init() {
        _processingTask = Task.Factory.StartNew(
            ProcessAsync,
            CancellationToken.None,
            TaskCreationOptions.LongRunning,
            TaskScheduler.Default).Unwrap();
    }
    
    private static async Task ProcessAsync()
    {
        var collection = DbClient.DbCon.GetCollection<T>();

        // Continuously consume queued database writes off the main thread
        await foreach (var (item, written) in _channel.Reader.ReadAllAsync())
        {
            try
            {
                collection.Upsert(item);
                written?.TrySetResult(true);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Failed to save item to database. {ex.Message}");
                written?.TrySetResult(false);
            }
        }
    }

    public static async Task WriteAsync(T model) {
        await _channel.Writer.WriteAsync((model, null));
    }

    // Finishes once the model can be read back. Returns false if it couldn't be saved
    public static async Task<bool> WriteAndWaitAsync(T model) {
        var written = new TaskCompletionSource<bool>(TaskCreationOptions.RunContinuationsAsynchronously);
        await _channel.Writer.WriteAsync((model, written));
        return await written.Task;
    }
    
    public static async Task StopAsync()
    {
        _channel.Writer.Complete();
        await _processingTask;
    }
}