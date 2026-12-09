using DSAExperimentation.DataStructures.Graphs.Dags.Trees.Tries;

namespace DSAExperimentation.DataStructures.Associative.Bitwise;

// The problem-minimal XOR multiset (program S, rung 7; IXorMultiset): every copy in one list, in no order - an insert
// one append, a removal a search and a swap with the last copy, and a maximum XOR or a count below a limit a scan of
// every copy. What wins when the multiset is small. A list cannot hold more than int.MaxValue copies, so the count
// never wraps.
/// <summary>A multiset of ints whose XOR questions are answered by scanning every copy.</summary>
/// <param name="copies">The copies, which this multiset owns.</param>
public readonly struct ScanXorMultiset(List<int> copies) : IXorMultiset<ScanXorMultiset>
{
    /// <inheritdoc/>
    public int Count => copies.Count;

    /// <inheritdoc/>
    public static ScanXorMultiset Empty() => new([]);

    /// <inheritdoc/>
    public void Insert(int value) => copies.Add(value);

    /// <inheritdoc/>
    public bool TryRemove(int value)
    {
        var place = copies.IndexOf(value);

        if (place < 0)
        {
            return false;
        }

        copies[place] = copies[^1];
        copies.RemoveAt(copies.Count - 1);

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

        var best = 0u;

        foreach (var held in copies)
        {
            best = Math.Max(best, (uint)(held ^ value));
        }

        result = (int)best;

        return true;
    }

    /// <inheritdoc/>
    public int CountXorBelow(int value, int limit) => copies.Count(held => (uint)(held ^ value) < (uint)limit);
}
