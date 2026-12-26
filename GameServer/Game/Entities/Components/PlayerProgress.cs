using Common;
using Common.Game;
using Common.Resources.Xml.Descriptors;
using Common.Utilities;
using Common.Utilities.Collections;
using GameServer.Game.Entities.Abilities;
using GameServer.Game.Entities.Extensions;
using GameServer.Game.Worlds;
using GameServer.Game.Worlds.Logic;

namespace GameServer.Game.Entities.Components;

// Everything about a player that changes over time: regeneration, quest target and cooldowns
public struct PlayerProgress : IEntityIdentifiable, IDisposable {
    private const int FIND_QUEST_COOLDOWN = 5000;
    private const float EFFECT_HP_PER_SECOND = 20f; // Healing and Bleeding
    private const float BASE_REGEN = 1f; // HP and MP per second, before counting the stats
    private const float HP_PER_VITALITY = 0.36f;
    private const float MP_PER_WISDOM = 0.24f;
    private const float NINJA_MP_PER_SECOND = 10f;
    private const int MINUTE_MS = 60_000;

    public EntityId Id { get; set; }

    public EntityId QuestId;
    public int FameXp; // XP left over after converting it to fame
    public long NextTeleport;
    public long NextAbilityUse;
    public bool Teleporting; // The client hasn't acknowledged its new position yet
    public float MoveAllowance; // Tiles that the client can move right now
    public long LastMove;
    public float ShotAllowance; // Weapon projectiles that the client can shoot right now
    public long LastShot;
    public float MoveAngle; // Direction of the last movement, in radians
    public Item ChannelItem; // Ability that's being held down

    // Time left of the potions that the player used
    public int XpBoostMs;
    public int LootDropBoostMs;
    public int LootTierBoostMs;

    public readonly int[] StatBoosts; // Temporary, in the same order as the boosted stats

    private readonly World _world;
    private long _nextQuestSearch;
    private float _hpRegen; // Accumulated until it's enough for a full point
    private float _mpRegen;
    private int _activeMs; // Since the last full minute

    public PlayerProgress(World world, ref Entity en) {
        Id = en.Id;
        _world = world;
        StatBoosts = new int[StatExtensions.BoostedStatCount];
    }

    public void Tick(ref RealmTime time) {
        ref var stats = ref _world.EntityStats.Get(Id);
        if (stats.Id == EntityId.Null || stats.GetInt(StatType.HP) <= 0)
            return;

        Regenerate(ref stats, time.ElapsedMsDelta / 1000f);
        UpdateQuest(ref stats, ref time);
        CountActiveTime(time.ElapsedMsDelta);
        if (_world is not (Nexus or Vault or GuildHall)) // Nothing to use them on
            TickBoosts(time.ElapsedMsDelta);
    }

    private void CountActiveTime(int elapsedMs) {
        _activeMs += elapsedMs;
        if (_activeMs < MINUTE_MS)
            return;

        _activeMs -= MINUTE_MS;
        if (_world.Users.TryGetValue(Id, out var user) && user.GameInfo.Char is { } chr)
            chr.ExplorationStats.MinutesActive++;
    }

    private void TickBoosts(int elapsedMs) {
        TickBoost(ref XpBoostMs, elapsedMs, "XP");
        TickBoost(ref LootDropBoostMs, elapsedMs, "loot drop");
        TickBoost(ref LootTierBoostMs, elapsedMs, "loot tier");
    }

    private void TickBoost(ref int timeLeft, int elapsedMs, string name) {
        if (timeLeft <= 0) // Also when it's permanent
            return;

        timeLeft = Math.Max(0, timeLeft - elapsedMs);
        if (timeLeft == 0 && _world.Users.TryGetValue(Id, out var user))
            user.SendInfo($"Your {name} boost has run out.");
    }

    // Some abilities apply an effect for as long as the key is held, which drains MP
    public void StartChannel(Item item, ConditionEffectIndex effect) {
        if (ChannelItem != item)
            StopChannel();

        ChannelItem = item;
        ref var conditions = ref _world.EntityConditions.Get(Id);
        if (effect != ConditionEffectIndex.NinjaSpeedy) // Already drains MP by itself
            conditions.Apply(ConditionEffectIndex.ManaDeplete, EntityConditions.PERMANENT);
        conditions.Apply(effect, EntityConditions.PERMANENT);
    }

    public void StopChannel() {
        RemoveChannelEffects();
        ChannelItem = null;
    }

    private void RemoveChannelEffects() {
        if (ChannelItem == null)
            return;

        ref var conditions = ref _world.EntityConditions.Get(Id);
        conditions.Remove(ConditionEffectIndex.ManaDeplete);
        foreach (var ae in ChannelItem.ActivateEffects)
            if (ae.AEIndex == ActivateEffectIndex.SheatheAttack)
                conditions.Remove(AbilityActivator.GetChannelEffect(ae));
    }

    private float GetManaDrain(ref EntityConditions conditions) {
        var drain = 0f;
        if (conditions.Has(ConditionEffectIndex.NinjaSpeedy))
            drain += NINJA_MP_PER_SECOND;
        if (ChannelItem != null && conditions.Has(ConditionEffectIndex.ManaDeplete))
            drain += ChannelItem.ManaCostPerSecond;
        return drain;
    }

    private void Regenerate(ref EntityStats stats, float seconds) {
        ref var conditions = ref _world.EntityConditions.Get(Id);
        if (conditions.Has(ConditionEffectIndex.Bleeding))
            _hpRegen -= EFFECT_HP_PER_SECOND * seconds;
        else if (!conditions.Has(ConditionEffectIndex.Sick))
            _hpRegen += (BASE_REGEN + stats.GetInt(StatType.Vitality) * HP_PER_VITALITY) * seconds;

        if (conditions.Has(ConditionEffectIndex.Healing))
            _hpRegen += EFFECT_HP_PER_SECOND * seconds;

        var drain = GetManaDrain(ref conditions);
        if (drain > 0)
            _mpRegen -= drain * seconds;
        else if (!conditions.Has(ConditionEffectIndex.Quiet))
            _mpRegen += (BASE_REGEN + stats.GetInt(StatType.Wisdom) * MP_PER_WISDOM) * seconds;

        // Bleeding by itself can't kill
        var hp = (int)_hpRegen;
        _hpRegen -= hp;
        if (hp != 0)
            stats.Set(StatType.HP, Math.Clamp(stats.GetInt(StatType.HP) + hp, 1,
                Math.Max(1, stats.GetInt(StatType.MaxHP))));

        var mp = (int)_mpRegen;
        _mpRegen -= mp;
        if (mp != 0)
            stats.Set(StatType.MP, Math.Clamp(stats.GetInt(StatType.MP) + mp, 0,
                Math.Max(0, stats.GetInt(StatType.MaxMP))));

        // The key can still be released after running out of MP, but not if the item was swapped
        if (ChannelItem == null)
            return;

        if (_world.EntityInventories.Get(Id)[EntityInventory.ABILITY_SLOT] != ChannelItem)
            StopChannel();
        else if (stats.GetInt(StatType.MP) <= 0)
            RemoveChannelEffects();
    }

    private void UpdateQuest(ref EntityStats stats, ref RealmTime time) {
        if (_world.Entities.Get(QuestId).Id != EntityId.Null || time.TotalElapsedMs < _nextQuestSearch)
            return;

        _nextQuestSearch = time.TotalElapsedMs + FIND_QUEST_COOLDOWN;
        QuestId = _world.FindQuest(ref stats);
        stats.Set(StatType.QuestId, QuestId.Value, true);
    }

    public void Dispose() {
    }
}
