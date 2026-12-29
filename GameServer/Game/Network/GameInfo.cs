using Common.Database;
using Common.Database.Models;
using Common.Game;
using Common.Structs;
using Common.Utilities;
using Common.Utilities.Collections;
using GameServer.Game.Entities;
using GameServer.Game.Entities.Extensions;
using GameServer.Game.Worlds;

namespace GameServer.Game.Network;

public enum GameState {
    Idle, // User has established connection to server but hasn't loaded to any world yet
    Loading, // User has sent Hello packet, and now we're waiting for client to send Load packet
    Playing // User has established
}

// What the player wants to see from others
public record struct ClientOptions {
    public bool AllyDamage = true;
    public bool AllyEntities = true;
    public bool AllyNotifs = true;
    public bool AllyParticles = true;
    public bool AllyShots = true;

    public ClientOptions() {
    }
}

public class GameInfo {
    private static readonly Logger _log = new(typeof(GameInfo));

    public readonly User User;
    public Account Account;
    public World World;
    public Character Char; // Only a copy in worlds that don't save progress
    private Character _savedChar; // The one that belongs to the account
    public EntityId PlayerId;
    public ClientOptions Options = new();
    public int GuildInviteId; // Guild that last invited the player
    public int PartyInviteId; // Same, for parties
    public bool ShowTickTime;

    // When some effects of items can activate again: item type, what activates it, and which one of them
    private readonly Dictionary<(ushort, byte, int), long> _itemCooldowns = [];
    
    public ref Entity Player => ref World.Entities.Get(PlayerId);
    public GameInfoDto Data => new GameInfoDto(Account.Id, World.Id, World.DisplayName, World.EntityStats.Get(PlayerId).Pos);

    public GameInfo(User user) {
        User = user;
    }

    public GameState State { get; private set; }

    public void SetWorld(Account acc, World world) {
        Account = acc;
        State = GameState.Loading;
        World = world;
    }

    public void Load(Character chr, World world) {
        State = GameState.Playing;
        _savedChar = chr;

        // Old characters may not have all of them
        chr.CombatStats ??= new CombatStats();
        chr.ExplorationStats ??= new ExplorationStats();
        chr.KillStats ??= new KillStats();
        chr.DungeonStats ??= new DungeonStats();

        Char = chr = world.SavesProgress ? chr : DbClient.CopyCharacter(chr);

        var plr = new Entity(chr.ObjectType);
        ref var newPlr = ref world.EnterPlayer(ref plr, User);
        newPlr.InitPlayer(User, world, Account, Char);
        newPlr.MoveToSpawn(world);
        
        PlayerId = newPlr.Id;
    }

    // Time left in milliseconds
    public long GetCooldown((ushort, byte, int) effect) {
        return _itemCooldowns.TryGetValue(effect, out var readyAt)
            ? Math.Max(0, readyAt - GameLogic.WorldTime.TotalElapsedMs)
            : 0;
    }

    // Returns false if it's still on cooldown
    public bool TryStartCooldown((ushort, byte, int) effect, float seconds) {
        if (GetCooldown(effect) > 0)
            return false;

        _itemCooldowns[effect] = GameLogic.WorldTime.TotalElapsedMs + (long)(seconds * 1000);
        return true;
    }

    // Writes the character's current state to the database
    public void Save() {
        if (State != GameState.Playing)
            return;

        if (World.SavesProgress) {
            Player.SaveCharacter(World, Char);
            World.OnSavingPlayer(User);
        }

        Account.LastSeenAt = DateTime.UtcNow;
        _ = DbClient.SaveAccountAsync(Account);
    }

    public void Unload() {
        if (State == GameState.Playing) {
            User.CancelTrade(); // Has to be done while the player is still there
            Save();
            World.LeaveWorld(PlayerId);
            Char = _savedChar;
        }

        State = GameState.Idle;
        PlayerId = EntityId.Null;
    }

    public void Reset() {
        State = GameState.Idle; // Change our state first
        Account = null;
        World = null;
        Char = null;
        _savedChar = null;
        Options = new ClientOptions();
        GuildInviteId = 0;
        PartyInviteId = 0;
        ShowTickTime = false;
        _itemCooldowns.Clear();
        PlayerId = EntityId.Null;
    }
}