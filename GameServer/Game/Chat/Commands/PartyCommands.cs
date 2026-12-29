using Common.Utilities;
using GameServer.Game.Entities.Extensions;
using GameServer.Game.Network;
using GameServer.Game.Network.Messaging.Outgoing;
using GameServer.Game.Worlds;
using GameServer.Game.Worlds.Logic;

namespace GameServer.Game.Chat.Commands;

// Commands that can only be used while in a party
public abstract class PartyCommand : Command {
    protected virtual bool LeaderOnly => false;

    public override async Task ExecuteAsync(User user, string args) {
        var party = PartyManager.GetPartyOf(user);
        if (party == null)
            user.SendError("You're not in a party.");
        else if (LeaderOnly && party.LeaderAccId != user.GameInfo.Account.Id)
            user.SendError("Only the party leader can do this.");
        else
            Execute(user, party, args.Trim());
    }

    protected abstract void Execute(User user, Party party, string args);
}

[Command("party", CommandPermissionLevel.Player, "p")]
public class PartyChatCommand : PartyCommand {
    protected override void Execute(User user, Party party, string args) {
        if (args.Length == 0) {
            user.SendHelp("Usage: /party (message)");
            return;
        }

        if (!user.CanChat())
            return;

        foreach (var member in party.GetOnlineMembers())
            member.SendChat(user, ChatExtensions.PARTY_CHANNEL, args);
    }
}

[Command("pinvite", CommandPermissionLevel.Player)]
public class PartyInviteCommand : Command {
    public override async Task ExecuteAsync(User user, string args) {
        var name = args.Trim();
        if (name.Length == 0) {
            user.SendHelp("Usage: /pinvite (player)");
            return;
        }

        var target = SocialUtils.FindOnline(user, name);
        if (target == null)
            return;

        if (target == user) {
            user.SendError("You can't invite yourself.");
            return;
        }

        if (PartyManager.GetPartyOf(target) != null) {
            user.SendError($"{target.GameInfo.Account.Name} is already in a party.");
            return;
        }

        var party = PartyManager.GetPartyOf(user);
        if (party != null && party.LeaderAccId != user.GameInfo.Account.Id) {
            user.SendError("Only the party leader can do this.");
            return;
        }

        if (party == null) {
            party = PartyManager.Create(user);
            user.SendInfo("Party created.");
        }

        if (party.Members.Count >= party.MaxSize) {
            user.SendError("The party is full.");
            return;
        }

        user.SendInfo($"{target.GameInfo.Account.Name} has been invited to the party.");
        if (target.IsIgnoring(user))
            return;

        target.GameInfo.PartyInviteId = party.Id;
        target.SendPacket(new PartyInvite(user.GameInfo.Account.Name, party.Id));
        target.SendInfo($"{user.GameInfo.Account.Name} has invited you to their party. Type /paccept to join it.");
    }
}

[Command("paccept", CommandPermissionLevel.Player)]
public class PartyAcceptCommand : Command {
    public override async Task ExecuteAsync(User user, string args) {
        if (PartyManager.GetPartyOf(user) != null) {
            user.SendError("You're already in a party.");
            return;
        }

        // The id is optional, only the last invitation counts
        var party = PartyManager.GetParty(user.GameInfo.PartyInviteId);
        if (party == null || int.TryParse(args, out var id) && id != party.Id) {
            user.SendError("You haven't been invited to a party.");
            return;
        }

        if (party.Members.Count >= party.MaxSize) {
            user.SendError("The party is full.");
            return;
        }

        user.GameInfo.PartyInviteId = 0;
        PartyManager.AddMember(party, user);
        party.Announce($"{user.GameInfo.Account.Name} has joined the party!");
    }
}

