using System.Numerics;

namespace DSAExperimentation.Domain.Computing.Hashing;

// The pair's counterpart of ProcessIndependentStringComparer, and needed for the same reason: a value
// tuple hashes through HashCode.Combine, whose seed .NET draws afresh in every process. The hash here is
// xxHash32 with seed zero over the pair's eight little-endian bytes, which is the function
// HashCode.Combine computes for two numbers with its seed fixed, so a table keyed by pairs does the same
// arithmetic per lookup as under the default comparer.
/// <summary>A comparer of number pairs whose hash is a specified function of the two numbers, the same in every process.</summary>
public sealed class ProcessIndependentPairComparer : IEqualityComparer<(int First, int Second)>
{
    // The primes, rotation and shifts xxHash32 publishes. Its first prime serves only inputs of sixteen
    // bytes and more, and those left over after the last whole four.
    private const uint Prime2 = 2246822519;
    private const uint Prime3 = 3266489917;
    private const uint Prime4 = 668265263;
    private const uint Prime5 = 374761393;
    private const int LaneRotation = 17;
    private const int FirstAvalancheShift = 15;
    private const int SecondAvalancheShift = 13;
    private const int ThirdAvalancheShift = 16;
    private const uint PairBytes = 2 * sizeof(int);

    /// <summary>The one instance, which holds no state; a caller may pass it wherever an equality comparer is taken.</summary>
    public static ProcessIndependentPairComparer Instance { get; } = new();

    private ProcessIndependentPairComparer()
    {
    }

    /// <summary>Compares two pairs number by number, exactly as the default comparer does.</summary>
    /// <param name="x">One pair.</param>
    /// <param name="y">The other pair.</param>
    /// <returns>True when both numbers agree; otherwise false.</returns>
    public bool Equals((int First, int Second) x, (int First, int Second) y) =>
        x.First == y.First && x.Second == y.Second;

    /// <summary>Hashes a pair with 32-bit xxHash, seed zero, over its eight little-endian bytes.</summary>
    /// <param name="obj">The pair to hash.</param>
    /// <returns>The same value in every process and runtime for the same pair.</returns>
    public int GetHashCode((int First, int Second) obj)
    {
        var hash = WithLane(WithLane(Prime5 + PairBytes, obj.First), obj.Second);

        return unchecked((int)Avalanche(hash));
    }

    private static uint WithLane(uint hash, int lane) =>
        BitOperations.RotateLeft(hash + (unchecked((uint)lane) * Prime3), LaneRotation) * Prime4;

    private static uint Avalanche(uint hash)
    {
        hash ^= hash >> FirstAvalancheShift;
        hash *= Prime2;
        hash ^= hash >> SecondAvalancheShift;
        hash *= Prime3;
        hash ^= hash >> ThirdAvalancheShift;

        return hash;
    }
}
