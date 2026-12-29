using Common;
using Common.Game;
using Common.Resources.Config;
using Common.Resources.World;
using Common.Resources.Xml;
using Common.Resources.Xml.Descriptors;
using Common.Structs;
using Common.Utilities;
using Common.Utilities.Collections;
using GameServer.Game.Chat;
using GameServer.Game.Entities;
using GameServer.Game.Entities.Extensions;
using GameServer.Game.Network;
using GameServer.Game.Network.Messaging.Outgoing;

namespace GameServer.Game.Worlds.Logic;

// The mad god that looks after a realm: keeps it populated, starts events and closes it when enough of them are defeated
public class Oryx {
    private const float ENEMIES_PER_TILE = 0.015f;
    private const int SPAWNS_PER_TICK = 250; // Realms are filled up little by little, there are too many enemies for one tick
    private const int SPAWN_OFFSET = 5;
    private const int EVENT_CHECK_COOLDOWN = 5000;
    private const int POPULATION_CHECK_COOLDOWN = 25_000;
    private const int TAUNT_COOLDOWN = 35_000;

    private static readonly Logger _log = new(typeof(Oryx));

    public EntityId ActiveEvent { get; private set; }

    private readonly Realm _realm;
    private readonly Dictionary<TerrainType, ObjectDesc[]> _terrainEnemies = [];
    private readonly Dictionary<TerrainType, int> _missingEnemies = [];
    private readonly Dictionary<string, int> _spawnedEvents = [];
    private readonly int _maxEvents;
    private readonly int _minutesToClose;

    private string _eventId;
    private string _eventName;
    private int _eventsKilled;
    private long _closeTime;
    private long _nextEventCheck;
    private long _nextPopulationCheck;
    private long _nextTaunt;

    public Oryx(Realm realm) {
        _realm = realm;
        _maxEvents = GetCloseCondition(RealmClose.EventsKilled);
        _minutesToClose = GetCloseCondition(RealmClose.MinutesElapsed);

        foreach (var (terrain, enemies) in XmlLibrary.TerrainEnemies) {
            // The XMLs also have event and testing enemies, they'd just stand there without a behavior
            var descs = enemies.Where(i => i.SpawnProb > 0 && i.HasBehavior && Entity.ResolveType(i.ObjectType) == EntityType.Enemy).ToArray();
            if (descs.Length > 0 && realm.Map.Data.Terrains.ContainsKey(terrain))
                _terrainEnemies[terrain] = descs;
        }
    }

    // Int.MaxValue means the realm doesn't close because of it
    private static int GetCloseCondition(RealmClose type) {
        var data = RealmConfig.Config.Close.FirstOrDefault(i => i.CloseType == type);
        return data == null ? int.MaxValue : Random.Shared.Next(data.Min, data.Max + 1);
    }

    public void Tick(ref RealmTime time) {
        var now = time.TotalElapsedMs;
        if (_closeTime == 0) {
            _closeTime = _minutesToClose == int.MaxValue ? long.MaxValue : now + _minutesToClose * 60_000L;
            _nextTaunt = now + TAUNT_COOLDOWN;
        }

        if (now >= _closeTime) {
            Close();
            return;
        }

        if (now >= _nextPopulationCheck) {
            _nextPopulationCheck = now + POPULATION_CHECK_COOLDOWN;
            CountMissingEnemies();
        }

        SpawnMissingEnemies();

        if (now >= _nextEventCheck) {
            _nextEventCheck = now + EVENT_CHECK_COOLDOWN;
            if (_realm.Entities.Get(ActiveEvent).Id == EntityId.Null)
                SpawnEvent();
        }

        if (now >= _nextTaunt) {
            _nextTaunt = now + TAUNT_COOLDOWN;
            Taunt();
        }
    }

    public void Greet(User user) {
        user.SendEnemy(ChatManager.ORYX_NAME, "You are food for my minions!");
        if (_maxEvents != int.MaxValue)
            user.SendEnemy(ChatManager.ORYX_NAME, $"I still have {_maxEvents - _eventsKilled} guardians left!");
        user.SendInfo("Use [WASDQE] to move; click to shoot!");
    }

