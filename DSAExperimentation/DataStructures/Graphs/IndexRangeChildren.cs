namespace DSAExperimentation.DataStructures.Graphs;

// A contiguous run of integer vertices, [first, first + count), computed rather than stored: the
// children of a position in a tree laid out level by level in an array, such as a d-ary heap's (AR2.1).
// Get is O(1) arithmetic. It requires nothing of a topology, so it sits with the general views (§13).
/// <summary>The integer vertices from a first one onward, a given number of them, as a children view.</summary>
/// <param name="first">The first vertex of the run.</param>
/// <param name="count">How many vertices the run holds.</param>
internal readonly struct IndexRangeChildren(int first, int count) : IChildren<int>
{
    /// <inheritdoc/>
    public int Count => count;

    /// <inheritdoc/>
    public int Get(int index) => first + index;
}
