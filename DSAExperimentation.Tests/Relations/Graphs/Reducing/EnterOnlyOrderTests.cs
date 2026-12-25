using DSAExperimentation.Relations.Graphs;
using DSAExperimentation.Relations.Graphs.Acyclic.Forests.Trees.Binary;
using DSAExperimentation.Relations.Graphs.Acyclic.Forests.Trees.Binary.Reducing;
using DSAExperimentation.Relations.Graphs.Acyclic.Forests.Trees.Reducing;
using DSAExperimentation.Relations.Graphs.Acyclic.Forests.Trees.Tries;
using DSAExperimentation.Relations.Graphs.Reducing;
using DSAExperimentation.Tests.Relations.Graphs.Fixtures;
using DSAExperimentation.Tests.Relations.Graphs.Reducing.Fixtures;
using Trie = DSAExperimentation.Relations.Graphs.Acyclic.Forests.Trees.Tries.TrieNode<DSAExperimentation.Relations.Graphs.Acyclic.Forests.Trees.Tries.HashedChildren<int>, int>;

namespace DSAExperimentation.Tests.Relations.Graphs.Reducing;

// The orders with no moment at which a subtree is finished - breadth-first, swept or indexed, and
// in-order, over nodes or over slots - raise Enter alone. An algebra whose answer comes from Exit would
// get its seed back from any of them, which reads as an answer, so each refuses it from every entry
// point it has. Depth-first, which raises both, takes it.
public sealed class EnterOnlyOrderTests
{
    [Fact]
    public void BreadthFirst_AlgebraThatNeedsExit_IsRefused()
    {
        var root = TestTrees.NArySample();

        AssertRefused(() => Reduce.Tree<
            TestNode, TestTopology, ListChildren<TestNode>,
            BreadthFirstReduceOrder<TestNode>, ExitedListReduceAlgebra<TestNode>, List<TestNode>>(root));
        AssertRefused(() => Reduce.GraphFromAll<
            TestNode, TestTopology, ListChildren<TestNode>,
            BreadthFirstReduceOrder<TestNode>, ExitedListReduceAlgebra<TestNode>, List<TestNode>>([root], []));
    }

    [Fact]
    public void InOrder_AlgebraThatNeedsExit_IsRefused()
    {
        var root = new BinaryTreeNode<int>(1);

        AssertRefused(() => Reduce.Tree<
            BinaryTreeNode<int>, BinaryTreeTopology<int>, BinaryTreeChildren<int>,
            InOrderReduceOrder<int>, ExitedListReduceAlgebra<BinaryTreeNode<int>>, List<BinaryTreeNode<int>>>(root));
        AssertRefused(() => Reduce.GraphFromAll<
            BinaryTreeNode<int>, BinaryTreeTopology<int>, BinaryTreeChildren<int>,
            InOrderReduceOrder<int>, ExitedListReduceAlgebra<BinaryTreeNode<int>>, List<BinaryTreeNode<int>>>([root], []));
    }

    [Fact]
    public void InOrderOverSlots_AlgebraThatNeedsExit_IsRefused()
    {
        var form = SearchTreeForms.SearchTree();
        var source = new BinaryTreeFormSlotsSource<int>(form);

        AssertRefused(() => Reduce.Binary<
            BinaryTreeFormSlotsSource<int>, int, BinaryTreeFormSlots<int>,
            InOrderSlotReduceOrder<int, BinaryTreeFormSlots<int>>, ExitedListReduceAlgebra<int>, List<int>>(source, form.Root, []));
    }

    [Fact]
    public void Sweep_AlgebraThatNeedsExit_IsRefused()
        => AssertRefused(() => SweepReduce.BreadthFirst<
            HashedTrieSuccessors<int>, Trie, HashedTrieChildren<int>, HashedChildrenCursor<int>,
            ExitedListReduceAlgebra<Trie>, List<Trie>>(default, new Trie(), []));

    // One half that needs Exit is enough: the pair's answer holds that half's.
    [Fact]
    public void BreadthFirst_PairWithOneHalfThatNeedsExit_IsRefused()
    {
        var root = TestTrees.NArySample();

        AssertRefused(() => Reduce.Tree<
            TestNode, TestTopology, ListChildren<TestNode>, BreadthFirstReduceOrder<TestNode>,
            ZipReduceAlgebra<TestNode, int, List<TestNode>, CountNodesReduceAlgebra, ExitedListReduceAlgebra<TestNode>>,
            (int, List<TestNode>)>(root));
        AssertRefused(() => Reduce.Tree<
            TestNode, TestTopology, ListChildren<TestNode>, BreadthFirstReduceOrder<TestNode>,
            ZipReduceAlgebra<TestNode, List<TestNode>, int, ExitedListReduceAlgebra<TestNode>, CountNodesReduceAlgebra>,
            (List<TestNode>, int)>(root));
    }

    [Fact]
    public void DepthFirst_AlgebraThatNeedsExit_LeavesTheNodesInPostOrder()
    {
        var left = Reduce.Tree<
            TestNode, TestTopology, ListChildren<TestNode>,
            DepthFirstReduceOrder<TestNode>, ExitedListReduceAlgebra<TestNode>, List<TestNode>>(TestTrees.NArySample());

        Assert.Equal(["E", "F", "B", "C", "G", "D", "A"], left.Select(node => node.Name));
    }

    private static void AssertRefused(Func<object> reduce) => Assert.Throws<NotSupportedException>(reduce);
}
