using Common;
using Common.Network;
using Common.Structs;
using Common.Utilities.Collections;

namespace GameServer.Game.Network.Messaging.Outgoing;

public readonly record struct ShowEffect(
    byte EffectType,
    EntityId TargetId,
    int Color,
    float EffectParam,
    WorldPosData Pos1,
    WorldPosData Pos2) : IOutgoingPacket {
    public PacketId ID => PacketId.SHOWEFFECT;

    public void Write(ref SpanWriter wtr) {
        wtr.Write(EffectType);

        // Every effect has its own layout
        switch ((ShowEffectIndex)EffectType) {
            case ShowEffectIndex.Heal:
            case ShowEffectIndex.Poison:
            case ShowEffectIndex.Ring:
            case ShowEffectIndex.Flash:
            case ShowEffectIndex.Inspired:
                wtr.Write(TargetId.Value);
                wtr.WriteColor(Color);
                break;
            case ShowEffectIndex.Teleport:
            case ShowEffectIndex.Jitter:
                wtr.Write(Pos1);
                break;
            case ShowEffectIndex.Stream:
                wtr.Write(Pos1);
                wtr.Write(Pos2);
                wtr.WriteColor(Color);
                break;
            case ShowEffectIndex.Nova:
                wtr.Write(TargetId.Value);
                wtr.WriteColor(Color);
                wtr.Write(new WorldPosData(EffectParam, 0)); // The client reads the radius from a position
                break;
            case ShowEffectIndex.Throw:
                wtr.Write(TargetId.Value);
                wtr.Write(Pos1);
                wtr.WriteColor(Color);
                wtr.Write((int)EffectParam); // How long it takes to land, in milliseconds
                break;
            case ShowEffectIndex.Line:
            case ShowEffectIndex.Flow:
            case ShowEffectIndex.Lightning:
            case ShowEffectIndex.Coneblast:
                wtr.Write(TargetId.Value);
                wtr.Write(Pos1);
                wtr.WriteColor(Color);
                break;
            case ShowEffectIndex.Burst:
            case ShowEffectIndex.Collapse:
                wtr.Write(TargetId.Value);
                wtr.Write(Pos1);
                wtr.Write(Pos2);
                wtr.WriteColor(Color);
                break;
            case ShowEffectIndex.ThrowProjectile:
                wtr.Write(TargetId.Value);
                wtr.Write(Pos1);
                wtr.Write(Pos2);
                break;
        }
    }
}