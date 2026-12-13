namespace LowTide.Core.Randomness;

/// <summary>Seeded random operations used by deterministic simulation systems.</summary>
public interface IRandomService
{
    uint NextUInt32();

    /// <summary>Returns an integer in the inclusive/exclusive interval [minInclusive, maxExclusive).</summary>
    int NextInt32(int minInclusive, int maxExclusive);

    /// <summary>Returns a double in the interval [0, 1).</summary>
    double NextDouble();

    bool NextBoolean();

    T Choose<T>(IReadOnlyList<T> items);
}
