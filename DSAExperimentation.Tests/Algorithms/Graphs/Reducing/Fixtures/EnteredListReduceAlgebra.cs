using DSAExperimentation.Algorithms.Graphs.Reducing;

namespace DSAExperimentation.Tests.Algorithms.Graphs.Reducing.Fixtures;

// Lists the nodes in the order a walk enters them: pre-order under depth-first, in-order under the
// binary tier's in-order.
internal readonly struct EnteredListReduceAlgebra<TVertex> : IReduceAlgebra<TVertex, List<TVertex>>
{
    public static List<TVertex> Seed => [];

    public static List<TVertex> Enter(List<TVertex> state, TVertex node, int depth)
    {
        state.Add(node);
        return state;
    }
}
