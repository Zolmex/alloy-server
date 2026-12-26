using Common.Network;

namespace GameServer.Game.Network.Messaging.Incoming;

[Packet(PacketId.OPTIONSCHANGED)]
public record OptionsChanged : IIncomingPacket {
    public ClientOptions Options;

    public void Read(ref SpanReader rdr) {
        Options = new ClientOptions {
            AllyDamage = rdr.ReadByte() != 0,
            AllyEntities = rdr.ReadByte() != 0,
            AllyNotifs = rdr.ReadByte() != 0,
            AllyParticles = rdr.ReadByte() != 0,
            AllyShots = rdr.ReadByte() != 0
        };
    }

    public async Task Handle(User user) {
        if (user.GameInfo.State != GameState.Playing)
            return;

        user.GameInfo.Options = Options;
    }
}
