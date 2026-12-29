using Common;
using GameServer.Game.Chat.Commands;
using GameServer.Game.Entities.Extensions;
using GameServer.Game.Network;
using GameServer.Game.Worlds;

namespace GameServer.Game;

public class Party(int id, int leaderAccId, int maxSize) {
    public readonly int Id = id;
    public readonly int LeaderAccId = leaderAccId;
    public readonly int MaxSize = maxSize;
    public readonly Dictionary<int, string> Members = []; // Account id and name, includes the leader
    public World InvitedWorld; // Where the leader last invited everyone to

    public string LeaderName => Members[LeaderAccId];

    public IEnumerable<User> GetOnlineMembers() {
        foreach (var accId in Members.Keys)
            if (RealmManager.FindUser(accId) is { GameInfo.State: GameState.Playing } user)
                yield return user;
    }

    public void Announce(string text) {
        foreach (var member in GetOnlineMembers())
            member.SendPartyAnnounce(text);
    }
}

// Parties last until they're closed or the server restarts. Game thread only
public static class PartyManager {
    private static readonly Dictionary<int, Party> _parties = [];
    private static readonly Dictionary<int, Party> _partiesByAccount = [];
    private static int _nextId;

    public static IEnumerable<Party> Parties => _parties.Values;

    public static Party GetParty(int id) {
        return _parties.GetValueOrDefault(id);
    }

    public static Party GetPartyOf(User user) {
        return _partiesByAccount.GetValueOrDefault(user.GameInfo.Account.Id);
    }

    // 0 when they aren't in any
    public static int GetPartyId(int accId) {
        return _partiesByAccount.TryGetValue(accId, out var party) ? party.Id : 0;
    }

    public static Party Create(User leader) {
        var acc = leader.GameInfo.Account;
        var party = new Party(++_nextId, acc.Id, GetMaxSize(leader));
        _parties[party.Id] = party;
        AddMember(party, leader);
        return party;
    }

    public static void AddMember(Party party, User user) {
        var acc = user.GameInfo.Account;
        party.Members[acc.Id] = acc.Name;
        _partiesByAccount[acc.Id] = party;
        UpdateStat(acc.Id);
    }

    public static void RemoveMember(Party party, int accId) {
        party.Members.Remove(accId);
        _partiesByAccount.Remove(accId);
        UpdateStat(accId);
    }

    public static void Close(Party party) {
        foreach (var accId in party.Members.Keys) {
            _partiesByAccount.Remove(accId);
            UpdateStat(accId);
        }

        _parties.Remove(party.Id);
    }

    // The names of party members have another color
    private static void UpdateStat(int accId) {
        if (RealmManager.FindUser(accId)?.GameInfo is { State: GameState.Playing } info)
            info.World.EntityStats.Get(info.PlayerId).Set(StatType.PartyId, GetPartyId(accId));
    }

    private static int GetMaxSize(User leader) {
        var acc = leader.GameInfo.Account;
        if (CommandManager.IsAuthorized(acc, CommandPermissionLevel.Donor3))
            return 7;
        if (CommandManager.IsAuthorized(acc, CommandPermissionLevel.Donor2))
            return 6;
        return CommandManager.IsAuthorized(acc, CommandPermissionLevel.Donor1) ? 5 : 4;
    }
}
