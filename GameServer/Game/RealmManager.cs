using System.Collections.Concurrent;
using System.Collections.Immutable;
using System.Diagnostics;
using Common.Database.Models;
using Common.Resources.Config;
using Common.Resources.Xml;
using Common.Utilities;
using GameServer.Game.Entities.Behaviors;
using GameServer.Game.Entities.Behaviors.Actions;
using GameServer.Game.Network;
using GameServer.Game.Network.Messaging.Outgoing;
using GameServer.Game.Worlds;
using GameServer.Game.Worlds.Logic;

namespace GameServer.Game;

public class RealmManager {
    private static readonly Logger _log = new(typeof(RealmManager));

    // Enumerate these directly in hot paths: it's lock-free and tolerates changes, while Values and Count lock and
    // Values allocates a copy
    public static readonly ConcurrentDictionary<int, World> Worlds = new();
    public static readonly ConcurrentDictionary<int, User> Users = new();
    public static readonly ConcurrentDictionary<int, Account> Accounts = new();
    public static ImmutableList<string> ActiveRealms = ImmutableList.Create<string>();

    private static int _nextWorldId;
    
    public static void Init() {
        AddWorld(new Nexus());
        
        _log.Info("Realm Manager initialized.");
    }

    public static void AddWorld(World world) {
        world.Id = world.Id == 0 ? GetNextWorldId() : world.Id;
        if (Worlds.GetOrAdd(world.Id, world) != world) // Adding the same world again is fine, portals do it
            throw new ArgumentException($"A different world with id {world.Id} already exists");
    }

    public static void UserConnected(User user) {
        Users[user.Id] = user;
        SendServerProjectiles(user);
        user.StartNetwork();
        _log.Debug($"User {user.Id} connected from {user.Network.IP}");
    }
    
    public static void UserDisconnected(User user) {
        Users.TryRemove(user.Id, out _);
    }

    public static int GetNextWorldId() {
        return Interlocked.Increment(ref _nextWorldId);
    }
    
    public static string GetNewRealmName() {
        string ret = null;
        while (ret == null || ActiveRealms.Any(i => i.EqualsIgnoreCase(ret)))
            ret = RealmConfig.Config.Names.RandomElement();
        return ret;
    }

    public static async Task<bool> ReloadAllBehaviors() {
        var success = BehaviorLibrary.Reload(GameServerConfig.Config.BehaviorsDir);
        if (!success)
            return false;

        // Components can only be touched by the game thread
        var tcs = new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);
        GameLogic.Enqueue(() => {
            try {
                foreach (var (_, world) in Worlds)
                    foreach (ref var behavior in world.EntityBehaviors)
                        behavior.Load();
                tcs.SetResult();
            }
            catch (Exception ex) {
                tcs.SetException(ex);
            }
        });
        await tcs.Task;
        return true;
    }

    public static void BroadcastAll(Action<User> act) {
        foreach (var (_, user) in Users)
            act(user);
    }
    
    private static void SendServerProjectiles(User user) { // TODO: Send all projectiles in 1 packet instead of per-projectile -_-
        foreach (var type in Shoot.CustomProjectileOwners) {
            var desc = XmlLibrary.ObjectDescs[type];
            foreach (var conProps in desc.Projectiles.Custom) {
                var props = conProps.Props;
                user.SendPacket(new ServerProjectileProps(
                    type, conProps.ProjectileIndex, props.ObjectId, props.LifetimeMS, props.MultiHit, props.PassesCover,
                    props.ArmorPiercing, props.Size, props.Effects)
                );
            }
        }
    }
}
