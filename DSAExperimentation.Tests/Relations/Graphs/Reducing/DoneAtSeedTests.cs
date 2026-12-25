using DSAExperimentation.DataStructures.Sequences.Arrays;
using DSAExperimentation.DataStructures.Sequences.Deques.Stacks;
using DSAExperimentation.Relations.Graphs;
using DSAExperimentation.Relations.Graphs.Acyclic.Forests.Trees.Binary;
using DSAExperimentation.Relations.Graphs.Acyclic.Forests.Trees.Binary.Reducing;
using DSAExperimentation.Relations.Graphs.Acyclic.Forests.Trees.Reducing;
using DSAExperimentation.Relations.Graphs.Acyclic.Forests.Trees.Tries;
using DSAExperimentation.Relations.Graphs.Reducing;
using DSAExperimentation.Tests.Relations.Graphs.Fixtures;
using DSAExperimentation.Tests.Relations.Graphs.Reducing.Fixtures;
using Trie = DSAExperimentation.Relations.Graphs.Acyclic.Forests.Trees.Tries.TrieNode<DSAExperimentation.Relations.Graphs.Acyclic.Forests.Trees.Tries.HashedChildren<int>, int>;
using TrieCursor = DSAExperimentation.Relations.Graphs.Cursors.IndexedFrameCursor<
    DSAExperimentation.Relations.Graphs.Acyclic.Forests.Trees.Tries.TrieNode<DSAExperimentation.Relations.Graphs.Acyclic.Forests.Trees.Tries.HashedChildren<int>, int>,
    DSAExperimentation.Relations.Graphs.Acyclic.Forests.Trees.Tries.HashedTrieSuccessors<int>,
    DSAExperimentation.Relations.Graphs.Acyclic.Forests.Trees.Tries.HashedTrieChildren<int>>;

namespace DSAExperimentation.Tests.Relations.Graphs.Reducing;

// An algebra may have its answer before the first node: the first k keys, asked for with k = 0. Every order hands
// such a seed back without entering the root, from each entry point it has; the algebra here throws if entered.
public sealed class DoneAtSeedTests
{
    private const int Seed = 41;

    [Fact]
    public void DepthFirstAndBreadthFirst_EnterNothing()
    {
        AssertEntersNothing<DepthFirstReduceOrder<TestNode>>();
        AssertEntersNothing<BreadthFirstReduceOrder<TestNode>>();

        static void AssertEntersNothing<TOrder>()
            where TOrder : struct, IReduceOrderStrategy<TestNode>
        {
            var root = TestTrees.NArySample();

            Assert.Equal(Seed, Reduce.Tree<TestNode, TestTopology, ListChildren<TestNode>, TOrder, NeverEntered<TestNode>, int>(root, Seed));
            Assert.Equal(Seed, Reduce.GraphFromAll<TestNode, TestTopology, ListChildren<TestNode>, TOrder, NeverEntered<TestNode>, int>([root], Seed));
        }
    }

    [Fact]
    public void InOrder_OverNodesAndOverSlots_EntersNothing()
    {
        var root = new BinaryTreeNode<int>(1);
        var form = SearchTreeForms.SearchTree();

        Assert.Equal(Seed, Reduce.Tree<
            BinaryTreeNode<int>, BinaryTreeTopology<int>, BinaryTreeChildren<int>,
            InOrderReduceOrder<int>, NeverEntered<BinaryTreeNode<int>>, int>(root, Seed));
        Assert.Equal(Seed, Reduce.GraphFromAll<
            BinaryTreeNode<int>, BinaryTreeTopology<int>, BinaryTreeChildren<int>,
            InOrderReduceOrder<int>, NeverEntered<BinaryTreeNode<int>>, int>([root], Seed));
        Assert.Equal(Seed, Reduce.Binary<
            BinaryTreeFormSlotsSource<int>, int, BinaryTreeFormSlots<int>,
            InOrderSlotReduceOrder<int, BinaryTreeFormSlots<int>>, NeverEntered<int>, int>(new BinaryTreeFormSlotsSource<int>(form), form.Root, Seed));
    }

    [Fact]
    public void Sweep_EntersNothing()
        => Assert.Equal(Seed, SweepReduce.BreadthFirst<
            HashedTrieSuccessors<int>, Trie, HashedTrieChildren<int>, HashedChildrenCursor<int>,
            NeverEntered<Trie>, int>(default, new Trie(), Seed));

    // With no frame to give, even the root would run the walk out of them; an answer already there needs none.
    [Fact]
    public void BoundedDepthFirst_EntersNothingAndNeedsNoFrame()
    {
        var frames = new BoundedStack<WalkFrame<Trie, TrieCursor>, GrowableIndexedBuffer<WalkFrame<Trie, TrieCursor>>>(new GrowableIndexedBuffer<WalkFrame<Trie, TrieCursor>>(), 0);
        var run = BoundedReduce.DepthFirstTree<
            HashedTrieSuccessors<int>, Trie, HashedTrieChildren<int>, TrieCursor,
            NeverEntered<Trie>, int, GrowableIndexedBuffer<WalkFrame<Trie, TrieCursor>>>(default, new Trie(), Seed, frames);

        Assert.Equal(new BoundedRun<int>(RunOutcome.Completed, Seed), run);
    }

    private readonly struct NeverEntered<TNode> : IReduceAlgebra<TNode, int>
    {
        public static int Seed => 0;

        public static bool StopsEarly => true;

        public static int Enter(int state, TNode node, int depth) => throw new InvalidOperationException("The seed was already the answer.");

        public static bool IsDone(int state) => true;
    }
}
