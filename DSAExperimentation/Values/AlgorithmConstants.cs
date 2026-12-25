namespace DSAExperimentation.Values;

// Shared tuning knobs for algorithms that halve a range or branch a complete binary tree
// (BinarySearch, MergeSort, Heap, SegmentTree) - not a shared Representation type, just the bare
// numeric constants each would otherwise redeclare identically.
//
// HalvingFactor is read by everything that splits at the middle, not only by those four: the
// bisections inside the LeetCode solutions (FindInMountainArray, FruitsIntoBasketsIII,
// KokoEatingBananas, SplitArrayLargestSum and the rest) and the benchmark fixtures that seed a
// generated input at half its length all divide by the same 2 for the same reason, and each
// used to hold a private copy of it under a name of its own choosing.
//
// It is built from no shape at all, so it lives with the values, whichever family reads it (N149,
// Program Y batch 4).
// HalvingFactor, BranchingFactor and DoublingFactor
// happen to share a value (2) but not a meaning - one is the divisor a range is split by, one is
// how many children a node has, and one is what a quantity is multiplied by at each step - so they
// stay three named constants, not one reused under three names.
/// <summary>Numeric constants shared by code that halves a range or branches a complete binary tree.</summary>
public static class AlgorithmConstants
{
    public const int HalvingFactor = 2;
    public const int BranchingFactor = 2;

    /// <summary>The factor a quantity grows by when it doubles at each step, as a suffix array's sorted prefix length does.</summary>
    public const int DoublingFactor = 2;
}
