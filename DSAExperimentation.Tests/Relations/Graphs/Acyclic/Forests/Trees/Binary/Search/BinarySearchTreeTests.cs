using DSAExperimentation.Relations.Graphs.Acyclic.Forests.Trees.Binary;
using DSAExperimentation.Relations.Graphs.Acyclic.Forests.Trees.Binary.Search;
using DSAExperimentation.Tests.Relations.Graphs.Acyclic.Forests.Trees.Binary.Fixtures;

namespace DSAExperimentation.Tests.Relations.Graphs.Acyclic.Forests.Trees.Binary.Search;

public sealed partial class BinarySearchTreeTests
{
    [Fact]
    public void Count_StartsAtZeroOnAnEmptyTree()
        => Assert.Equal(0, new BinarySearchTree<int>().Count);

    [Fact]
    public void Root_EmptyTree_IsNull()
        => Assert.Null(new BinarySearchTree<int>().Root);

    [Fact]
    public void Root_AfterInserts_IsTheFirstInsertedValue()
    {
        var tree = new BinarySearchTree<int>();
        tree.Insert(5);
        tree.Insert(3);

        AssertRootValue(tree, 5);
    }

    [Fact]
    public void Insert_MultipleValues_ProducesSortedInOrderSequence()
    {
        var tree = new BinarySearchTree<int>();

        foreach (var value in new[] { 5, 3, 8, 1, 4, 7, 9 })
        {
            tree.Insert(value);
        }

        Assert.Equal(new[] { 1, 3, 4, 5, 7, 8, 9 }, InOrderValues.Of(tree.Root));
        Assert.Equal(7, tree.Count);
    }

    [Fact]
    public void Insert_DuplicateValue_IsNoOp()
    {
        var tree = new BinarySearchTree<int>();
        tree.Insert(5);

        tree.Insert(5);

        Assert.Equal(1, tree.Count);
    }

    [Fact]
    public void Has_ValuePresent_ReturnsTrue()
    {
        var tree = new BinarySearchTree<int>();
        tree.Insert(5);
        tree.Insert(3);

        Assert.True(tree.Has(3));
    }

    [Fact]
    public void Has_ValueAbsent_ReturnsFalse()
    {
        var tree = new BinarySearchTree<int>();
        tree.Insert(5);

        Assert.False(tree.Has(3));
    }

    [Fact]
    public void Has_EmptyTree_ReturnsFalse()
        => Assert.False(new BinarySearchTree<int>().Has(1));

    [Fact]
    public void TryDelete_LeafNode_RemovesIt()
    {
        var tree = new BinarySearchTree<int>();
        foreach (var value in new[] { 5, 3, 8 })
        {
            tree.Insert(value);
        }

        var removed = tree.TryDelete(3);

        Assert.True(removed);
        Assert.False(tree.Has(3));
        Assert.Equal(2, tree.Count);
    }

    // 5 -> Left=3 -> Right=4 (3 has exactly one child).
    [Fact]
    public void TryDelete_NodeWithOneChild_PromotesTheChild()
    {
        var tree = new BinarySearchTree<int>();
        foreach (var value in new[] { 5, 3, 4 })
        {
            tree.Insert(value);
        }

        tree.TryDelete(3);

        Assert.Equal(new[] { 4, 5 }, InOrderValues.Of(tree.Root));
        Assert.Equal(2, tree.Count);
    }

    // 5 -> Left=3, Right=8 -> Left=7, Right=9 (8's in-order successor is 7).
    [Fact]
    public void TryDelete_NodeWithTwoChildren_PromotesInOrderSuccessor()
    {
        var tree = new BinarySearchTree<int>();
        foreach (var value in new[] { 5, 3, 8, 7, 9 })
        {
            tree.Insert(value);
        }

        tree.TryDelete(5);

        Assert.Equal(new[] { 3, 7, 8, 9 }, InOrderValues.Of(tree.Root));
        Assert.Equal(4, tree.Count);
        Assert.Equal(7, Assert.IsType<BinaryTreeNode<int>>(tree.Root).Value);
    }

    [Fact]
    public void TryDelete_RootWithNoChildren_EmptiesTree()
    {
        var tree = new BinarySearchTree<int>();
        tree.Insert(5);

        tree.TryDelete(5);

        Assert.Null(tree.Root);
        Assert.Equal(0, tree.Count);
    }

    [Fact]
    public void TryDelete_ValueNotPresent_ReturnsFalseAndLeavesTreeUnchanged()
    {
        var tree = new BinarySearchTree<int>();
        tree.Insert(5);

        var removed = tree.TryDelete(99);

        Assert.False(removed);
        Assert.Equal(1, tree.Count);
    }

    [Fact]
    public void TryDelete_EmptyTree_ReturnsFalse()
        => Assert.False(new BinarySearchTree<int>().TryDelete(1));

    // The first value inserted stays the root: a later insert hangs off it rather than
    // replacing it.
    private static void AssertRootValue(BinarySearchTree<int> tree, int expected)
    {
        var root = Assert.IsType<BinaryTreeNode<int>>(tree.Root);

        Assert.Equal(expected, root.Value);
    }

    // Values added in order make every node the right child of the one before. The nodes are linked here by hand, since
    // adding them one by one would walk the whole chain each time.
    [Fact]
    public void TryDelete_FromATreeAsDeepAsItIsLarge_RemovesTheDeepestValues()
    {
        const int Last = 100_000;
        var tree = new BinarySearchTree<int>();
        tree.Insert(0);
        var deepest = Assert.IsType<BinaryTreeNode<int>>(tree.Root);

        for (var value = 1; value <= Last; value++)
        {
            deepest = deepest.Right = new BinaryTreeNode<int>(value);
        }

        Assert.True(tree.TryDelete(Last));
        Assert.True(tree.TryDelete(Last - 2));

        Assert.False(tree.Has(Last));
        Assert.False(tree.Has(Last - 2));
        Assert.True(tree.Has(Last - 1));
    }

    // Against a sorted set, over every shape small trees take.
    [Fact]
    public void TryDelete_InAnyOrder_AgreesWithASortedSet()
    {
        var random = new Random(20261224);

        for (var round = 0; round < 300; round++)
        {
            var (tree, expected) = (new BinarySearchTree<int>(), new SortedSet<int>());

            for (var step = 0; step < 40; step++)
            {
                var value = random.Next(16);

                if (random.Next(2) == 0)
                {
                    tree.Insert(value);
                    expected.Add(value);
                }
                else
                {
                    Assert.Equal(expected.Remove(value), tree.TryDelete(value));
                }

                Assert.Equal(expected.Count, tree.Count);
                Assert.Equal(expected, InOrder(tree.Root));
            }
        }

        static IEnumerable<int> InOrder(BinaryTreeNode<int>? node) =>
            node is null ? [] : [.. InOrder(node.Left), node.Value, .. InOrder(node.Right)];
    }
}
