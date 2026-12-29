using System;
using Common;
using Common.Game;
using Common.Resources.World;
using Common.Structs;
using Common.Utilities;
using Common.Utilities.Collections;
using GameServer.Game.Network;
using GameServer.Game.Worlds;
using GameServer.Game.Worlds.Logic;

namespace GameServer.Game.Entities.Components;

public struct PortalData : IEntityIdentifiable, IDisposable {
    private static readonly Logger _log = new(typeof(PortalData));

    public EntityId Id { get; set; }

    public bool DisplayPlayerCount;
    public bool Disabled;
    
    private readonly World _world;
    private readonly WorldConfig _config; // Not set for realm portals, they're linked to an existing world
    private readonly bool _anyRealm; // The way out of a dungeon
    private World _worldLink;
    
    public PortalData(World world, ref Entity en) {
        Id = en.Id;
        _world = world;

        if (en.Desc.RealmPortal || en.Desc.DungeonName == null) {
            _anyRealm = world is not Nexus && (en.Desc.RealmPortal || en.Desc.ObjectId.Contains("Cowardice"));
            return;
        }

        if (!WorldLibrary.WorldConfigs.TryGetValue(en.Desc.DungeonName, out _config))
            _log.Error($"World '{en.Desc.DungeonName}' not found ({en.Desc.ObjectId})");
    }

    public void LinkTo(World worldLink) {
        _worldLink = worldLink;
    }

    // Worlds are created the first time someone uses the portal
    public World GetWorldInstance(User user) {
        if (_worldLink is { Deleted: false })
            return _worldLink;
        if (_anyRealm)
            return RealmManager.GetOpenRealms().FirstOrDefault(i => !IsFull(i));
        if (_config.Name == null)
            return null;

        var world = RealmManager.GetWorld(_config, user);
        if (world is not (Vault or GuildHall)) // These depend on who's using the portal
            _worldLink = world;
        return world;
    }

    // Worlds without a player limit have it set to -1
    public static bool IsFull(World world) {
        return world.Config.MaxPlayers > 0 && world.Users.Count >= world.Config.MaxPlayers;
    }

    private bool IsUsable() {
        if (Disabled)
            return false;
        if (_worldLink is { Deleted: false })
            return !IsFull(_worldLink);
        return _anyRealm || _config.Name != null; // The world gets found or created when someone enters
    }

    public void Tick(ref RealmTime time) {
        // The client only shows the enter button on usable portals
        _world.EntityStats.Get(Id).Set(StatType.PortalUsable, IsUsable() ? 1 : 0);

        if (_worldLink == null)
            return;

        if (_worldLink.Deleted) {
            if (_config.Name == null) // Leads nowhere now, others get a new world the next time they're used
                _world.LeaveWorld(Id);
            _worldLink = null;
            return;
        }
        
        if (DisplayPlayerCount) {
            ref var stats = ref _world.EntityStats.Get(Id);
            var maxPlayers = _worldLink.Config.MaxPlayers > 0 ? $"/{_worldLink.Config.MaxPlayers}" : "";
            stats.Set(StatType.Name, $"{_worldLink.DisplayName} ({_worldLink.Users.Count}{maxPlayers})");
        }
    }
    
    public void Dispose() {
        
    }
}