using Common.Resources.Config;
using Common.Resources.World;

namespace GameServer.Game.Worlds.Logic;

// Made from the map editor
public class TestWorld : World {
    public override bool SavesProgress => false;

    public TestWorld(string owner, string mapJson)
        : base(0, 0, WorldLibrary.WorldConfigs["Test"], new MapData(mapJson, $"{owner}'s test map")) {
        DisplayName = $"{owner}'s Test World";

        // Keep a copy of the map
        var dir = Path.Combine(GameServerConfig.Config.WorldsDir, "testMaps");
        Directory.CreateDirectory(dir);
        File.WriteAllText(Path.Combine(dir, $"{owner}_{DateTime.Now.Ticks}.jm"), mapJson);
    }
}
