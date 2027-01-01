using System.Globalization;
using System.Reflection;
using System.Runtime;
using Common.Database;
using Common.Messaging;
using Common.Resources.Config;
using Common.Resources.World;
using Common.Resources.Xml;
using Common.Utilities;
using GameServer.Game;
using GameServer.Game.Chat.Commands;
using GameServer.Game.Entities.Behaviors;
using GameServer.Game.Network;
using GameServer.Messaging;
using GameServer.Utilities;

namespace GameServer;

public class Program {
    private static readonly Logger _log = new(typeof(Program));

    public static readonly Guid Guid = Guid.NewGuid();

    // From VERSION.txt, see Version.targets
    public static readonly string Version = Assembly.GetExecutingAssembly()
        .GetCustomAttribute<AssemblyInformationalVersionAttribute>()!
        .InformationalVersion;
    
    public static IAccountServerRpc AccountServerRpc { get; private set; }
    
    public static async Task Main(string[] args) {
        Console.Title = $"Alloy Server v{Version} - GameServer";
        Thread.CurrentThread.CurrentCulture = CultureInfo.InvariantCulture;
        
        AppDomain.CurrentDomain.UnhandledException += UnhandledException;
        AppDomain.CurrentDomain.ProcessExit += (s, e) => OnShutdownAsync().GetAwaiter().GetResult(); // The process ends once the handler returns
        
        // Network callbacks run on the thread pool, which is slow to add threads when lots of players connect at once
        ThreadPool.SetMinThreads(Environment.ProcessorCount * 2, Environment.ProcessorCount * 2);

        var config = GameServerConfig.Config;
        using (var timer = new EasyTimer(LogLevel.Info, "Starting server...", $"Listening on port {config.Port} ([TIME])")) {
            EnumUtils.Load();
            XmlLibrary.Load(config.XmlsDir);
            MerchantsLibrary.Load(config.MerchantsDir);
            WorldLibrary.Load(config.WorldsDir);
            BehaviorLibrary.Load();
            CommandManager.Load();

            (_, AccountServerRpc) = await IpcClient.ConnectAsync(new GameServerRpcHandler(), TaskUtils.Timeout(5));
            await AccountServerRpc.GameServerConnected(Guid);
            _log.Info($"[RPC] Connected to AccountServer. GUID: {Guid}");
            
            DbClient.Load(DatabaseConfig.Config.DbFile);
            DbClient.ReleaseAccountLocks();

            RealmManager.Init();

            // Start the socket server to accept and manage TCP connections
            SocketServer.Start(config.Port, config.MaxPlayers);
        }

        if (config.Profiler)
            TickProfiler.Enable();

        // Avoids collections that stop the game until they go through everything in memory. Costs some memory, and they can
        // still happen when the computer is running out of it
        GCSettings.LatencyMode = GCLatencyMode.SustainedLowLatency;

        GameLogic.Run(config.MsPT);
    }
    
    private static async Task OnShutdownAsync()
    {
        Console.WriteLine("Saving players...");
        foreach (var (_, user) in RealmManager.Users) {
            try {
                user.GameInfo.Save();
            }
            catch (Exception ex) {
                _log.Error($"Failed to save user {user.Id}: {ex}");
            }
        }

        Console.WriteLine("Stopping database...");
        
        await DbClient.Dispose();
        
        Console.WriteLine("Database closed cleanly.");
        Logger.Flush(); // Anything that failed above
    }
    
    private static void UnhandledException(object sender, UnhandledExceptionEventArgs args) {
        _log.Fatal(args.ExceptionObject);
    }
}