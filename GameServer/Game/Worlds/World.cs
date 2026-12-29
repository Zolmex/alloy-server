using System.Collections.Concurrent;
using System.Collections.Immutable;
using System.Diagnostics;
using Common;
using Common.Database.Models;
using Common.Game;
using Common.Resources.World;
using Common.Resources.Xml;
using Common.Resources.Xml.Descriptors;
using Common.Utilities;
using Common.Utilities.Collections;
using GameServer.Game.Entities;
using GameServer.Game.Entities.Behaviors;
using GameServer.Game.Entities.Components;
using GameServer.Game.Entities.Events;
using GameServer.Game.Entities.Extensions;
using GameServer.Game.Entities.Projectiles;
using GameServer.Game.Entities.Systems;
using GameServer.Game.Network;
using GameServer.Utilities;
using GlobalNotification = GameServer.Game.Network.Messaging.Outgoing.GlobalNotification;
using ShowEffect = GameServer.Game.Network.Messaging.Outgoing.ShowEffect;
using SwitchMusic = GameServer.Game.Network.Messaging.Outgoing.SwitchMusic;
using WorldPosData = Common.Structs.WorldPosData;

namespace GameServer.Game.Worlds;

public class World {
    private static readonly Logger _log = new(typeof(World));

    public const int NEXUS_ID = -1;
    public const int TEST_ID = -2;
    public const int UNBLOCKED_SIGHT = 0;
    public const int LINE_OF_SIGHT = 1;
    private const int EMPTY_LIFETIME_MS = 60_000;

    public int Id;
    public int MapId { get; private set; }
    public readonly WorldConfig Config;

    public readonly EntityManager Entities;
    public readonly ProjectileManager Projectiles;
    
    public readonly EntityBehaviorManager EntityBehaviors;
    public readonly EntityStatsManager EntityStats;
    public readonly EntityProjectilesManager EntityProjectiles;
    public readonly EntityCombatManager EntityCombat;
    public readonly EntityConditionsManager EntityConditions;
    public readonly EntityEventsManager EntityEvents;
    public readonly EntityInventoryManager EntityInventories;
    public readonly PortalDatasManager PortalDatas;
    public readonly MerchantDatasManager MerchantDatas;
    public readonly AllyEntityManager AllyEntities;
    public readonly AbilityObjectManager AbilityObjects;
    public readonly FocusManager Focuses;
    
    public readonly PlayerSightManager PlayerSights;
    public readonly PlayerChatManager PlayerChat;
    public readonly PlayerProgressManager PlayerProgress;
    public readonly PlayerTradesManager PlayerTrades;
    public readonly PlayerTimelinesManager PlayerTimelines;

    public readonly List<string> TextCache = [];
    public ImmutableDictionary<EntityId, User> Users;

    public WorldMap Map;
    public string DisplayName;
    public string Music;
    private List<string> _foundKeys; // Only for the dungeons that have them

    public bool Deleted;

    // Enemies that can be given to players as their quest. There are very few compared to everything else in the world
    public readonly HashSet<EntityId> QuestEnemies = [];

    private readonly List<(long Delay, Action<World> Action)> _timedActions = [];
    private readonly ConcurrentQueue<EntityId> _removeEntities = [];
    private long _lastActiveTime;

    // The map can be given directly when it isn't one of the world's own
    public World(int id, int mapId, WorldConfig config, MapData map = null) {
        Id = id;
        Config = config;

        Entities = new EntityManager(this, 5_000);
        Projectiles = new ProjectileManager(this, 5_000);
        
        EntityBehaviors = new EntityBehaviorManager(this, 5_000);
        EntityStats = new EntityStatsManager(this, 5_000);
        EntityProjectiles = new EntityProjectilesManager(this, 1_000);
        EntityCombat = new EntityCombatManager(this, 1_000);
        EntityConditions = new EntityConditionsManager(this, 1_000);
        EntityEvents = new EntityEventsManager(this, 1_000);
        EntityInventories = new EntityInventoryManager(this, 1_000);
        PortalDatas = new PortalDatasManager(this, 1_000);
        MerchantDatas = new MerchantDatasManager(this, 100);
        AllyEntities = new AllyEntityManager(this, 100);
        AbilityObjects = new AbilityObjectManager(this);
        Focuses = new FocusManager(this);
        
        PlayerSights = new PlayerSightManager(this, 100);
        PlayerChat = new PlayerChatManager(this, 100);
        PlayerProgress = new PlayerProgressManager(this, 100);
        PlayerTrades = new PlayerTradesManager(this, 100);
        PlayerTimelines = new PlayerTimelinesManager(this, 100);

        Users = ImmutableDictionary<EntityId, User>.Empty;

        DisplayName = config.DisplayName;
        Music = config.Music;

        Load(mapId, map);
    }

