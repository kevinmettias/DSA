using DSAExperimentation.DataStructures.Graph.Dags.Trees;

namespace DSAExperimentation.Tests.DataStructures.Graph.Dags.Trees;

// The review's search-tree family, the AVL configuration: deterministic height balance through the
// shared rotations. The map laws and the height bound are what make it AVL rather than a plain BST.
public sealed partial class AvlTreeTests
{
    [Fact]
    public void SortedInput_KeepsTheHeightLogarithmic()
    {
        var tree = new AvlTree<int>();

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
    public void Delete_KeepsMembershipExact()
    {
        var tree = new AvlTree<int>();

        foreach (var value in new[] { 5, 3, 8, 1, 4, 7, 9 })
        {
            tree.Insert(value);
        }

        Assert.True(tree.TryDelete(3));
        Assert.False(tree.Has(3));
        Assert.Equal(6, tree.Count);
        Assert.All(new[] { 1, 4, 5, 7, 8, 9 }, value => Assert.True(tree.Has(value)));
        Assert.False(tree.TryDelete(3));
    }

    [Fact]
    public void RandomOperations_AgreeWithAReferenceSet()
    {
        var random = new Random(20261205);
        var tree = new AvlTree<int>();
        var present = new HashSet<int>();

        for (var step = 0; step < 500; step++)
        {
            var value = random.Next(0, 80);

            if (step % 3 == 0)
            {
                Assert.Equal(present.Remove(value), tree.TryDelete(value));
            }
            else
            {
                tree.Insert(value);
                present.Add(value);
            }

            Assert.Equal(present.Count, tree.Count);
        }

        for (var value = 0; value < 80; value++)
        {
            Assert.Equal(present.Contains(value), tree.Has(value));
        }
    }

    [Fact]
    public void DuplicateInsert_IsIgnored()
    {
        var tree = new AvlTree<int>();
        tree.Insert(4);
        tree.Insert(4);

        Assert.Equal(1, tree.Count);
    }
}
