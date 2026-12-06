using DSAExperimentation.DataStructures.FenwickTree;
using DSAExperimentation.DataStructures.Graph.Contracts.Topologies;

namespace DSAExperimentation.DataStructures.Graph.Dags.Trees.Arrays;

// The query tree's parent step over a Fenwick array's 1-based positions: FenwickIndex's step, and a
// position whose step lands on 0 is a root - 0 holds nothing and is never a vertex. It is the relation
// FenwickQueryTreeSuccessors states the other way round, and that layout is built from this step. The
// tree's prefix query walks it (ParentChain).
//
// The step only ever lowers a position, so whether a parent exists needs no size: the struct is empty.
/// <summary>The query tree a Fenwick array holds, as each 1-based position's parent.</summary>
public readonly struct FenwickQueryTreeParent : IParentStep<int>
{
    /// <inheritdoc/>
    public bool TryParent(int vertex, out int parent)
    {
        parent = FenwickIndex.QueryTreeParent(vertex);

        return parent > 0;
    }
}