    private void Load(int mapId, MapData map) {
        if (map != null) {
            Map = new WorldMap(this, map);
            LoadEntities();
            return;
        }

        if (!WorldLibrary.MapDatas.TryGetValue(Config.Name, out var maps) || maps == null || maps.Length == 0) {
            _log.Error($"World '{Config.Name}' has no maps");
            Deleted = true; // Nobody can enter, and portals leading here get removed
            return;
        }

        if (mapId == -1)
            mapId = Random.Shared.Next(maps.Length);
        
        MapId = Math.Clamp(mapId, 0, maps.Length - 1);
        Map = new WorldMap(this, maps[MapId]);
        LoadEntities();
    }

    public void LoadEntities() {
        foreach (var orig in Map.Data.Entities) {
            var en = new Entity(orig.ObjType);
            ref var newEn = ref EnterWorld(ref en);
            newEn.Init(this, orig.Pos);

            var size = Map.Data.GetObjectSize((int)orig.Pos.X, (int)orig.Pos.Y);
            if (size != 0 && newEn.Desc.Class != "Wall") // These always fill their tile
                EntityStats.Get(newEn.Id).SetMapSize(newEn.ObjectType, size);

            var name = Map.Data.GetObjectName((int)orig.Pos.X, (int)orig.Pos.Y);
            if (name != null)
                EntityStats.Get(newEn.Id).Set(StatType.Name, name);
        }

        this.SpawnMerchants();
    }

    // Hidden players can't be seen or found by others
    public bool IsHidden(EntityId playerId) {
        return Focuses.IsActive(playerId) ||
               Users.TryGetValue(playerId, out var user) && user.GameInfo.Account is { IsHidden: true };
    }

    public ref Entity EnterPlayer(ref Entity en, User user) {
        ref var ret = ref EnterWorld(ref en);
        Users = Users.Add(ret.Id, user);
        return ref ret;
    }

    public ref Entity EnterWorld(ref Entity en) {
        AddComponents(ref Entities.Add(ref en));
        return ref Entities.Get(en.Id); // Behaviors may have added more entities, relocating this one
    }

    private void AddComponents(ref Entity en) {
        var stats = new EntityStats(this, ref en);
        EntityStats.Add(ref stats); // All entities must have
        Map.EntityMoved(en.Id, stats.Pos.X, stats.Pos.Y);
        if (en.Type == EntityType.Enemy && en.Desc.Quest && en.Desc.Level != -1)
            QuestEnemies.Add(en.Id);

        switch (en.Type) {
            case EntityType.GameObject:
                break;
            case EntityType.StaticObject:
                if (!en.Desc.Enemy)
                    break;

                // Destructible walls. They're still scenery, but they can be damaged
                var wallConditions = new EntityConditions(this, ref en);
                EntityConditions.Add(ref wallConditions);
                var wallCombat = new EntityCombat(this, ref en);
                EntityCombat.Add(ref wallCombat);
                break;
            case EntityType.Portal:
                var portalData = new PortalData(this, ref en);
                PortalDatas.Add(ref portalData);
                break;
            case EntityType.Merchant:
                var merchantData = new MerchantData(this, ref en);
                MerchantDatas.Add(ref merchantData);
                break;
            case EntityType.Character:
            case EntityType.Enemy:
            case EntityType.Ally:
                var events = new EntityEvents(this, ref en);
                EntityEvents.Add(ref events);
                var conditions = new EntityConditions(this, ref en);
                EntityConditions.Add(ref conditions);
                var behavior = new EntityBehavior(this, ref en);
                var enProjectiles = new EntityProjectiles(this, ref en);
                EntityProjectiles.Add(ref enProjectiles);
                var combat = new EntityCombat(this, ref en);
                EntityCombat.Add(ref combat);
                ref var newBehavior = ref EntityBehaviors.Add(ref behavior);
                // Most allies don't have a script, they're controlled by the ability that made them
                if (en.Type != EntityType.Ally || BehaviorLibrary.ClassicBehaviors.ContainsKey(en.Desc.ObjectId))
                    newBehavior.Load(); // Last, because scripts can access all other components
                break;
            case EntityType.Container:
                var desc = XmlLibrary.ContainerDescs[en.Desc.ObjectType];
                var inv = new EntityInventory(this, ref en, 8);
                inv.Init(desc.SlotTypes, []);
                EntityInventories.Add(ref inv);
                break;
            case EntityType.Player:
                var slotTypes = XmlLibrary.PlayerDescs[en.Desc.ObjectType].SlotTypes;
                inv = new EntityInventory(this, ref en, 20);
                inv.Init(slotTypes, []);
                EntityInventories.Add(ref inv);
                events = new EntityEvents(this, ref en);
                EntityEvents.Add(ref events);
                conditions = new EntityConditions(this, ref en);
                EntityConditions.Add(ref conditions);
                var sight = new PlayerSight(this, ref en);
                PlayerSights.Add(ref sight);
                var chat = new PlayerChat(this, ref en);
                PlayerChat.Add(ref chat);
                var progress = new PlayerProgress(this, ref en);
                PlayerProgress.Add(ref progress);
                var trade = new PlayerTrade(this, ref en);
                PlayerTrades.Add(ref trade);
                var timeline = new PlayerTimeline(this, ref en);
                PlayerTimelines.Add(ref timeline);
                enProjectiles = new EntityProjectiles(this, ref en);
                EntityProjectiles.Add(ref enProjectiles);
                combat = new EntityCombat(this, ref en);
                EntityCombat.Add(ref combat);
                break;
            default:
                throw new ArgumentOutOfRangeException($"{en.Type}");
        }
    }

