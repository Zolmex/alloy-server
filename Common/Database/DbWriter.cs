using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Channels;
using System.Threading.Tasks;
using Common.Database.Models;
using LiteDB;

namespace Common.Database;

public static class DbWriter<T> where T : class {
    private const int MAX_BATCH = 100; // The other server has to wait for its turn to use the database in the meantime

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

        var batch = new List<(T Model, TaskCompletionSource<bool> Written)>(MAX_BATCH);

        // Continuously consume queued database writes off the main thread
        while (await _channel.Reader.WaitToReadAsync()) {
            while (batch.Count < MAX_BATCH && _channel.Reader.TryRead(out var write))
                batch.Add(write);

            WriteBatch(collection, batch);
            batch.Clear();
        }
    }

    // The database file is opened and closed for each write, so it's a lot faster to do many at once
    private static void WriteBatch(ILiteCollection<T> collection, List<(T Model, TaskCompletionSource<bool> Written)> batch) {
        if (batch.Count > 1) {
            try {
                collection.Upsert(batch.Select(i => i.Model));
                foreach (var (_, written) in batch)
                    written?.TrySetResult(true);
                return;
            }
            catch (Exception ex) { // None of them were saved, one by one only the ones with problems will fail
                Console.WriteLine($"Failed to save {batch.Count} items to database, trying one by one. {ex.Message}");
            }
        }

        foreach (var (item, written) in batch) {
            try {
                collection.Upsert(item);
                written?.TrySetResult(true);
            }
            catch (Exception ex) {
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