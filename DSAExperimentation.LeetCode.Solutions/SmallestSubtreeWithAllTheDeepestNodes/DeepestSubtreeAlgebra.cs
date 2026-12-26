using DSAExperimentation.Relations.Graphs.Acyclic.Forests.Trees.Binary;
using DSAExperimentation.Relations.Graphs.Folding;

namespace DSAExperimentation.LeetCode.Solutions.SmallestSubtreeWithAllTheDeepestNodes;

// The deepest nodes lie below the child that is highest, so its answer is the answer here too.
// Where two children are equally high, or there is none, it is this node. The heights are another
// fold's, the tree metrics' own HeightAlgebra.
internal readonly struct DeepestSubtreeAlgebra : IAssistedFoldAlgebra<BinaryTreeNode<int>, int, BinaryTreeNode<int>?>
{
    public BinaryTreeNode<int>? Empty => null;

    public BinaryTreeNode<int>? Combine(
        BinaryTreeNode<int> vertex, int help, ReadOnlySpan<int> childHelps, ReadOnlySpan<BinaryTreeNode<int>?> children) =>
        childHelps switch
        {
            [_] => children[0],
            [var left, var right, ..] when left != right => children[left > right ? 0 : 1],
            _ => vertex,
        };
}