    public void LeaveWorld(EntityId entityId) {
        _removeEntities.Enqueue(entityId);
    }
    
    private void RemoveEntity(EntityId entityId) {
        ref var en = ref Entities.Get(entityId);
        if (en.Id == EntityId.Null) // Can be queued more than once
            return;

        if (en.Desc.Static)
            FreeTile(entityId);
        if (en.Type == EntityType.StaticObject)
            PlayerSights.SceneryRemoved(entityId);

        EntityEvents.Remove(entityId); // First to go is events, so DeathEvent gets called before getting removed from the rest of component managers
        Entities.Remove(entityId);
        QuestEnemies.Remove(entityId);
        EntityBehaviors.Remove(entityId);
        EntityCombat.Remove(entityId);
        EntityConditions.Remove(entityId);
        EntityStats.Remove(entityId);
        Map.EntityRemoved(entityId);
        EntityProjectiles.Remove(entityId);
        EntityInventories.Remove(entityId);
        PortalDatas.Remove(entityId);
        MerchantDatas.Remove(entityId);
        AllyEntities.Remove(entityId);
        PlayerSights.Remove(entityId);
        PlayerChat.Remove(entityId);
        PlayerProgress.Remove(entityId);
        PlayerTrades.Remove(entityId);
        PlayerTimelines.Remove(entityId);
        Focuses.PlayerRemoved(entityId);
        Users = Users.Remove(entityId);
    }

    // Static entities block the tile they're on, unless another one took their place already
    public void FreeTile(EntityId entityId) {
        ref var stats = ref EntityStats.Get(entityId);
        var tile = Map[(int)stats.Pos.X, (int)stats.Pos.Y];
        if (!tile.Exists || tile.ObjectId != entityId)
            return;

        tile.ObjectId = EntityId.Null;
        tile.SetObject(null);
    }

    // Static entities take their tile with them, unless there's already something on the new one
    public void MoveStatic(EntityId entityId, WorldPosData pos) {
        ref var stats = ref EntityStats.Get(entityId);
        var changesTile = (int)stats.Pos.X != (int)pos.X || (int)stats.Pos.Y != (int)pos.Y;
        if (changesTile)
            FreeTile(entityId);

        stats.Move(pos.X, pos.Y);
        if (stats.Type == EntityType.StaticObject)
            EntityStats.SceneryMoved(entityId);

        var tile = Map[(int)pos.X, (int)pos.Y];
        if (!changesTile || !tile.Exists || tile.ObjectId != EntityId.Null)
            return;

        tile.ObjectId = entityId;
        tile.SetObject(Entities.Get(entityId).Desc);
    }

    private void HandleTimers() {
        for (var i = 0; i < _timedActions.Count; i++) {
            var timer = _timedActions[i];
            if (timer.Delay <= GameLogic.WorldTime.TickCount) {
                _timedActions.RemoveAt(i--); // Before running it, so it never runs again if it fails
                try {
                    timer.Action(this);
                }
                catch (Exception ex) {
                    _log.Error($"Error in timed action: {ex}");
                }
            }
        }
    }

    public void AddTimedAction(int time, Action<World> act) {
        _timedActions.Add((GameLogic.WorldTime.TickCount + TimeUtils.TicksFromTime(time, GameLogic.TPS), act));
    }
    
