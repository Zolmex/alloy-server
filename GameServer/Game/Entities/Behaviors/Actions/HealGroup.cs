using GameServer.Game.Entities.Systems;
using Common;
using Common.Game;
using Common.Resources.Xml;
using GameServer.Game.Network.Messaging.Outgoing;

namespace GameServer.Game.Entities.Behaviors.Actions;

public class HealGroupInfo {
    public int RemainingTime;
}

public record HealGroup : BehaviorScript {
    private readonly int _cooldownMS;
    private readonly string[] _names;
    private readonly int _healAmount;
    private readonly float _range;

    // The group is one from the XMLs, or the name of a single entity
    public HealGroup(float range, string group, int cooldownMS = 1000, int healAmount = 0) {
        _range = range;
        var names = XmlLibrary.ObjectDescs.Values.Where(x => x.Group == group).Select(x => x.ObjectId).ToArray();
        _names = names.Length == 0 ? [group] : names;
        _cooldownMS = cooldownMS;
        _healAmount = healAmount;
    }

    public override void Start(ref EntityView host) {
        var healGroupInfo = host.Behavior.Resources.ResolveResource<HealGroupInfo>(this);
        healGroupInfo.RemainingTime = 0; // Make sure the behavior runs once
    }

    public override BehaviorTickState Tick(ref EntityView host, ref RealmTime time) {
        var healGroupInfo = host.Behavior.Resources.ResolveResource<HealGroupInfo>(this);
        if (healGroupInfo.RemainingTime <= 0) {
            if (host.Conditions.Has(ConditionEffectIndex.Stunned))
                return BehaviorTickState.BehaviorFailed;

            foreach (var enId in host.World.Map.GetEntitiesByName(host.Stats.Pos, _names, _range * _range)) {
                ref var stats = ref host.World.EntityStats.Get(enId);
                var newHp = stats.GetInt(StatType.MaxHP);
                var hp = stats.GetInt(StatType.HP);
                if (_healAmount != 0) {
                    var newHealth = _healAmount + hp;
                    if (newHp > newHealth)
                        newHp = newHealth;
                }

                var hostId = host.Id;
                var hostPos = host.Stats.Pos;
                if (newHp != hp) {
                    var n = newHp - hp;

                    stats.Set(StatType.HP, newHp);
                    host.World.Map.BroadcastNearby(host.Stats.Pos, PlayerSightManager.SIGHT_RADIUS_SQR, user =>
                        user.SendPacket(new ShowEffect(
                            (byte)ShowEffectIndex.Heal,
                            enId,
                            0xFFFFFF,
                            0,
                            default,
                            default
                        )));
                    host.World.Map.BroadcastNearby(host.Stats.Pos, PlayerSightManager.SIGHT_RADIUS_SQR, user =>
                        user.SendPacket(new ShowEffect(
                            (byte)ShowEffectIndex.Line,
                            hostId,
                            0xFFFFFF,
                            0,
                            hostPos,
                            default
                        )));
                    host.World.Map.BroadcastNearby(host.Stats.Pos, PlayerSightManager.SIGHT_RADIUS_SQR, user =>
                        user.SendPacket(new Notification(
                            enId,
                            "+" + n,
                            0x00FF00)
                        ));
                }
            }

            healGroupInfo.RemainingTime = _cooldownMS;
        }
        else {
            healGroupInfo.RemainingTime -= time.ElapsedMsDelta;
        }

        return BehaviorTickState.BehaviorActive;
    }
}