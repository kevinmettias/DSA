using DSAExperimentation.Algorithms.Graphs.Reducing;

namespace DSAExperimentation.Tests.Algorithms.Graphs.Reducing.Fixtures;

// Lists the nodes in the order a depth-first walk leaves them: post-order.
internal readonly struct ExitedListReduceAlgebra<TVertex> : IReduceAlgebra<TVertex, List<TVertex>>
{
    public static List<TVertex> Seed => [];

    public static bool NeedsExit => true;

    public static List<TVertex> Exit(List<TVertex> state, TVertex node, int depth)
    {
        state.Add(node);
        return state;
    }
}
