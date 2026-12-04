namespace DSAExperimentation.Algorithms.Walking;

// The one axis that actually differs between a tree-only walk and a graph-safe
// walk: whether a child needs to be checked against a visited-set before being
// recursed into or enqueued. Instance members rather than static-abstract like
// TOrder/TStep - the graph-safe guard carries real state (the HashSet itself), so
// it has to be a value threaded through the walk, not a witness selected purely by
// type. Every engine still constrains TGuard to struct, so each guard is a distinct
// JIT instantiation and ShouldVisit is a direct, inlinable call - instance members
// on a struct type parameter are dispatched as statically as static ones.
//
// Internal, like everything else in this chain. IReduceOrderStrategy is public, so a
// solution can choose depth- or breadth-first, but its Evaluate - the one member
// generic over TGuard - is internal and implemented explicitly by both order
// structs, so there's no accessibility mismatch to resolve. This does not open up
// "pick any guard for any topology" - DepthFirstWalk/BreadthFirstWalk, the only
// things that actually execute a walk against a topology, stay internal, so nothing
// outside this assembly (its test projects aside) can reach one no matter which
// guard it names; and TrackedVisitGuard's
// constructor stays internal too, so outside code cannot construct a working one
// (its default value holds no set and throws on first use). Reduce.Tree/Reduce.Graph
// remain the only way in, and they still choose the guard themselves.
internal interface IVisitGuard<TNode>
    where TNode : notnull
{
    bool ShouldVisit(TNode node);
}
