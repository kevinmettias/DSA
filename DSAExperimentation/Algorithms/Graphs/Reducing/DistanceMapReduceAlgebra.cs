namespace DSAExperimentation.Algorithms.Graphs.Reducing;

// Proof that a runtime-parameterized query doesn't always need a bespoke facade
// (contrast LowestCommonAncestor): "distance to some specific target" only needs to
// know the target to answer the question, not to compute the answer - Enter can
// record every reachable node's distance with zero knowledge of which one the
// caller actually wants, purely structurally, and the runtime lookup happens after
// the reduce completes, in ordinary code. What it gives up is stopping early: it
// computes distances to every reachable node, not just one target. A caller that wants
// one target uses BreadthFirstDistances.To, whose algebra is done once it enters the
// target (IReduceAlgebra.IsDone).
//
// Topology-agnostic, not grid-specific - works for any TNode reachable from any
// IGraphTopology-compatible root.
/// <summary>
/// A reduce algebra mapping each node it enters to its depth, its shortest edge count in breadth-first order.
/// </summary>
public readonly struct DistanceMapReduceAlgebra<TNode> : IReduceAlgebra<TNode, Dictionary<TNode, int>>
    where TNode : notnull
{
    public static Dictionary<TNode, int> Seed => [];

    public static Dictionary<TNode, int> Enter(Dictionary<TNode, int> state, TNode node, int depth)
    {
        state[node] = depth;
        return state;
    }
}
