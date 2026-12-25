using System.Numerics;

namespace Common.Utilities;

public unsafe struct BitMask256 {
    public bool IsEmpty => !_notEmpty;
    
    private fixed uint _bits[8];
    private bool _notEmpty;

    public void Set(int index) {
        if (index < 0 || index > 255)
            return;
        _bits[index >> 5] |= 1u << (index & 31);
        _notEmpty = true;
    }

    public bool IsSet(int index) {
        if (index < 0 || index > 255)
            return false;
        return (_bits[index >> 5] & (1u << (index & 31))) != 0;
    }

    // Returns the first bit set from the given index onwards, or -1 if there's none
    public int NextSetBit(int index) {
        if (index < 0 || index > 255)
            return -1;

        var word = index >> 5;
        var bits = _bits[word] & (uint.MaxValue << (index & 31));
        while (bits == 0) {
            if (++word == 8)
                return -1;
            bits = _bits[word];
        }

        return (word << 5) + BitOperations.TrailingZeroCount(bits);
    }

    public void Clear() {
        for (var i = 0; i < 8; i++)
            _bits[i] = 0;
        _notEmpty = false;
    }
}