    private void CountMissingEnemies() {
        foreach (var terrain in _terrainEnemies.Keys)
            _missingEnemies[terrain] = (int)(_realm.Map.Data.Terrains[terrain].Count * ENEMIES_PER_TILE);

        foreach (ref var en in _realm.Entities)
            if (en.Type == EntityType.Enemy && _missingEnemies.TryGetValue(en.Desc.Terrain, out var missing))
                _missingEnemies[en.Desc.Terrain] = missing - 1;
    }

    private void SpawnMissingEnemies() {
        var budget = SPAWNS_PER_TICK;
        foreach (var (terrain, descs) in _terrainEnemies) {
            var missing = _missingEnemies[terrain];
            while (missing > 0 && budget > 0) {
                budget--; // Attempts count as well, some enemies rarely spawn
                var desc = descs.RandomElement();
                if (Random.Shared.NextDouble() > desc.SpawnProb)
                    continue;

                var count = GetGroupSize(desc.Spawn);
                SpawnGroup(desc, _realm.Map.Data.Terrains[terrain].RandomElement(), count);
                missing -= count;
                budget -= count;
            }

            _missingEnemies[terrain] = missing;
        }
    }

    private static int GetGroupSize(SpawnDesc spawn) {
        if (spawn == null)
            return 1;

        // Box-Muller transform
        var radius = Math.Sqrt(-2.0 * Math.Log(1.0 - Random.Shared.NextDouble()));
        var normal = radius * Math.Sin(2.0 * Math.PI * Random.Shared.NextDouble());
        var count = (int)(spawn.Mean + spawn.Deviation * normal);
        return Math.Max(1, Math.Clamp(count, spawn.Min, Math.Max(spawn.Min, spawn.Max)));
    }

    private void SpawnGroup(ObjectDesc desc, IntPoint tile, int count) {
        for (var i = 0; i < count; i++) {
            var x = tile.X + (float)(Random.Shared.NextDouble() * 2 - 1) * SPAWN_OFFSET;
            var y = tile.Y + (float)(Random.Shared.NextDouble() * 2 - 1) * SPAWN_OFFSET;
            if (!_realm.Map.IsPassable((int)x, (int)y, true)) {
                x = tile.X + 0.5f;
                y = tile.Y + 0.5f;
            }

            var entity = new Entity(desc.ObjectType);
            ref var en = ref _realm.EnterWorld(ref entity);
            en.Move(_realm, x, y);
        }
    }

    private void SpawnEvent() {
        ActiveEvent = EntityId.Null;

        var events = RealmConfig.Config.Events
            .Where(i => i.PerRealmMax == -1 || _spawnedEvents.GetValueOrDefault(i.ObjectId) < i.PerRealmMax).ToArray();
        var data = events.RandomElement();
        if (data == null)
            return;

        var tiles = _realm.Map.Data.Terrains.Where(i => data.Terrains == null || data.Terrains.Contains(i.Key))
            .Select(i => i.Value).ToArray().RandomElement();
        if (tiles == null)
            return;

        var desc = XmlLibrary.Id2Object(data.ObjectId, false);
        if (desc == null) {
            _log.Error($"Realm event '{data.ObjectId}' not found");
            return;
        }

        var tile = tiles.RandomElement();
        if (data.SetPiece != null)
            ActiveEvent = _realm.Map.SpawnSetPiece(data.SetPiece, tile.X, tile.Y, center: true, findType: desc.ObjectType);
        if (ActiveEvent == EntityId.Null) // The set piece is only the place where the fight happens
            ActiveEvent = SpawnEventEntity(desc, tile);

        _eventId = desc.ObjectId;
        _eventName = desc.DisplayName;
        _spawnedEvents[data.ObjectId] = _spawnedEvents.GetValueOrDefault(data.ObjectId) + 1;

        if (OryxTaunts.Enemies.TryGetValue(desc.ObjectId, out var taunts) && taunts.Spawn != null)
            ChatManager.Oryx(_realm, taunts.Spawn.RandomElement());
        ChatManager.Realm(_realm.DisplayName, $"{_eventName} has just spawned!");
        _log.Info($"Spawned {desc.ObjectId} in {_realm.DisplayName}.");
    }

