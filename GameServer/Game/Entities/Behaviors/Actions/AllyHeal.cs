using GameServer.Game.Entities.Abilities;
using GameServer.Game.Entities.Extensions;

namespace GameServer.Game.Entities.Behaviors.Actions;

// Heals the players around it. Not only for allies, but only they can have a color for the visual effect
public record AllyHeal : AllyPulse {
    private readonly int _amount;
    private readonly int _color;
    private readonly int _mana;
    private readonly int _maxTargets;
    private readonly float _radius;

    public AllyHeal(int amount, float radius, int cooldown = 0, int delay = 0, int maxTargets = int.MaxValue,
        int color = 0, int mana = 0) : base(cooldown, delay) {
        _amount = amount;
        _radius = radius;
        _maxTargets = maxTargets;
        _color = color;
        _mana = mana;
    }

    protected override void Pulse(ref EntityView host) {
        var world = host.World;
        if (_color != 0)
            world.ShowNova(host.Id, host.Ally.OwnerId, _color, _radius);

        var count = 0;
        foreach (var id in world.Map.GetPlayersWithin(host.Stats.Pos, _radius * _radius)) {
            if (count++ == _maxTargets)
                break;

            world.Heal(id, _amount);
            if (_mana != 0)
                world.RestoreMana(id, _mana);
        }
    }
}
