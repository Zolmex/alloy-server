using Common;
using Common.Game;

namespace GameServer.Game.Entities.Behaviors.Actions;

public class ScaleHPInfo {
    public readonly HashSet<int> AccountIds = []; // Everyone that has been close
    public int CooldownLeft;
    public int ScaledPlayers;
}

// Gives the enemy more HP for each player that gets close, it's never lost when they leave
public record ScaleHP : BehaviorScript {
    private const int COOLDOWN_MS = 1000;

    private readonly int _percentage;
    private readonly int _freePlayers;
    private readonly float _rangeSqr;

    // The percentage is of the enemy's original HP. Free players don't make it go up
    public ScaleHP(int percentage, int freePlayers = 0, float range = 25) {
        _percentage = percentage;
        _freePlayers = freePlayers;
        _rangeSqr = range * range;
    }

    public override void Start(ref EntityView host) {
        var info = host.Behavior.Resources.ResolveResource<ScaleHPInfo>(this);
        info.ScaledPlayers = _freePlayers;
    }

    public override BehaviorTickState Tick(ref EntityView host, ref RealmTime time) {
        var info = host.Behavior.Resources.ResolveResource<ScaleHPInfo>(this);
        info.CooldownLeft -= time.ElapsedMsDelta;
        if (info.CooldownLeft > 0)
            return BehaviorTickState.OnCooldown;

        info.CooldownLeft = COOLDOWN_MS;
        foreach (var user in host.World.Map.GetUsersWithin(host.Stats.Pos, _rangeSqr))
            info.AccountIds.Add(user.GameInfo.Account.Id);

        var newPlayers = info.AccountIds.Count - info.ScaledPlayers;
        var hp = host.Stats.GetInt(StatType.HP);
        if (newPlayers <= 0 || hp <= 0)
            return BehaviorTickState.BehaviorFailed;

        info.ScaledPlayers += newPlayers;
        var amount = newPlayers * (int)((long)host.Entity.Desc.MaxHP * _percentage / 100);
        host.Stats.Set(StatType.MaxHP, host.Stats.GetInt(StatType.MaxHP) + amount);
        host.Stats.Set(StatType.HP, hp + amount);
        return BehaviorTickState.BehaviorActive;
    }
}
