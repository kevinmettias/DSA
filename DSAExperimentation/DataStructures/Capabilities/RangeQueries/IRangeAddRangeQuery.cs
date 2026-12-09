namespace DSAExperimentation.DataStructures.Capabilities.RangeQueries;

// A range query over a sequence whose ranges take a combined delta (program S): the range-update, range-query
// workload, named because the library answered it twice - RangeFenwickTree, a Fenwick tree over a product group,
// and the lazy segment tree under RangeAddSumOperation - with no boundary to compare them under. Law: after
// RangeAdd(l, r, d), every position in [l, r] holds its old value combined with d, no other position changes, and
// every Query reads the sequence as it now is.
/// <summary>A range query over a sequence whose ranges take combined deltas.</summary>
/// <typeparam name="Element">The element type.</typeparam>
public interface IRangeAddRangeQuery<Element> : IRangeQuery<Element>
{
    /// <summary>Combines a delta into every element of an inclusive range.</summary>
    /// <param name="left">The range's first index.</param>
    /// <param name="right">The range's last index.</param>
    /// <param name="delta">The delta.</param>
    /// <exception cref="ArgumentOutOfRangeException">The range leaves the sequence or is inverted.</exception>
    void RangeAdd(int left, int right, Element delta);
}
