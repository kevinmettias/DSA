using DSAExperimentation.DataStructures.Graphs.Contracts.Ordering;
using DSAExperimentation.DataStructures.Graphs.Contracts.Topologies;

namespace DSAExperimentation.DataStructures.Graphs.Dags.Trees.Binary.Segment;

// The segment tree's arena recursion as an instance topology: node 0 covers the leaves, a node whose
// range splits leads to the two children SegmentRange.Split names, and a leaf leads nowhere. The
// layout is the structure's own, built once from the leaf count, so a fold over this witness walks
// the same arena the tree's own folds visit (SegmentRangeSplit).
/// <summary>The binary tree a segment tree's arena holds, as its node indices' children.</summary>
public readonly struct SegmentTreeSuccessors : ITreeSuccessors<int, OffsetChildren>
{
    private readonly SegmentTreeArenaLayout _layout;

    /// <summary>Reads the arena a segment tree of a given leaf count lays out.</summary>
    /// <param name="leafCount">The number of leaves the tree covers.</param>
    public SegmentTreeSuccessors(int leafCount) => _layout = new SegmentTreeArenaLayout(leafCount);

    /// <inheritdoc/>
    public OffsetChildren Successors(int vertex) => _layout.Successors(vertex);
}
