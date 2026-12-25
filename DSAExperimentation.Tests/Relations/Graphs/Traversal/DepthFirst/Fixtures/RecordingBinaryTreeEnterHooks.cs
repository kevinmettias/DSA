using DSAExperimentation.Relations.Graphs.Acyclic.Forests.Trees.Binary;
using DSAExperimentation.Relations.Graphs.Traversal.DepthFirst;

namespace DSAExperimentation.Tests.Relations.Graphs.Traversal.DepthFirst.Fixtures;

// RecordingEnterHooks over a BinaryTreeNode, recording each node's value.
internal readonly struct RecordingBinaryTreeEnterHooks<TValue>(List<(TValue Value, int Depth)> entered)
    : IDepthFirstHooks<BinaryTreeNode<TValue>>
{
    public void Enter(BinaryTreeNode<TValue> node, int depth) => entered.Add((node.Value, depth));

    public void Exit(BinaryTreeNode<TValue> node, int depth)
    {
    }
}
