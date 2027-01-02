#region

using System;
using System.IO;
using System.Xml.Linq;
using Common.Utilities;

#endregion

namespace Common.Resources.Config;

public class GameServerConfig {
    private const string ConfigFile = "Resources/Config/Data/gameServerConfig.xml";

    private static GameServerConfig _config;

    public GameServerConfig(XElement e) {
        BehaviorsDir = e.GetValue<string>("BehaviorsDir");
        XmlsDir = e.GetValue<string>("XmlsDir");
        MerchantsDir = e.GetValue<string>("MerchantsDir");
        WorldsDir = e.GetValue<string>("WorldsDir");
        Port = e.GetValue<int>("Port");
        // GAME_SERVER_ADDRESS from the environment (Docker reads it from .env) wins over
        // the config file, during development there is no .env and the file value is used
        var address = Environment.GetEnvironmentVariable("GAME_SERVER_ADDRESS");
        Address = string.IsNullOrWhiteSpace(address) ? e.GetValue<string>("Address") : address.Trim();
        ServerName = e.GetValue<string>("ServerName");
        TPS = e.GetValue<int>("TPS");
        MsPT = 1000 / TPS;
        MaxPlayers = e.GetValue<int>("MaxPlayers");
        MaxClientsPerIP = e.GetValue<int>("MaxClientsPerIP");
        AdminOnly = e.HasElement("AdminOnly");
        RealmCount = e.GetValue<int>("RealmCount");
        Profiler = e.HasElement("Profiler");
    }

    public static GameServerConfig Config
        => _config ??= Load();

    public string BehaviorsDir { get; private set; }
    public string XmlsDir { get; private set; }
    public string MerchantsDir { get; private set; }
    public string WorldsDir { get; private set; }
    public int Port { get; private set; }
    public string Address { get; private set; }
    public string ServerName { get; private set; }
    public int TPS { get; }
    public int MsPT { get; private set; }
    public int MaxPlayers { get; private set; }
    public int MaxClientsPerIP { get; private set; }
    public bool AdminOnly { get; private set; }
    public int RealmCount { get; private set; }
    public bool Profiler { get; private set; } // Logs how long each system takes to tick

    private static GameServerConfig Load() {
        return new GameServerConfig(XElement.Parse(File.ReadAllText(ConfigFile)));
    }
}