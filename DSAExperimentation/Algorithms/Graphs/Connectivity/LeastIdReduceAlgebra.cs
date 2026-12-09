using DSAExperimentation.Algorithms.Graphs.Reducing;
using DSAExperimentation.DataStructures.Graphs.Adjacency;

namespace DSAExperimentation.Algorithms.Graphs.Connectivity;

// The least id a graph reduce enters (program S): how ReachabilityPartition names a component canonically, by
// its smallest element.
/// <summary>Reduces a walk over adjacency nodes to the least id it enters.</summary>
internal readonly struct LeastIdReduceAlgebra : IReduceAlgebra<AdjacencyNode, int>
{
    /// <inheritdoc/>
    public static int Seed => int.MaxValue;

    /// <inheritdoc/>
    public static int Enter(int state, AdjacencyNode node, int depth) => Math.Min(state, node.Id);
}
