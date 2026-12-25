using DSAExperimentation.Relations.Graphs.Acyclic.Forests.Trees.Binary.Search.Balanced;

namespace DSAExperimentation.Tests.Relations.Graphs.Acyclic.Forests.Trees.Binary.Search.Balanced;

// The AVL tree's operation counts on its injected comparer (the review's complexity contracts): an
// insertion into an empty tree compares nothing, a search compares once per level it descends, and
// reading an extreme compares nothing. A mutant that rescans a node's children or compares while
// reading an extreme fails these counts while the tree's answers stay right.
public sealed partial class AvlTreeTests
{
    [Fact]
    public void Insert_EmptyTree_MakesNoComparison()
    {
        var tree = new AvlTree<int, CountingOrder>(default);
        CountingOrder.Reset();

        tree.Insert(4);

        Assert.Equal(0, CountingOrder.Comparisons);
    }

    [Fact]
    public void Insert_AscendingValues_ComparesOncePerLevelDescended()
    {
        var tree = new AvlTree<int, CountingOrder>(default);
        CountingOrder.Reset();

        tree.Insert(1);
        tree.Insert(2);
        tree.Insert(3);

        Assert.Equal(3, CountingOrder.Comparisons);
    }

    [Fact]
    public void Has_ComparesOncePerLevel()
    {
        var tree = Balanced();
        CountingOrder.Reset();

        Assert.True(tree.Has(1));
        Assert.Equal(3, CountingOrder.Comparisons);
    }

    [Fact]
    public void Has_MissingValue_ComparesOncePerLevel()
    {
        var tree = Balanced();
        CountingOrder.Reset();

        Assert.False(tree.Has(8));
        Assert.Equal(3, CountingOrder.Comparisons);
    }

    [Fact]
    public void TryGetMinimum_MakesNoComparison()
    {
        var tree = Balanced();
        CountingOrder.Reset();

        Assert.True(tree.TryGetMinimum(out var minimum));

        Assert.Equal(1, minimum);
        Assert.Equal(0, CountingOrder.Comparisons);
    }

    private static AvlTree<int, CountingOrder> Balanced()
    {
        var tree = new AvlTree<int, CountingOrder>(default);

        foreach (var value in new[] { 4, 2, 6, 1, 3, 5, 7 })
        {
            tree.Insert(value);
        }

        return tree;
    }

    private struct CountingOrder : IComparer<int>
    {
        public static int Comparisons { get; private set; }

        public static void Reset() => Comparisons = 0;

        public int Compare(int left, int right)
        {
            Comparisons++;
            return left.CompareTo(right);
        }
    }
}
