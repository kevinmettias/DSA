using DSAExperimentation.Algorithms.Reducing;

namespace DSAExperimentation.Tests.Algorithms.Reducing.Fixtures;

// The deepest depth a walk enters: the tree's height in edges, whatever the order.
internal readonly struct MaxDepthReduceAlgebra<TVertex> : IReduceAlgebra<TVertex, int>
{
    public static int Seed => 0;

    public static int Enter(int state, TVertex node, int depth) => Math.Max(state, depth);
}
