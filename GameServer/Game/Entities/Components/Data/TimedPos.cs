using Common.Network;
using Common.Structs;

namespace GameServer.Game.Entities.Components.Data;

// Where something was at a given time of a client's clock
public readonly record struct TimedPos(int Time, WorldPosData Pos) {
    public static TimedPos[] ReadArray(ref SpanReader rdr) {
        var ret = new TimedPos[rdr.ReadUInt16()];
        for (var i = 0; i < ret.Length; i++)
            ret[i] = new TimedPos(rdr.ReadInt32(), WorldPosData.Read(ref rdr));
        return ret;
    }
}
