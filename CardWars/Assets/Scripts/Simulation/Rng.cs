using System;

namespace CardWars
{

/// <summary>
/// Seedable RNG (SplitMix64). Simulation code must not use UnityEngine.Random.
/// </summary>
public struct Rng
{
    private uint _state;

    public Rng(uint seed)
    {
        _state = seed == 0u ? 0x9E3779B9u : seed;
    }

    public uint NextUInt()
    {
        uint z = (_state += 0x9E3779B9u);
        z = (z ^ (z >> 16)) * 0x85EBCA6Bu;
        z = (z ^ (z >> 13)) * 0xC2B2AE35u;
        return z ^ (z >> 16);
    }

    public int NextInt(int minInclusive, int maxExclusive)
    {
        if (maxExclusive <= minInclusive)
            throw new ArgumentOutOfRangeException();
        return minInclusive + (int)(NextUInt() % (uint)(maxExclusive - minInclusive));
    }

    public bool NextBool()
    {
        return (NextUInt() & 1u) == 1u;
    }
}
}
