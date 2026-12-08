using DSAExperimentation.DataStructures.Graphs.Dags.Positional;
using DSAExperimentation.DataStructures.Graphs.Dags.Trees.Binary;
using DSAExperimentation.DataStructures.Graphs.Dags.Trees.Bounded;
using DSAExperimentation.DataStructures.Graphs.Positional;

namespace DSAExperimentation.Benchmarks.StrategySwaps;

// The four arms of IRightToLeftBinaryTree built over one workload (program S), for the readings to run on: the
// dedicated tree from the child arrays, the bounded tree from the positions, and the positional DAG and graph from
// the labelled edges, each configured as a right-to-left binary tree. Built in a benchmark's setup, outside the
// timed region.
internal static class RightToLeftBinaryTreeArms
{
    public static (RightToLeftBinaryTree Dedicated, BoundedTreeAsRightToLeftBinaryTree Bounded, PositionalDagAsRightToLeftBinaryTree Dag,
        PositionalGraphAsRightToLeftBinaryTree Graph) Build(RightToLeftBinaryTreeWorkload workload)
    {
        var graph = new PositionalGraph(workload.VertexCount, workload.Edges);

        return (
            new RightToLeftBinaryTree(workload.Left, workload.Right),
            new BoundedTreeAsRightToLeftBinaryTree(new BoundedTree<BinaryArity>(workload.Positions)),
            new PositionalDagAsRightToLeftBinaryTree(new PositionalDag(graph)),
            new PositionalGraphAsRightToLeftBinaryTree(graph));
    }
}
