using System.Collections.Concurrent;
using System.Diagnostics;
using Common.Database.Models;
using Common.Resources.Config;
using Common.Resources.World;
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

    // Enumerate these directly instead of using Values and Count: it's lock-free and tolerates changes, while the others
    // lock and Values allocates a copy. The game loop has GetWorldList and GetUserList, which don't allocate at all.
    // Worlds and Users can only be changed by the methods in this class, so those lists stay up to date
    public static readonly ConcurrentDictionary<int, World> Worlds = new();
    public static readonly ConcurrentDictionary<int, User> Users = new();
    public static readonly ConcurrentDictionary<int, Account> Accounts = new();

    private static World[] _worldList = [];
    private static User[] _userList = [];
    private static int _worldsChanged; // 1 when the list is outdated
    private static int _usersChanged;

    private static int _nextWorldId;
    
    public static void Init() {
        AddWorld(new Nexus());
        
        _log.Info("Realm Manager initialized.");
    }

    public static void AddWorld(World world) {
        world.Id = world.Id == 0 ? GetNextWorldId() : world.Id;
        if (Worlds.GetOrAdd(world.Id, world) != world) // Adding the same world again is fine, portals do it
            throw new ArgumentException($"A different world with id {world.Id} already exists");
        Volatile.Write(ref _worldsChanged, 1);
    }

    // Game thread only. Worlds and users that are added or removed while going through a list will only show up in the
    // next one
    public static World[] GetWorldList() {
        if (Volatile.Read(ref _worldsChanged) != 0) {
            Interlocked.Exchange(ref _worldsChanged, 0); // Before reading them, so no change gets missed
            _worldList = Worlds.Values.ToArray();
        }

        return _worldList;
    }

    public static User[] GetUserList() {
        if (Volatile.Read(ref _usersChanged) != 0) {
            Interlocked.Exchange(ref _usersChanged, 0);
            _userList = Users.Values.ToArray();
        }

        return _userList;
    }

    // Finds or creates the world a portal leads to. Returns null if the user can't go there
    public static World GetWorld(WorldConfig config, User user) {
        switch (config.Name) {
            case Vault.CONFIG_NAME:
                return Vault.GetInstance(user);
            case GuildHall.CONFIG_NAME:
                return GuildHall.GetInstance(user);
        }

        if (config.Id != 0)
            return Worlds.GetValueOrDefault(config.Id);

        var world = new World(0, -1, config);
        if (!world.Deleted)
            AddWorld(world);
        return world;
    }

    // Anyone that's still inside is sent to the Nexus
    public static void RemoveWorld(World world) {
        if (world.Id == World.NEXUS_ID || !Worlds.TryRemove(world.Id, out _))
            return;

        Volatile.Write(ref _worldsChanged, 1);

        var nexus = Worlds[World.NEXUS_ID];
        foreach (var user in world.Users.Values)
            if (user.GameInfo.World == world)
                user.ReconnectTo(nexus);

        world.Deleted = true;
        world.OnRemoved();
        _log.Debug($"World {world.Id} ({world.DisplayName}) removed");
    }

    // Realms that can still be entered
    public static IEnumerable<Realm> GetOpenRealms() {
        foreach (var (_, world) in Worlds)
            if (world is Realm { Closed: false } realm)
                yield return realm;
    }

    public static void UserConnected(User user) {
        Users[user.Id] = user;
        Volatile.Write(ref _usersChanged, 1);
        SendServerProjectiles(user);
        user.StartNetwork();
        _log.Debug($"User {user.Id} connected from {user.Network.IP}");
    }
    
    public static void UserDisconnected(User user) {
        Users.TryRemove(user.Id, out _);
        Volatile.Write(ref _usersChanged, 1);
    }

    // Only users that have logged into an account can be found
    public static User FindUser(int accId) {
        foreach (var (_, user) in Users)
            if (user.IsActive && user.GameInfo.Account?.Id == accId)
                return user;
        return null;
    }

    // Users stay here until their progress is saved, but they can't be found once they start disconnecting
    public static bool IsDisconnecting(int accId) {
        foreach (var (_, user) in Users)
            if (user.State == ConnectionState.Disconnected && user.GameInfo.Account?.Id == accId)
                return true;
        return false;
    }

    public static User FindUser(string name) {
        foreach (var (_, user) in Users)
            if (user.IsActive && user.GameInfo.Account != null &&
                user.GameInfo.Account.Name.EqualsIgnoreCase(name))
                return user;
        return null;
    }

    public static int GetNextWorldId() {
        return Interlocked.Increment(ref _nextWorldId);
    }
    
    public static string GetNewRealmName() {
        string ret = null;
        while (ret == null || Worlds.Any(i => i.Value.DisplayName.EqualsIgnoreCase(ret)))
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
