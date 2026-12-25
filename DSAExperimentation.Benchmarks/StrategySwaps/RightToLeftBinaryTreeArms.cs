using DSAExperimentation.Relations.Graphs.Acyclic.Forests.Trees.Binary;
using DSAExperimentation.Relations.Graphs.Acyclic.Forests.Trees.Bounded;
using DSAExperimentation.Relations.Graphs.Acyclic.Positional;
using DSAExperimentation.Relations.Graphs.Positional;

namespace DSAExperimentation.Benchmarks.StrategySwaps;

// The six arms of IRightToLeftBinaryTree built over one workload (program S), for the readings to run on: the
// dedicated tree from the child arrays, the bounded tree from the positions, the positional DAG and graph from the
// labelled edges, and the slot-tree configuration over the arena form and over linked nodes - the last needing no
// state beyond the root node it starts from. Built in a benchmark's setup, outside the timed region.
internal static class RightToLeftBinaryTreeArms
{
    public static (RightToLeftBinaryTree Dedicated, BoundedTreeAsRightToLeftBinaryTree Bounded, PositionalDagAsRightToLeftBinaryTree Dag,
        PositionalGraphAsRightToLeftBinaryTree Graph, SlotTreeAsRightToLeftBinaryTree<int, BinaryTreeFormSlots<int>, BinaryTreeFormSlotsSource<int>> OverForm,
        BinaryTreeNode<int> LinkedRoot) Build(RightToLeftBinaryTreeWorkload workload)
    {
        var graph = new PositionalGraph(workload.VertexCount, workload.Edges);

        return (
            new RightToLeftBinaryTree(workload.Left, workload.Right),
            new BoundedTreeAsRightToLeftBinaryTree(new BoundedTree<BinaryArity>(workload.Positions)),
            new PositionalDagAsRightToLeftBinaryTree(new PositionalDag(graph)),
            new PositionalGraphAsRightToLeftBinaryTree(graph),
            new SlotTreeAsRightToLeftBinaryTree<int, BinaryTreeFormSlots<int>, BinaryTreeFormSlotsSource<int>>(new(workload.Form)),
            workload.Form.ToBinaryTreeNode());
    }
}
