using DSAExperimentation.DataStructures.Graphs.Contracts.Properties;

namespace DSAExperimentation.Algorithms.Graphs.Walking;

// The graph-safe guard: IGraphTopology promises nothing about cycles or unique ancestry, so each child
// is checked against (and added to) a visited set before being walked. A revisited node is simply
// skipped, cycle or not - unlike CheckedFold, a reduce has no well-definedness problem a cycle could
// break (there's no Combine that needs to see a value which doesn't exist yet), so silent truncation
// is a correct, sufficient answer, not a shortcut.
//
// Where the visited set lives is the property map's axis, not the guard's: TSet is a HashVertexSet for
// any vertex type, the one real allocation the graph path pays that the tree path never needs, or a
// DenseVertexSet when the universe's index is the vertex's own identity, so a walk pays no hash and no
// set entry. One guard over the set contract replaces the hashed and dense guards that each kept their
// own storage.
//
// Deliberately the only graph-safe guard - unlike Fold, there's no useful third tier here. DagFold
// earns its keep over CheckedFold by dropping a *second*, separate cost (the inProgress recursion-stack
// check) once acyclicity is promised, while still paying the completed/memoization cost every DAG
// needs. This guard has no such split: one visited set already does double duty as both "don't
// reprocess a shared descendant" (unavoidable for any DAG, trusted or not) and "don't loop forever"
// (unavoidable for any graph) - there's no second cost a trusted promise could let it shed. And
// matching CheckedFold's throw-on-a-real-cycle fidelity would need the guard to know recursion-stack
// membership, not just "seen" - a cost every guard (including the tree-only one) would pay on every
// call, for a distinction only meaningful to a DFS-shaped walk.
//
// A readonly struct whose one field is the set, itself a struct over shared storage, and every engine
// constrains TGuard to struct: each walk is JIT-specialized for its guard and set, ShouldVisit inlines,
// and copies share the one set, which is what stops a walk looping. Internal: a guard is only useful
// paired with the internal engine, so Reduce and the traversal entry points are the only way in.
internal readonly struct SetVisitGuard<TNode, TSet>(TSet visited) : IVisitGuard<TNode>
    where TNode : notnull
    where TSet : struct, IVertexSet<TNode>
{
    // Not a primary-constructor capture read through a readonly copy: the set is a struct whose state
    // is behind a reference, so reading it through this readonly field copies only that reference.
    private readonly TSet _visited = visited;

    public bool ShouldVisit(TNode node) => _visited.Add(node);
}
