namespace GameServer.Game.Network;

// The client has the same one with the same seed, so both get the same numbers as long as they ask for them equally often
public class ClientRandom {
    private uint _seed;

    public ClientRandom(uint seed) {
        _seed = seed;
    }

    public uint NextInt() {
        return Gen();
    }

    // Both limits are included
    public static int ToRange(uint value, int min, int max) {
        return min + (int)(value % (uint)(Math.Max(min, max) - min + 1));
    }

    private uint Gen() {
        var lb = 16807 * (_seed & 0xFFFF);
        var hb = 16807 * (_seed >> 16);
        lb += (hb & 32767) << 16;
        lb += hb >> 15;
        if (lb > 2147483647)
            lb -= 2147483647;
        return _seed = lb;
    }
}