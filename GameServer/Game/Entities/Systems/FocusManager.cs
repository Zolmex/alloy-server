using Common;
using Common.Structs;
using Common.Utilities.Collections;
using GameServer.Game.Entities.Components;
using GameServer.Game.Entities.Extensions;
using GameServer.Game.Network;
using GameServer.Game.Network.Messaging.Outgoing;
using GameServer.Game.Worlds;

namespace GameServer.Game.Entities.Systems;

// Players that are looking at something else, either controlling an entity (of any type, even walls) or spectating another player. Everything a client
// gets depends on where its player is, so the player always goes along with the target. Nobody can see it meanwhile, and it
// goes back to where it was at the end
public class FocusManager(World world) {
    private const int SAFE_TIME_MS = 3000; // After going back

    private static readonly ConditionEffectIndex[] _controlEffects = [
        ConditionEffectIndex.Invincible, ConditionEffectIndex.Stunned
    ];

    private static readonly ConditionEffectIndex[] _spectateEffects = [
        ConditionEffectIndex.Invincible, ConditionEffectIndex.Stunned, ConditionEffectIndex.Silenced
    ];

    private readonly Dictionary<EntityId, Focus> _focuses = []; // By player id

    private class Focus {
        public EntityId TargetId;
        public bool IsControlling; // Spectating otherwise
        public WorldPosData ReturnPos;
        public readonly List<ConditionEffectIndex> Effects = []; // Only the ones that the player didn't have already
    }

    // Either controlling or spectating
    public bool IsActive(EntityId playerId) {
        return _focuses.Count != 0 && _focuses.ContainsKey(playerId);
    }

    public bool IsSpectating(EntityId playerId) {
        return _focuses.Count != 0 && _focuses.TryGetValue(playerId, out var focus) && !focus.IsControlling;
    }

    public bool IsControlled(EntityId mobId) {
        foreach (var (_, focus) in _focuses)
            if (focus.IsControlling && focus.TargetId == mobId)
                return true;
        return false;
    }

    // Null if the player isn't controlling anything, or the mob was just removed
    public EntityId GetControlledMob(EntityId playerId) {
        return _focuses.Count != 0 && _focuses.TryGetValue(playerId, out var focus) && focus.IsControlling
            ? world.Entities.Get(focus.TargetId).Id
            : EntityId.Null;
    }

    // What the player is right now, commands that change something about their own entity should use this one
    public EntityId GetBody(EntityId playerId) {
        var mobId = GetControlledMob(playerId);
        return mobId == EntityId.Null ? playerId : mobId;
    }

    public void Control(User user, EntityId mobId) {
        if (world.EntityConditions.Get(mobId).Id == EntityId.Null) { // Most objects can't have effects, but this one could get some now
            var conditions = new EntityConditions(world, ref world.Entities.Get(mobId));
            world.EntityConditions.Add(ref conditions);
        }

        Start(user, mobId, true);
        user.TeleportTo(world.EntityStats.Get(mobId).Pos, true); // The mob follows the player from now on
    }

    public void Spectate(User user, EntityId targetId) {
        Start(user, targetId, false);
    }

    private void Start(User user, EntityId targetId, bool isControlling) {
        var playerId = user.GameInfo.PlayerId;
        var focus = new Focus {
            TargetId = targetId,
            IsControlling = isControlling,
            ReturnPos = world.EntityStats.Get(playerId).Pos
        };

        ref var conditions = ref world.EntityConditions.Get(playerId);
        if (_focuses.Remove(playerId, out var last)) { // Switching to another target
            focus.ReturnPos = last.ReturnPos;
            RemoveEffects(last, ref conditions);
            Release(last);
        }

        foreach (var effect in isControlling ? _controlEffects : _spectateEffects) {
            if (conditions.Has(effect))
                continue;

            conditions.Apply(effect, EntityConditions.PERMANENT);
            focus.Effects.Add(effect);
        }

        _focuses[playerId] = focus;
        user.SendPacket(new SetFocus(targetId, isControlling));
    }

    private static void RemoveEffects(Focus focus, ref EntityConditions conditions) {
        foreach (var effect in focus.Effects)
            conditions.Remove(effect);
    }

    // Returns false if there was nothing to stop. The player stays with the target when it's about to go somewhere else
    public bool Stop(EntityId playerId, bool goBack = true) {
        if (!_focuses.Remove(playerId, out var focus))
            return false;

        Release(focus);
        ref var conditions = ref world.EntityConditions.Get(playerId);
        if (conditions.Id == EntityId.Null || !world.Users.TryGetValue(playerId, out var user))
            return true;

        RemoveEffects(focus, ref conditions);
        conditions.Apply(ConditionEffectIndex.Invincible, SAFE_TIME_MS);
        world.PlayerSights.RefreshPlayers();
        user.SendPacket(new SetFocus(playerId, false));
        if (goBack)
            user.TeleportTo(focus.ReturnPos, true);
        return true;
    }

    // Walls and other static objects stay in the middle of the tile where they were left
    private void Release(Focus focus) {
        ref var target = ref world.Entities.Get(focus.TargetId);
        if (!focus.IsControlling || target.Id == EntityId.Null || !target.Desc.Static)
            return;

        var pos = world.EntityStats.Get(focus.TargetId).Pos;
        world.MoveStatic(focus.TargetId, new WorldPosData((int)pos.X + 0.5f, (int)pos.Y + 0.5f));
    }

    public void PlayerRemoved(EntityId playerId) {
        if (_focuses.Remove(playerId, out var focus))
            Release(focus);
    }

    public void OnTransform(EntityId from, EntityId to) {
        foreach (var (playerId, focus) in _focuses) {
            if (focus.TargetId != from)
                continue;

            focus.TargetId = to;
            if (world.Users.TryGetValue(playerId, out var user))
                user.SendPacket(new SetFocus(to, focus.IsControlling));
        }
    }

    // Has to be done after the behaviors, they try to move the mob on their own
    public void Tick() {
        if (_focuses.Count == 0)
            return;

        foreach (var (playerId, focus) in _focuses) {
            if (!IsTargetValid(focus)) {
                Stop(playerId); // Removing is allowed while enumerating
                if (world.Users.TryGetValue(playerId, out var user))
                    user.SendInfo(focus.IsControlling
                        ? "What you were controlling is gone."
                        : "The player you were spectating is gone.");
                continue;
            }

            if (focus.IsControlling)
                MoveTo(focus.TargetId, playerId);
            else
                MoveTo(playerId, focus.TargetId);
        }
    }

    private bool IsTargetValid(Focus focus) {
        if (world.EntityStats.Get(focus.TargetId).Id == EntityId.Null)
            return false;

        return focus.IsControlling ? !world.EntityCombat.Get(focus.TargetId).Killed : !world.IsHidden(focus.TargetId);
    }

    private void MoveTo(EntityId id, EntityId destinationId) {
        ref var stats = ref world.EntityStats.Get(id);
        ref var destination = ref world.EntityStats.Get(destinationId);
        if (stats.Id == EntityId.Null || destination.Id == EntityId.Null || stats.Pos == destination.Pos)
            return;

        if (world.Entities.Get(id).Desc.Static)
            world.MoveStatic(id, destination.Pos);
        else
            stats.Move(destination.Pos.X, destination.Pos.Y);
    }
}
