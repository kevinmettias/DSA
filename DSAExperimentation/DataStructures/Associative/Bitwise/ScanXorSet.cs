using DSAExperimentation.DataStructures.Graphs.Dags.Trees.Tries;

namespace DSAExperimentation.DataStructures.Associative.Bitwise;

// The problem-minimal maximum-XOR set (program S, rung 7; IMaxXorSet): the values in a hash set, a membership test
// one lookup and a prefix test or a maximum XOR a scan of every value - O(1) to insert, O(n) to ask, no bits kept
// apart. What wins when the set is small.
/// <summary>A set of ints whose prefix and maximum-XOR questions are answered by scanning every value.</summary>
/// <param name="values">The values, which this set owns.</param>
public readonly struct ScanXorSet(HashSet<int> values) : IMaxXorSet<ScanXorSet>
{
    /// <inheritdoc/>
    public int Count => values.Count;

    /// <inheritdoc/>
    public static ScanXorSet Empty() => new([]);

    /// <inheritdoc/>
    public void Insert(int value) => values.Add(value);

    /// <inheritdoc/>
    public bool HasKey(int value) => values.Contains(value);

    /// <inheritdoc/>
    public bool HasPrefix(int value, int bits)
    {
        ArgumentOutOfRangeException.ThrowIfNegative(bits);
        ArgumentOutOfRangeException.ThrowIfGreaterThan(bits, BitwiseConstants.Bits);

        if (bits == 0)
        {
            return values.Count > 0;
        }

        var shift = BitwiseConstants.Bits - bits;
        var prefix = (uint)value >> shift;

        return values.Any(held => (uint)held >> shift == prefix);
    }

    /// <inheritdoc/>
    public bool TryMaxXor(int value, out int result)
    {
        result = 0;

        if (values.Count == 0)
        {
            return false;
        }

        var best = 0u;

        foreach (var held in values)
        {
            best = Math.Max(best, (uint)(held ^ value));
        }

        result = (int)best;

        return true;
    }
}
