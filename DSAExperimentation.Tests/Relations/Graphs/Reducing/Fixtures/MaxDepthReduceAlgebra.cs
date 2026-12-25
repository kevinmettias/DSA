using DSAExperimentation.Relations.Graphs.Reducing;

namespace DSAExperimentation.Tests.Relations.Graphs.Reducing.Fixtures;

// The deepest depth a walk enters: the tree's height in edges, whatever the order.
internal readonly struct MaxDepthReduceAlgebra<TVertex> : IReduceAlgebra<TVertex, int>
{
    public static int Seed => 0;

    public static int Enter(int state, TVertex node, int depth) => Math.Max(state, depth);
}
