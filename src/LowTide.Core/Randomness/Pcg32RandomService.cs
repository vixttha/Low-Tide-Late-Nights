namespace LowTide.Core.Randomness;

/// <summary>
/// PCG-XSH-RR 32-bit generator. Its algorithm is implemented explicitly so
/// deterministic sequences do not depend on System.Random implementation changes.
/// </summary>
public sealed class Pcg32RandomService : IRandomService
{
    private readonly object _gate = new();
    private readonly ulong _increment;
    private ulong _state;

    public Pcg32RandomService(ulong seed, ulong stream = 54UL)
    {
        _increment = unchecked((stream << 1) | 1UL);
        _state = 0UL;
        _ = NextUInt32Core();
        _state = unchecked(_state + seed);
        _ = NextUInt32Core();
    }

    public uint NextUInt32()
    {
        lock (_gate)
        {
            return NextUInt32Core();
        }
    }

    public int NextInt32(int minInclusive, int maxExclusive)
    {
        if (minInclusive >= maxExclusive)
        {
            throw new ArgumentOutOfRangeException(
                nameof(maxExclusive),
                "maxExclusive must be greater than minInclusive.");
        }

        var range = (uint)((long)maxExclusive - minInclusive);
        var threshold = unchecked(0U - range) % range;

        lock (_gate)
        {
            uint value;
            do
            {
                value = NextUInt32Core();
            }
            while (value < threshold);

            return checked((int)((long)minInclusive + (value % range)));
        }
    }

    public double NextDouble()
    {
        lock (_gate)
        {
            var high = (ulong)(NextUInt32Core() >> 5);
            var low = (ulong)(NextUInt32Core() >> 6);
            var value = (high << 26) | low;
            return value * (1.0 / 9007199254740992.0);
        }
    }

    public bool NextBoolean()
    {
        lock (_gate)
        {
            return (NextUInt32Core() & 1U) == 1U;
        }
    }

    public T Choose<T>(IReadOnlyList<T> items)
    {
        ArgumentNullException.ThrowIfNull(items);
        if (items.Count == 0)
        {
            throw new ArgumentException("At least one item is required.", nameof(items));
        }

        return items[NextInt32(0, items.Count)];
    }

    private uint NextUInt32Core()
    {
        var oldState = _state;
        _state = unchecked(oldState * 6364136223846793005UL + _increment);

        var shifted = (uint)(((oldState >> 18) ^ oldState) >> 27);
        var rotation = (int)(oldState >> 59);

        return (shifted >> rotation) | (shifted << ((-rotation) & 31));
    }
}
