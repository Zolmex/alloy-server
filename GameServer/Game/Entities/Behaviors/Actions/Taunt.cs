using System;
using Common;
using Common.Game;
using Common.Utilities;
using GameServer.Game.Entities.Extensions;

namespace GameServer.Game.Entities.Behaviors.Actions;

public class TauntInfo {
    public int CooldownLeft;
}

public record Taunt : BehaviorScript {
    private const float PLAYER_RANGE = 15;

    private static readonly Random _rand = new();
    private readonly int _cooldownMS;
    private readonly float _probability;
    private readonly float _range;

    private readonly string[] _text;

    // Everyone in the world gets it when there's no range. {PLAYER} is the closest player, and {HP} what the enemy has left
    public Taunt(string text, int coolDownMS = 0, float probability = 1f, float range = 0) {
        _text = text.Split("||");
        _cooldownMS = coolDownMS;
        _probability = probability;
        _range = range;
    }

    public override void Start(ref EntityView host) {
        if (_cooldownMS == 0 && _rand.NextDouble() < _probability)
            Send(ref host);
    }

    public override BehaviorTickState Tick(ref EntityView host, ref RealmTime time) {
        if (_cooldownMS == 0)
            return BehaviorTickState.BehaviorFailed; // IDK ??!??!

        var tauntInfo = host.Behavior.Resources.ResolveResource<TauntInfo>(this);
        if (tauntInfo.CooldownLeft > 0) {
            tauntInfo.CooldownLeft -= time.ElapsedMsDelta;
            return BehaviorTickState.OnCooldown;
        }

        tauntInfo.CooldownLeft = _cooldownMS;
        if (_rand.NextDouble() < _probability)
            Send(ref host);

        return BehaviorTickState.BehaviorActive;
    }

    private void Send(ref EntityView host) {
        var text = _text.RandomElement().Replace("{HP}", host.Stats.GetInt(StatType.HP).ToString());
        if (text.Contains("{PLAYER}")) {
            var playerId = host.World.Map.GetNearestTarget(host.Stats.Pos, PLAYER_RANGE * PLAYER_RANGE);
            if (!host.World.Users.TryGetValue(playerId, out var player)) // Nobody to talk to
                return;

            text = text.Replace("{PLAYER}", player.GameInfo.Account.Name);
        }

        if (_range > 0) {
            foreach (var user in host.World.Map.GetUsersWithin(host.Stats.Pos, _range * _range))
                user.SendEnemy(ref host.Entity, text);
            return;
        }

        foreach (var user in host.World.Users.Values)
            user.SendEnemy(ref host.Entity, text);
    }
}