[Command("pleave", CommandPermissionLevel.Player)]
public class PartyLeaveCommand : PartyCommand {
    protected override void Execute(User user, Party party, string args) {
        var acc = user.GameInfo.Account;
        if (party.LeaderAccId == acc.Id) {
            user.SendError("You're the leader of this party. Use /pclose to close it.");
            return;
        }

        PartyManager.RemoveMember(party, acc.Id);
        party.Announce($"{acc.Name} has left the party.");
        user.SendInfo("You have left the party.");
    }
}

[Command("pclose", CommandPermissionLevel.Player)]
public class PartyCloseCommand : PartyCommand {
    protected override bool LeaderOnly => true;

    protected override void Execute(User user, Party party, string args) {
        party.Announce("The party has been closed.");
        PartyManager.Close(party);
    }
}

[Command("premove", CommandPermissionLevel.Player)]
public class PartyRemoveCommand : PartyCommand {
    protected override bool LeaderOnly => true;

    protected override void Execute(User user, Party party, string args) {
        if (args.Length == 0) {
            user.SendHelp("Usage: /premove (player)");
            return;
        }

        var (accId, name) = party.Members.FirstOrDefault(i => i.Value.EqualsIgnoreCase(args));
        if (name == null) {
            user.SendError($"{args} is not in your party.");
            return;
        }

        if (accId == party.LeaderAccId) {
            user.SendError("You can't remove yourself.");
            return;
        }

        PartyManager.RemoveMember(party, accId);
        RealmManager.FindUser(accId)?.SendInfo($"You have been removed from {party.LeaderName}'s party.");
        party.Announce($"{name} has been removed from the party.");
    }
}

[Command("pinviteworld", CommandPermissionLevel.Player)]
public class PartyInviteWorldCommand : PartyCommand {
    protected override bool LeaderOnly => true;

    protected override void Execute(User user, Party party, string args) {
        var world = user.GameInfo.World;
        if (!CanInviteTo(world)) {
            user.SendError("You can't invite players to this world.");
            return;
        }

        party.InvitedWorld = world;
        party.Announce($"{user.GameInfo.Account.Name} invites the party to {world.DisplayName}. Type /pjoin to go there.");
    }

    public static bool CanInviteTo(World world) {
        return world is { Deleted: false } and not (Vault or GuildHall or Nexus or TestWorld or Realm { Closed: true });
    }
}

[Command("pjoin", CommandPermissionLevel.Player)]
public class PartyJoinCommand : PartyCommand {
    protected override void Execute(User user, Party party, string args) {
        var world = party.InvitedWorld;
        if (world == null)
            user.SendError("The party leader hasn't invited you to any world.");
        else if (world == user.GameInfo.World)
            user.SendError("You're already there.");
        else if (!PartyInviteWorldCommand.CanInviteTo(world) || !world.CanEnter(user.GameInfo.Account))
            user.SendError("You can't join that world anymore.");
        else
            user.ReconnectTo(world);
    }
}

[Command("pinfo", CommandPermissionLevel.Player)]
public class PartyInfoCommand : PartyCommand {
    protected override void Execute(User user, Party party, string args) {
        user.SendInfo(Describe(party));
    }

    public static string Describe(Party party) {
        return $"Party {party.Id}, led by {party.LeaderName}. " +
               $"Members ({party.Members.Count}/{party.MaxSize}): {string.Join(", ", party.Members.Values)}";
    }
}

[Command("partyinfo", CommandPermissionLevel.Moderator, "pt")]
public class AnyPartyInfoCommand : Command {
    public override async Task ExecuteAsync(User user, string args) {
        if (args.Trim() == "all") {
            user.SendInfo($"There are {PartyManager.Parties.Count()} parties.");
            foreach (var i in PartyManager.Parties)
                user.SendInfo(PartyInfoCommand.Describe(i));
            return;
        }

        if (!int.TryParse(args, out var id)) {
            user.SendHelp("Usage: /partyinfo (party id or all)");
            return;
        }

        var party = PartyManager.GetParty(id);
        if (party == null)
            user.SendError("That party doesn't exist.");
        else
            user.SendInfo(PartyInfoCommand.Describe(party));
    }
}
