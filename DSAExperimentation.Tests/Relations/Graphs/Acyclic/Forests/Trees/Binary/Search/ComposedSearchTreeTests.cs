using DSAExperimentation.Relations.Graphs.Acyclic.Forests.Trees.Binary.Search;
using DSAExperimentation.Relations.Graphs.Acyclic.Forests.Trees.Binary.Search.Augmented;
using DSAExperimentation.Relations.Graphs.Acyclic.Forests.Trees.Binary.Search.Balanced;
using DSAExperimentation.Relations.Orders.OrderedSets;

namespace DSAExperimentation.Tests.Relations.Graphs.Acyclic.Forests.Trees.Binary.Search;

// What the contract suites cannot see in the composed search tree (program S, R6). The ordered-set and
// order-statistic laws hold even of a tree that never rebalances, so the structure is checked directly: after every
// step of a seeded script of inserts and deletes, the in-order values strictly increase, every node's size summary is
// its subtree's size, and each policy's own invariant holds - exact heights within one of each other for AVL, heap
// order on priorities for the treap. ComposedSearchTreeTests.Shape.cs holds the facts about height, the treap's
// draws, and the plain readings.
public sealed partial class ComposedSearchTreeTests
{
    private const int Seed = 2026;
    private const int Operations = 3000;
    private const int Values = 200;
    private const int Kinds = 3;

    // A balance policy's own invariant at one node, given its two children's heights.
    private interface INodeInvariant
    {
        static abstract void Check(SearchTreeNode<int, int> node, int leftHeight, int rightHeight);
    }

    [Fact]
    public void Insert_TryDelete_UnderNoBalance_KeepOrderAndExactSizes() =>
        AssertEveryStep<NoBalance, NoInvariant>(
            new ComposedSearchTree<int, NaturalOrderComparer<int>, NoBalance, SubtreeSize<int>, int>(default, default));

    [Fact]
    public void Insert_TryDelete_UnderHeightBalance_KeepHeightsExactAndBalanced() =>
        AssertEveryStep<HeightBalance, HeightInvariant>(
            new ComposedSearchTree<int, NaturalOrderComparer<int>, HeightBalance, SubtreeSize<int>, int>(default, default));

    [Fact]
    public void Insert_TryDelete_UnderPriorityBalance_KeepHeapOrder() =>
        AssertEveryStep<PriorityBalance, HeapInvariant>(
            new ComposedSearchTree<int, NaturalOrderComparer<int>, PriorityBalance, SubtreeSize<int>, int>(
                default, new PriorityBalance(new Random(Seed))));

    private static void AssertEveryStep<TBalance, TInvariant>(
        ComposedSearchTree<int, NaturalOrderComparer<int>, TBalance, SubtreeSize<int>, int> tree)
        where TBalance : struct, ISearchTreeBalance
        where TInvariant : struct, INodeInvariant
    {
        var random = new Random(Seed);

        for (var operation = 0; operation < Operations; operation++)
        {
            var value = random.Next(Values);

            if (random.Next(Kinds) == 0)
            {
                tree.TryDelete(value);
            }
            else
            {
                tree.Insert(value);
            }

            Assert.Equal(tree.Count, AssertSubtree<TInvariant>(tree.Root, long.MinValue, long.MaxValue).Size);
        }
    }

    // Walks a subtree, holding its values strictly between two bounds, each summary to its subtree's size and each
    // node to the policy's invariant; returns the subtree's size and height.
    private static (int Size, int Height) AssertSubtree<TInvariant>(SearchTreeNode<int, int>? node, long low, long high)
        where TInvariant : struct, INodeInvariant
    {
        if (node is null)
        {
            return (0, 0);
        }

        Assert.InRange(node.Value, low + 1, high - 1);
        var left = AssertSubtree<TInvariant>(node.Left, low, node.Value);
        var right = AssertSubtree<TInvariant>(node.Right, node.Value, high);
        var size = left.Size + 1 + right.Size;
        Assert.Equal(size, node.Summary);
        TInvariant.Check(node, left.Height, right.Height);
        return (size, 1 + Math.Max(left.Height, right.Height));
    }

    // The unbalanced tree promises nothing about its shape.
    private readonly struct NoInvariant : INodeInvariant
    {
        public static void Check(SearchTreeNode<int, int> node, int leftHeight, int rightHeight)
        {
        }
    }

    // AVL: the stored height is exact and the children's heights differ by at most one.
    private readonly struct HeightInvariant : INodeInvariant
    {
        public static void Check(SearchTreeNode<int, int> node, int leftHeight, int rightHeight)
        {
            Assert.Equal(1 + Math.Max(leftHeight, rightHeight), node.Balance);
            Assert.InRange(leftHeight - rightHeight, -1, 1);
        }
    }

    // The treap: no child has a smaller priority than its parent.
    private readonly struct HeapInvariant : INodeInvariant
    {
        public static void Check(SearchTreeNode<int, int> node, int leftHeight, int rightHeight)
        {
            Assert.True(node.Left is null || node.Left.Balance >= node.Balance);
            Assert.True(node.Right is null || node.Right.Balance >= node.Balance);
        }
    }
}
