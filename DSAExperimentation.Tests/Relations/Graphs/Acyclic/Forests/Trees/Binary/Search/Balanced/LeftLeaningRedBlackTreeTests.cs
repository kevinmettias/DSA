using DSAExperimentation.Relations.Graphs.Acyclic.Forests.Trees.Binary.Search.Balanced;

namespace DSAExperimentation.Tests.Relations.Graphs.Acyclic.Forests.Trees.Binary.Search.Balanced;

// The review's search-tree family, the red-black configuration in its insert-only left-leaning form:
// BST membership and the height bound every insertion order must respect.
public sealed partial class LeftLeaningRedBlackTreeTests
{
    [Fact]
    public void SortedInput_KeepsTheHeightLogarithmic()
    {
        var tree = new LeftLeaningRedBlackTree<int>();

        for (var value = 0; value < 1_000; value++)
        {
            tree.Insert(value);
        }

        Assert.Equal(1_000, tree.Count);
        Assert.All(Enumerable.Range(0, 1_000), value => Assert.True(tree.Has(value)));

        var bound = 2 * (int)Math.Ceiling(Math.Log2(1_001));
        Assert.True(tree.Height <= bound, $"height {tree.Height} exceeded {bound}");
    }

    [Fact]
    public void RandomInserts_KeepMembershipExact()
    {
        var random = new Random(20261205);
        var tree = new LeftLeaningRedBlackTree<int>();
        var present = new HashSet<int>();

        for (var step = 0; step < 500; step++)
        {
            var value = random.Next(0, 120);
            tree.Insert(value);
            present.Add(value);
        }

        Assert.Equal(present.Count, tree.Count);
        Assert.All(Enumerable.Range(0, 120), value => Assert.Equal(present.Contains(value), tree.Has(value)));
    }

    [Fact]
    public void DuplicateInsert_IsIgnored()
    {
        var tree = new LeftLeaningRedBlackTree<int>();
        tree.Insert(4);
        tree.Insert(4);

        Assert.Equal(1, tree.Count);
    }

    [Fact]
    public void ReverseSortedInput_KeepsTheHeightBounded()
    {
        var tree = new LeftLeaningRedBlackTree<int>();

        for (var value = 500; value > 0; value--)
        {
            tree.Insert(value);
        }

        var bound = 2 * (int)Math.Ceiling(Math.Log2(501));
        Assert.True(tree.Height <= bound, $"height {tree.Height} exceeded {bound}");
        Assert.True(tree.Has(1));
        Assert.True(tree.Has(500));
    }
}
