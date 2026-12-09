using DSAExperimentation.DataStructures.Graphs.Dags.Trees.Tries;

namespace DSAExperimentation.DataStructures.Associative.Bitwise;

// The XOR multiset without a trie (program S; the implicit-trie arm of IXorMultiset): every copy in one array sorted
// as unsigned bit patterns, duplicates side by side, so every prefix is one contiguous run and a run's length is the
// count a counted trie keeps at a node. A maximum XOR and a count below a limit each walk the bits from the top,
// splitting the run where the bit turns on by binary search - O(32 log n) where the trie is O(32) - and an insert or
// a removal shifts the array, O(n). A list cannot hold more than int.MaxValue copies, so the count never wraps.
/// <summary>A multiset of ints kept sorted as unsigned bit patterns, its prefixes contiguous runs.</summary>
/// <param name="copies">The copies, sorted as unsigned, which this multiset owns.</param>
public readonly struct SortedXorMultiset(List<int> copies) : IXorMultiset<SortedXorMultiset>
{
    /// <inheritdoc/>
    public int Count => copies.Count;

    /// <inheritdoc/>
    public static SortedXorMultiset Empty() => new([]);

    /// <inheritdoc/>
    public void Insert(int value)
    {
        var place = BitPatternRuns.LowerBound(copies, (uint)value);
        copies.Insert(place, value);
    }

    /// <inheritdoc/>
    public bool TryRemove(int value)
    {
        var place = BitPatternRuns.LowerBound(copies, (uint)value);

        if (place == copies.Count || copies[place] != value)
        {
            return false;
        }

        copies.RemoveAt(place);

        return true;
    }

    /// <inheritdoc/>
    public bool TryMaxXor(int value, out int result)
    {
        result = 0;

        if (copies.Count == 0)
        {
            return false;
        }

        result = copies[BitPatternRuns.MaxXorPartner(copies, value)] ^ value;

        return true;
    }

    /// <inheritdoc/>
    public int CountXorBelow(int value, int limit)
    {
        var (low, high, below) = (0, copies.Count, 0);

        for (var bit = BitwiseConstants.Bits - 1; bit >= 0 && low < high; bit--)
        {
            var split = BitPatternRuns.FirstWithBit(copies, low, high, bit);
            var valueBit = BitPatternRuns.BitOf(value, bit);
            var (same, differs) = SidesOf(low, split, high, valueBit);

            if (BitPatternRuns.BitOf(limit, bit) == 1)
            {
                below += same.High - same.Low;
                (low, high) = differs;
            }
            else
            {
                (low, high) = same;
            }
        }

        return below;
    }

    // The run whose bit matches the value's - its XOR bit zero - and the run whose bit differs.
    private static ((int Low, int High) Same, (int Low, int High) Differs) SidesOf(int low, int split, int high, int valueBit)
    {
        if (valueBit == 0)
        {
            return ((low, split), (split, high));
        }

        return ((split, high), (low, split));
    }

}
