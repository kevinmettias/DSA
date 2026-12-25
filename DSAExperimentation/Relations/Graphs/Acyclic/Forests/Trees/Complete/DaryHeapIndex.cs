namespace DSAExperimentation.Relations.Graphs.Acyclic.Forests.Trees.Complete;

// The general d-ary configuration of ICompleteTreeIndex: a wider tree is shallower, so sift-down
// examines more children per level over fewer levels - the tradeoff the review's heap discussion
// states. The branching factor is part of the configuration, so the witness carries it. It is kept less two, so that
// the default value of the type is the binary heap and not a tree whose first child sits before the root.
/// <summary>Positions in a complete d-ary tree packed level by level into a flat array.</summary>
/// <param name="branchingFactor">How many children an interior node has, at least 2.</param>
/// <exception cref="ArgumentOutOfRangeException"><paramref name="branchingFactor"/> is below 2.</exception>
public readonly struct DaryHeapIndex(int branchingFactor) : ICompleteTreeIndex
{
    private readonly int _branchingFactorLessTwo = branchingFactor >= 2
        ? branchingFactor - 2
        : throw new ArgumentOutOfRangeException(nameof(branchingFactor), branchingFactor, "A complete d-ary heap needs at least two children per interior node.");

    /// <summary>How many children an interior node has; two by default.</summary>
    public int BranchingFactor => _branchingFactorLessTwo + 2;

    /// <summary>Finds where a node's parent sits in a d-ary tree.</summary>
    /// <param name="index">The 0-based position of any node except the root.</param>
    /// <returns>The 0-based position of that node's parent.</returns>
    public int Parent(int index) => (index - 1) / BranchingFactor;

    /// <summary>Finds where a node's first child sits in a d-ary tree.</summary>
    /// <param name="index">The 0-based position of the node.</param>
    /// <returns>The 0-based position of that node's first child; later children sit at successive positions.</returns>
    public int FirstChild(int index) => (BranchingFactor * index) + 1;
}