    public void PlayerText(string text) {
        TextCache.Add(text);
    }

    private void ClearTextCache() {
        TextCache.Clear();
    }

    public void Update() { // Runs in-between ticks
        while (_removeEntities.TryDequeue(out var entityId))
            RemoveEntity(entityId);
    }

    public virtual bool CanEnter(Account acc) {
        return true;
    }

    // Whether characters keep what they do in this world. Otherwise nothing can change the account of a player either
    public virtual bool SavesProgress => true;

    // The player is in the world and its client has finished loading
    public virtual void OnPlayerEntered(User user) {
        if (_foundKeys == null)
            return;

        foreach (var key in _foundKeys)
            user.SendPacket(new GlobalNotification(0, key));
    }

    // Same effect as when Oryx closes a realm
    public void Shake() {
        foreach (var user in Users.Values)
            user.SendPacket(new ShowEffect((byte)ShowEffectIndex.Jitter, EntityId.Null, 0, 0, default, default));
    }

    public void SetMusic(string music) {
        Music = music ?? "";
        foreach (var user in Users.Values)
            user.SendPacket(new SwitchMusic(Music));
    }

    public void ShowKey(string color) {
        _foundKeys ??= [];
        _foundKeys.Add(color);
        foreach (var user in Users.Values)
            user.SendPacket(new GlobalNotification(0, color));
    }

    // Called right before the player's account gets saved
    public virtual void OnSavingPlayer(User user) {
    }

    public virtual void OnEnemyKilled(EntityId enemyId) {
    }

    // An enemy got replaced with another one, without being killed
    public virtual void OnTransform(EntityId from, EntityId to) {
        Focuses.OnTransform(from, to);
    }

    public virtual void OnRemoved() {
    }

    private bool HasBeenEmpty(ref RealmTime time) {
        if (!Users.IsEmpty || _lastActiveTime == 0)
            _lastActiveTime = time.TotalElapsedMs;
        return time.TotalElapsedMs - _lastActiveTime > EMPTY_LIFETIME_MS;
    }

    // Everything that can reach other worlds: portals, kills, Oryx, timed actions... One world after another
    public virtual void Tick(ref RealmTime time) {
        if (Map == null || Deleted) // Failed to load
            return;

        if (!Config.LongLasting && HasBeenEmpty(ref time)) {
            RealmManager.RemoveWorld(this);
            return;
        }

        HandleTimers();

        var start = TickProfiler.Begin();
        Projectiles.Tick(ref time);
        start = TickProfiler.End(ProfiledSystem.Projectiles, start);
        PortalDatas.Tick(ref time);
        start = TickProfiler.End(ProfiledSystem.PortalDatas, start);
        MerchantDatas.Tick(ref time);
        start = TickProfiler.End(ProfiledSystem.MerchantDatas, start);
        EntityInventories.Tick(ref time);
        start = TickProfiler.End(ProfiledSystem.EntityInventories, start);
        EntityConditions.Tick(ref time);
        start = TickProfiler.End(ProfiledSystem.EntityConditions, start);
        EntityEvents.Tick(ref time); // Before combat, which clears the damage received this tick
        start = TickProfiler.End(ProfiledSystem.EntityEvents, start);
        EntityCombat.Tick(ref time);
        start = TickProfiler.End(ProfiledSystem.EntityCombat, start);
        PlayerTimelines.Tick(ref time);
        PlayerProgress.Tick(ref time);
        start = TickProfiler.End(ProfiledSystem.PlayerProgress, start);
        PlayerTrades.Tick(ref time);
        TickProfiler.End(ProfiledSystem.PlayerTrades, start);
    }

    // The slow part, after every world has done the rest. Many worlds do this at the same time, so nothing in here can touch
    // another world, its players or anything that's shared between them. GameLogic.Enqueue is there for the exceptions
    public void TickEntities(ref RealmTime time) {
        if (Map == null || Deleted)
            return;

        var start = TickProfiler.Begin();
        EntityBehaviors.Tick(ref time);
        start = TickProfiler.End(ProfiledSystem.EntityBehaviors, start);
        AllyEntities.Tick(ref time);
        AbilityObjects.Tick(ref time); // Before the sights, so players see where these moved to
        Focuses.Tick(); // After everything that moves entities on its own
        start = TickProfiler.End(ProfiledSystem.AbilityObjects, start);
        PlayerSights.Tick(ref time);
        start = TickProfiler.End(ProfiledSystem.PlayerSights, start);
        EntityStats.Tick(ref time);
        TickProfiler.End(ProfiledSystem.EntityStats, start);
        
        ClearTextCache();
    }
}