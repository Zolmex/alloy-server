using Common.Database.Models;
using Common.Game;
using Common.Resources.World;
using Common.Utilities.Collections;
using GameServer.Game.Network;
using GameServer.Utilities;

namespace GameServer.Game.Worlds.Logic;

public class Realm : World {
    public readonly Oryx Oryx;
    public bool Closed;

    public Realm()
        : base(0, -1, WorldLibrary.WorldConfigs["Realm"]) {
        DisplayName = RealmManager.GetNewRealmName();
        Oryx = new Oryx(this);
    }

    public override bool CanEnter(Account acc) {
        return !Closed;
    }

    public override void OnPlayerEntered(User user) {
        Oryx.Greet(user);
    }

    public override void OnEnemyKilled(EntityId enemyId) {
        Oryx.OnEnemyKilled(enemyId);
    }

    public override void OnTransform(EntityId from, EntityId to) {
        base.OnTransform(from, to);
        Oryx.OnTransform(from, to);
    }

    public override void Tick(ref RealmTime time) {
        base.Tick(ref time);
        if (!Closed && !Deleted) {
            var start = TickProfiler.Begin();
            Oryx.Tick(ref time);
            TickProfiler.End(ProfiledSystem.Oryx, start);
        }
    }
}
