using DSAExperimentation.DataStructures.Graphs.Contracts.Topologies;

namespace DSAExperimentation.DataStructures.Graphs.Dags.Trees.Binary.Segment;

// The segment tree arena's live node indices as a dense universe, ranked the way GridVertices ranks a
// board's open cells: the layout names each live index's rank once, so VertexAt and IndexOf read a
// table instead of scanning, and an arena slot the recursion never visits is not a vertex.
/// <summary>The live node indices of a segment tree's arena, as a dense vertex universe.</summary>
public readonly struct SegmentTreeVertices : IDenseVertices<int>
{
    private readonly SegmentTreeArenaLayout _layout;

    /// <inheritdoc/>
    public int Count => _layout.LiveCount;

    /// <summary>Witnesses the arena of a segment tree of a given leaf count.</summary>
    /// <param name="leafCount">The number of leaves the tree covers.</param>
    public SegmentTreeVertices(int leafCount) => _layout = new SegmentTreeArenaLayout(leafCount);

    /// <inheritdoc/>
    public int VertexAt(int index)
    {
        ArgumentOutOfRangeException.ThrowIfNegative(index);
        ArgumentOutOfRangeException.ThrowIfGreaterThanOrEqual(index, _layout.LiveCount);

        return _layout.Nodes[index];
    }

    /// <inheritdoc/>
    public int IndexOf(int vertex)
    {
        if (vertex < 0 || vertex >= _layout.Rank.Length)
        {
            return -1;
        }

        return _layout.Rank[vertex];
    }
}
