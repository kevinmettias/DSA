using DSAExperimentation.Relations.Graphs.Acyclic.Forests.Trees.Binary.Search;
using DSAExperimentation.Relations.Graphs.Acyclic.Forests.Trees.Binary.Search.Augmented;
using DSAExperimentation.Relations.Graphs.Acyclic.Forests.Trees.Binary.Search.Balanced;
using DSAExperimentation.Relations.Orders.OrderedSets;

namespace DSAExperimentation.Tests.Relations.Graphs.Acyclic.Forests.Trees.Binary.Search;

// The composed search tree's shape against the dedicated trees it configures (program S, R6): under AVL's balance it
// takes AvlTree's height after every step of one script, and stays within the bound AvlTree's tests use on sorted
// input; under the treap's it draws one priority per value it adds, as Treap does; a default treap policy, with no
// stream, refuses before linking anything. The plain readings are named once here as well.
public sealed partial class ComposedSearchTreeTests
{
    private const int SortedCount = 4_096;

    [Fact]
    public void Height_UnderHeightBalance_MatchesAvlTreeAfterEveryStep()
    {
        var composed = new ComposedSearchTree<int, NaturalOrderComparer<int>, HeightBalance, NoAugmentation<int>, EmptySummary>(default, default);
        var dedicated = new AvlTree<int>();
        var random = new Random(Seed + 1);

        for (var operation = 0; operation < Operations; operation++)
        {
            var value = random.Next(Values);

            if (random.Next(Kinds) == 0)
            {
                Assert.Equal(dedicated.TryDelete(value), composed.TryDelete(value));
            }
            else
            {
                dedicated.Insert(value);
                composed.Insert(value);
            }

            Assert.Equal(dedicated.Height, composed.Height);
        }
    }

    [Fact]
    public void Height_AfterSortedInsertion_StaysLogarithmicUnderHeightBalance()
    {
        var tree = new ComposedSearchTree<int, NaturalOrderComparer<int>, HeightBalance, NoAugmentation<int>, EmptySummary>(default, default);

        for (var value = 0; value < SortedCount; value++)
        {
            tree.Insert(value);
        }

        var bound = 2 * (int)Math.Ceiling(Math.Log2(SortedCount + 1));
        Assert.True(tree.Height <= bound, $"height {tree.Height} exceeded {bound}");
    }

    [Fact]
    public void Insert_UnderPriorityBalance_DrawsOnePriorityPerValueAdded()
    {
        var stream = new CountingRandom(Seed);
        var tree = new ComposedSearchTree<int, NaturalOrderComparer<int>, PriorityBalance, NoAugmentation<int>, EmptySummary>(
            default, new PriorityBalance(stream));

        Assert.Equal(AddedOverAScript(tree), stream.Draws);
    }

    [Fact]
    public void Insert_WithADefaultPriorityBalance_RefusesAndLeavesTheTreeEmpty()
    {
        var tree = new ComposedSearchTree<int, NaturalOrderComparer<int>, PriorityBalance, NoAugmentation<int>, EmptySummary>(default, default);

        Assert.Throws<InvalidOperationException>(() => tree.Insert(1));
        Assert.Equal(0, tree.Count);
        Assert.False(tree.Has(1));
    }

    [Fact]
    public void Count_Has_TryGetMinimum_TryGetMaximum_ReadTheMembers()
    {
        var tree = new ComposedSearchTree<int, NaturalOrderComparer<int>, HeightBalance, NoAugmentation<int>, EmptySummary>(default, default);
        Assert.False(tree.TryGetMinimum(out _) || tree.TryGetMaximum(out _));

        foreach (var value in new[] { 5, 3, 9, 3 })
        {
            tree.Insert(value);
        }

        Assert.True(tree.TryGetMinimum(out var least));
        Assert.True(tree.TryGetMaximum(out var greatest));
        Assert.Equal((3, 3, 9), (tree.Count, least, greatest));
        Assert.True(tree.Has(9) && !tree.Has(4));
    }

    // Runs the shared script of inserts and deletes, two in three inserting, and counts the values actually added.
    private static int AddedOverAScript(IRemovableOrderedSet<int> tree)
    {
        var random = new Random(Seed + 2);
        var added = 0;

        for (var operation = 0; operation < Operations; operation++)
        {
            var value = random.Next(Values);

            if (random.Next(Kinds) == 0)
            {
                tree.TryDelete(value);
                continue;
            }

            var before = tree.Count;
            tree.Insert(value);
            added += tree.Count - before;
        }

        return added;
    }

    // A stream that counts its draws, so a test can see how many priorities the treap's policy took.
    private sealed class CountingRandom(int seed) : Random(seed)
    {
        public int Draws { get; private set; }

        public override int Next()
        {
            Draws++;
            return base.Next();
        }
    }
}