    private EntityId SpawnEventEntity(ObjectDesc desc, IntPoint tile) {
        var entity = new Entity(desc.ObjectType);
        ref var en = ref _realm.EnterWorld(ref entity);
        en.Move(_realm, tile.X + 0.5f, tile.Y + 0.5f);
        return en.Id;
    }

    // Some of them have to be fought twice, like the Lich
    public void OnTransform(EntityId from, EntityId to) {
        if (from == ActiveEvent)
            ActiveEvent = to;
    }

    public void OnEnemyKilled(EntityId enemyId) {
        if (enemyId != ActiveEvent || _realm.Closed)
            return;

        ActiveEvent = EntityId.Null;
        _eventsKilled++;

        if (OryxTaunts.Enemies.TryGetValue(_eventId, out var taunts) && taunts.Killed != null)
            ChatManager.Oryx(_realm, taunts.Killed.RandomElement().Replace("{PLAYER}", GetTopDamager(enemyId)));

        var closing = _eventsKilled >= _maxEvents;
        var suffix = closing ? "Closing realm.." : _maxEvents == int.MaxValue ? "" : $"({_eventsKilled}/{_maxEvents})";
        ChatManager.Realm(_realm.DisplayName, $"{_eventName} has just been slain! {suffix}");
        if (closing) // With some delay so the messages don't show up all at once
            _realm.AddTimedAction(1000, _ => Close());
    }

    private string GetTopDamager(EntityId enemyId) {
        var name = "Mortal";
        var maxDamage = 0;
        foreach (ref var record in _realm.EntityCombat.Get(enemyId).DamageRecords.AsSpan())
            if (record.DamageDealt > maxDamage && _realm.Users.TryGetValue(record.Id, out var user)) {
                maxDamage = record.DamageDealt;
                name = user.GameInfo.Account.Name;
            }

        return name;
    }

    private void Taunt() {
        var (enemyName, taunts) = OryxTaunts.Enemies.ElementAt(Random.Shared.Next(OryxTaunts.Enemies.Count));
        var count = 0;
        foreach (ref var en in _realm.Entities)
            if (en.Desc.ObjectId == enemyName)
                count++;

        if (count == 0)
            return;

        var options = taunts.Final != null && (count == 1 || taunts.Remaining == null) ? taunts.Final : taunts.Remaining;
        if (options != null)
            ChatManager.Oryx(_realm, options.RandomElement().Replace("{COUNT}", count.ToString()));
    }

    public void Close() {
        if (_realm.Closed)
            return;

        _realm.Closed = true;
        ((Nexus)RealmManager.Worlds[World.NEXUS_ID]).RemoveRealmPortal(_realm);

        ChatManager.Oryx(_realm, "I HAVE CLOSED THIS REALM!");
        ChatManager.Oryx(_realm, "YOU WILL NOT LIVE TO SEE THE LIGHT OF DAY!");
        _realm.AddTimedAction(10_000, _ => SendToCastle());
        _log.Info($"{_realm.DisplayName} has been closed.");
    }

    private void SendToCastle() {
        ChatManager.Oryx(_realm, "MY MINIONS HAVE FAILED ME!");
        ChatManager.Oryx(_realm, "BUT NOW YOU SHALL FEEL MY WRATH!");
        ChatManager.Oryx(_realm, "COME MEET YOUR DOOM AT THE WALLS OF MY CASTLE!");

        foreach (var user in _realm.Users.Values) // Quake effect
            user.SendPacket(new ShowEffect((byte)ShowEffectIndex.Jitter, EntityId.Null, 0, 0, default, default));

        _realm.AddTimedAction(5000, _ => {
            if (_realm.Users.IsEmpty)
                return;

            var castle = RealmManager.GetWorld(WorldLibrary.WorldConfigs["OryxCastle"], null);
            foreach (var user in _realm.Users.Values)
                user.ReconnectTo(castle);
        });
        _realm.AddTimedAction(10_000, _ => {
            RealmManager.RemoveWorld(_realm);
            ((Nexus)RealmManager.Worlds[World.NEXUS_ID]).AddRealmPortal();
        });
    }
}
