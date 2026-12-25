using DSAExperimentation.DataStructures;
using DSAExperimentation.Relations.Graphs.Acyclic.Forests.Trees;

namespace DSAExperimentation.Relations.Graphs.Acyclic.Forests.Fenwick;

// The query tree a Fenwick array holds implicitly, as an instance topology: positions are 1-based,
// a position's children are the positions whose query step reaches it, and a position whose step
// lands at 0 is a root, so the position 0 the loop stops at is never a vertex. Each component has
// unique ancestry. RangeFenwickTree needs no witness of its own: it is FenwickTree over the direct
// product of a group with itself, so this witness instantiates for its element type.
//
// Realization (ARCHITECTURE.md §21.7): construction-preserved - the layout is computed from the size
// by the query step, which strictly decreases to 0, so each position has one parent and no cycle.
/// <summary>The query tree a Fenwick array holds, as its 1-based positions' children.</summary>
[Represents(typeof(FenwickTree<,>), "query forest")]
[Represents(typeof(PrefixFenwickTree<,>), "query forest")]
public readonly struct FenwickQueryTreeSuccessors : ITreeSuccessors<int, OffsetChildren>
{
    private readonly FenwickForestLayout _layout;

    /// <summary>The positions whose query step lands at 0, the forest's roots in position order.</summary>
    public IReadOnlyList<int> Roots => _layout.Roots;

    /// <summary>Reads the query tree a Fenwick array of a given size holds.</summary>
    /// <param name="size">The number of elements the array covers.</param>
    public FenwickQueryTreeSuccessors(int size) => _layout = FenwickForestLayout.QueryTree(size);

    /// <inheritdoc/>
    public OffsetChildren Successors(int vertex) => _layout.Successors(vertex);
}
