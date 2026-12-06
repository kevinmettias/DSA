using DSAExperimentation.DataStructures.Graphs.Contracts.Ordering;
using DSAExperimentation.DataStructures.Graphs.Contracts.Topologies;

namespace DSAExperimentation.DataStructures.Graphs.Dags.Trees.Forests;

// The update tree a Fenwick array holds implicitly, as an instance topology: positions are 1-based,
// a position's children are the positions whose update step reaches it, and a position whose step
// passes the end is a root, so the vertices form a forest and each component has unique ancestry.
// RangeFenwickTree needs no witness of its own: it is FenwickTree over the direct product of a group
// with itself, so this witness instantiates for its element type.
/// <summary>The update tree a Fenwick array holds, as its 1-based positions' children.</summary>
public readonly struct FenwickUpdateTreeSuccessors : ITreeSuccessors<int, OffsetChildren>
{
    private readonly FenwickForestLayout _layout;

    /// <summary>The positions whose update step passes the array's end, the forest's roots in position order.</summary>
    public IReadOnlyList<int> Roots => _layout.Roots;

    /// <summary>Reads the update tree a Fenwick array of a given size holds.</summary>
    /// <param name="size">The number of elements the array covers.</param>
    public FenwickUpdateTreeSuccessors(int size) => _layout = FenwickForestLayout.UpdateTree(size);

    /// <inheritdoc/>
    public OffsetChildren Successors(int vertex) => _layout.Successors(vertex);
}
