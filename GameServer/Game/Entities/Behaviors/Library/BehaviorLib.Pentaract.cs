using Common;
using Common.Resources.Xml.Descriptors;
using GameServer.Game.Entities.Behaviors.Actions;
using GameServer.Game.Entities.Behaviors.Loot;
using GameServer.Game.Entities.Behaviors.Transitions;

namespace GameServer.Game.Entities.Behaviors.Library;

public partial class BehaviorLib {
    [CharacterBehavior("Pentaract Eye")]
    public static State PentaractEye =>
        new(
            new Protect(11.84f, "Pentaract Tower", acquireRange: 20, protectionRange: 6, reprotectRange: 4),
            new Swirl(11.84f, 8, 20),
            new Shoot(9, cooldownMS: 1000, targeted: true)
        );

    [CharacterBehavior("Pentaract Tower")]
    public static State PentaractTower =>
        new(
            new ScaleHP(20),
            new Spawn("Pentaract Eye", maxSpawnsPerReset: 2, minSpawnCount: 2, maxSpawnCount: 2),
            new Spawn("Pentaract Eye", cooldownMs: 5000, cooldownOffsetMs: 5000, maxSpawnsPerReset: 1),
            new AOE(4, 100, 5000, 8),
            new TransformOnDeath("Pentaract Tower Corpse"),
            new TransferDamageOnDeath("Pentaract"),
            new TransferDamageOnDeath("Pentaract Tower Corpse")
        );

    [CharacterBehavior("Pentaract")]
    public static State Pentaract =>
        new(
            new ConditionEffectBehavior(ConditionEffectIndex.Invincible),
            new State("Waiting",
                new EntityNotWithinTransition("Die", "Pentaract Tower", 50)
            ),
            new State("Die",
                new Suicide(killed: true)
            )
        );

    [CharacterBehavior("Pentaract Tower Corpse")]
    public static State PentaractTowerCorpse =>
        new(
            new LootDrop(
                new ItemLoot("Seal of Blasphemous Prayer", 0.003f, 0.01f),
                LootTemplates.BasicDrop(0.005f),
                LootTemplates.PentaractPots(0.001f)
            ),
            new ConditionEffectBehavior(ConditionEffectIndex.Invincible),
            new State("Waiting",
                new TimedTransition(15000, "Spawn"),
                new EntityNotWithinTransition("Die", "Pentaract Tower", 50)
            ),
            new State("Spawn",
                new Transform("Pentaract Tower")
            ),
            new State("Die",
                new Suicide(killed: true)
            )
        );
}
