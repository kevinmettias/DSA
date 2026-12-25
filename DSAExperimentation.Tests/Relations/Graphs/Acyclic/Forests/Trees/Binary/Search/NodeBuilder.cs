using DSAExperimentation.Relations.Graphs.Acyclic.Forests.Trees.Binary.Search;
using DSAExperimentation.Relations.Graphs.Acyclic.Forests.Trees.Binary.Search.Augmented;
using DSAExperimentation.Relations.Graphs.Acyclic.Forests.Trees.Binary.Search.Balanced;

namespace DSAExperimentation.Tests.Relations.Graphs.Acyclic.Forests.Trees.Binary.Search;

// Small hand-shaped trees for the policy and rotator tests (program S, R6): a node joined over two given subtrees with
// a given balance word, then refreshed by the rotator under test, so a test states the shape it starts from and reads
// what a repair, a removal or a rotation made of it. The summary is the subtree's size throughout.
internal readonly struct NodeBuilder<TBalance>(SearchTreeRotator<int, int, TBalance, SubtreeSize<int>> rotator)
    where TBalance : struct, ISearchTreeBalance
{
    internal SearchTreeNode<int, int> Join(SearchTreeNode<int, int>? left, int value, SearchTreeNode<int, int>? right, int word = 0)
    {
        var node = new SearchTreeNode<int, int>(value, word, 1) { Left = left, Right = right };
        rotator.Refresh(node);
        return node;
    }

    internal SearchTreeNode<int, int> Leaf(int value, int word = 0) => Join(null, value, null, word);
}
