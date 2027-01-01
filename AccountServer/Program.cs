#region

using System;
using System.Collections.Specialized;
using System.Globalization;
using System.IO;
using System.Net;
using System.Reflection;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Web;
using AccountServer.Handlers;
using AccountServer.Messaging;
using Common.Database;
using Common.Database.Models;
using Common.Messaging;
using Common.Resources.Config;
using Common.Resources.Xml;
using Common.Utilities;

#endregion

namespace AccountServer;

internal class Program {
    private static readonly Logger Log = new(typeof(Program));

    private static async Task Main(string[] args) {
        ThreadPool.SetMinThreads(1000, 1000);

        var version = Assembly.GetExecutingAssembly()
            .GetCustomAttribute<AssemblyInformationalVersionAttribute>()?
            .InformationalVersion;
        Console.Title = $"Alloy Server v{version} - AccountServer";
        Thread.CurrentThread.CurrentCulture = CultureInfo.InvariantCulture;

        AppDomain.CurrentDomain.UnhandledException += UnhandledException;

        if (args.Length > 0) { // Runs a command instead of the server
            RunCommand(args);
            return;
        }

        var listener = new HttpListener();
        var config = AppEngineConfig.Config;
        using (var timer = new EasyTimer(LogLevel.Info, "Starting server...",
                   $"Listening on {config.Address + ":" + config.Port} ({EasyTimer.Time})")) {
            // Before anything else: this fails if there's another one running, and that one shouldn't lose its RPC pipe or account locks.
            // Requests wait until the rest is ready
            listener.Prefixes.Add($"http://{config.Address}:{config.Port}/");
            if (config.Address is not ("127.0.0.1" or "*")) // So this machine can always use it as well
                listener.Prefixes.Add($"http://127.0.0.1:{config.Port}/");
            listener.Start();

            EnumUtils.Load();
            RequestHandler.Load();
            XmlLibrary.Load(config.XmlsDir);

            _ = IpcServer.StartAsync<AccServerRpcHandler>();
            DbClient.Load(DatabaseConfig.Config.DbFile);

            ReleaseLocks(); // Release all account locks at startup
        }

        var semaphore = new SemaphoreSlim(200);

        while (true) {
            HttpListenerContext context;
            try {
                context = await listener.GetContextAsync(); // non-blocking — frees the loop immediately
            }
            catch (HttpListenerException) {
                break; // listener was stopped (e.g. on shutdown)
            }

            await semaphore.WaitAsync();

            _ = Task.Run(async () => {
                try {
                    await HandleRequestAsync(context);
                }
                finally {
                    semaphore.Release();
                }
            });
        }
    }

    private static void RunCommand(string[] args) {
        if (args.Length != 2 || args[0] is not ("--admin" or "--remove-admin")) {
            Console.WriteLine("Usage: --admin {account name} or --remove-admin {account name}");
            return;
        }

        var isAdmin = args[0] == "--admin";
        var name = args[1];
        DbClient.Load(DatabaseConfig.Config.DbFile);

        using (DbClient.DbCon) {
            var acc = DbClient.Accounts.FindOne(i => i.Name == name);
            if (acc == null) {
                Console.WriteLine($"There's no account called '{name}' in {Path.GetFullPath(DatabaseConfig.Config.DbFile)}");
                return;
            }

            acc.IsAdmin = isAdmin;
            DbClient.Accounts.Update(acc);
            Console.WriteLine(isAdmin ? $"{acc.Name} is now an admin." : $"{acc.Name} is not an admin anymore.");

            // The GameServer has its own copy while they're playing, and saves it over this one
            Console.WriteLine("If they were in game, this won't last. Close their client and run it again.");
        }
    }

    private static void ReleaseLocks() {
        DbClient.Accounts.UpdateMany(acc => new Account { LockOwner = Guid.Empty }, acc => true);
    }

    private static async Task HandleRequestAsync(HttpListenerContext context) {
        var request = context.Request.Url.LocalPath;
        var ip = GetContextIP(context);

        if (!RequestHandler.Exists(request)) {
            Log.Warn($"Unknown request '{request}' from '{ip}'");
            try {
                context.Response.Close();
            }
            catch { }

            return;
        }

        Log.Debug($"Received '{request}' from '{ip}'");

        NameValueCollection query;
        try {
            using var inputStream = context.Request.InputStream;
            using var reader = new StreamReader(inputStream, Encoding.UTF8);
            query = HttpUtility.ParseQueryString(await reader.ReadToEndAsync());
        }
        catch (HttpListenerException) {
            return;
        }

        var response = await RequestHandler.Handle(request, ip, query);
        response ??= "<Error>Internal error.</Error>";

        try {
            var data = Encoding.UTF8.GetBytes(response);
            context.Response.ContentType = "text/*";
            await context.Response.OutputStream.WriteAsync(data, 0, data.Length);
            context.Response.Close();
        }
        catch (HttpListenerException) { }
    }

    private static void UnhandledException(object sender, UnhandledExceptionEventArgs args) {
        Log.Fatal(args.ExceptionObject);
    }

    // Set in compose.yaml. Without Cloudflare in front, anyone could send that header with any IP
    private static readonly bool BehindCloudflare = Environment.GetEnvironmentVariable("BEHIND_CLOUDFLARE") == "true";

    private static string GetContextIP(HttpListenerContext context) {
        if (BehindCloudflare && context.Request.Headers["CF-Connecting-IP"] is { } ip)
            return ip;
        return context.Request.RemoteEndPoint.ToString().Split(':')[0];
    }
}