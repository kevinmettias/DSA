using DSAExperimentation.DataStructures.Graphs.Dags.Trees.Tries;

namespace DSAExperimentation.DataStructures.Associative.Bitwise;

// The maximum-XOR set without a trie (program S; the implicit-trie arm of IMaxXorSet): the values in one array sorted
// as unsigned bit patterns, where every set of values sharing a prefix is one contiguous run - the trie's subtrees,
// laid out in order with no nodes. A prefix test is two binary searches, and a maximum XOR narrows the run one bit at
// a time, each step one binary search for where the bit turns on: O(32 log n) a query against the trie's O(32), with
// one array of n ints in place of up to 32n nodes, and an O(n) insert.
/// <summary>A set of ints kept sorted as unsigned bit patterns, its prefixes contiguous runs.</summary>
/// <param name="values">The values, sorted as unsigned and distinct, which this set owns.</param>
public readonly struct SortedXorSet(List<int> values) : IMaxXorSet<SortedXorSet>
{
    /// <inheritdoc/>
    public int Count => values.Count;

    /// <inheritdoc/>
    public static SortedXorSet Empty() => new([]);

    /// <inheritdoc/>
    public void Insert(int value)
    {
        var place = BitPatternRuns.LowerBound(values, (uint)value);

        if (place == values.Count || values[place] != value)
        {
            values.Insert(place, value);
        }
    }

    /// <inheritdoc/>
    public bool HasKey(int value)
    {
        var place = BitPatternRuns.LowerBound(values, (uint)value);

        return place < values.Count && values[place] == value;
    }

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
        var least = ((uint)value >> shift) << shift;
        var place = BitPatternRuns.LowerBound(values, least);

        return place < values.Count && (uint)values[place] >> shift == (uint)value >> shift;
    }

    /// <inheritdoc/>
    public bool TryMaxXor(int value, out int result)
    {
        result = 0;

        if (values.Count == 0)
        {
            return false;
        }

        result = values[BitPatternRuns.MaxXorPartner(values, value)] ^ value;

        return true;
    }

}
