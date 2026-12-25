using DSAExperimentation.Relations.Graphs.Acyclic.Forests.Trees.Binary.Search.Augmented;
using DSAExperimentation.Relations.Graphs.Acyclic.Forests.Trees.Binary.Search.Balanced;
using DSAExperimentation.Relations.Orders.OrderedSets;

namespace DSAExperimentation.Tests.Relations.Graphs.Acyclic.Forests.Trees.Binary.Search.Augmented;

// The composed order-statistic tree (program S, R6) beyond its contract suite: under AVL's balance - the combination no
// dedicated tree has - Select and RankOf follow a sorted model's order after a script of inserts and deletes; a rank
// outside the members is refused; an augmentation whose counts break the counting law is refused rather than read past
// a leaf; and the ordered-set members answer through the engine it holds.
public sealed partial class ComposedOrderStatisticTreeTests
{
    private const int Seed = 2026;
    private const int Operations = 3000;
    private const int Values = 200;
    private const int Kinds = 3;

    [Fact]
    public void Select_RankOf_UnderHeightBalance_FollowTheModelsOrder()
    {
        var tree = new ComposedOrderStatisticTree<int, NaturalOrderComparer<int>, HeightBalance, SubtreeSize<int>, int>(default, default);
        var model = new SortedSet<int>();
        var random = new Random(Seed);

        for (var operation = 0; operation < Operations; operation++)
        {
            var value = random.Next(Values);

            if (random.Next(Kinds) == 0)
            {
                Assert.Equal(model.Remove(value), tree.TryDelete(value));
            }
            else
            {
                tree.Insert(value);
                model.Add(value);
            }
        }

        var ordered = model.ToArray();
        Assert.Equal(ordered, Enumerable.Range(0, tree.Count).Select(tree.Select));
        Assert.All(Enumerable.Range(0, Values), value => Assert.Equal(ordered.Count(held => held < value), tree.RankOf(value)));
    }

    [Fact]
    public void Select_ARankOutsideTheMembers_IsRefused()
    {
        var tree = new ComposedOrderStatisticTree<int, NaturalOrderComparer<int>, HeightBalance, SubtreeSize<int>, int>(default, default);
        tree.Insert(1);

        Assert.Throws<ArgumentOutOfRangeException>(() => tree.Select(-1));
        Assert.Throws<ArgumentOutOfRangeException>(() => tree.Select(1));
    }

    [Fact]
    public void Select_WhenTheCountsDisagreeWithTheShape_IsRefused()
    {
        // Descending values without balance leave a left chain, so a descent that reads every left count as zero turns
        // right at the root and runs off the tree, whatever any balance policy would have done.
        var tree = new ComposedOrderStatisticTree<int, NaturalOrderComparer<int>, NoBalance, ZeroCounts, int>(default, default);

        foreach (var value in new[] { 3, 2, 1 })
        {
            tree.Insert(value);
        }

        Assert.Throws<InvalidOperationException>(() => tree.Select(1));
    }

    [Fact]
    public void Count_Insert_Has_TryDelete_TryGetMinimum_TryGetMaximum_AnswerThroughTheEngine()
    {
        var tree = new ComposedOrderStatisticTree<int, NaturalOrderComparer<int>, PriorityBalance, SubtreeSize<int>, int>(
            default, new PriorityBalance(new Random(Seed)));

        foreach (var value in new[] { 4, 8, 6 })
        {
            tree.Insert(value);
        }

        Assert.True(tree.TryDelete(8) && !tree.TryDelete(8));
        Assert.True(tree.TryGetMinimum(out var least));
        Assert.True(tree.TryGetMaximum(out var greatest));
        Assert.Equal((2, 4, 6), (tree.Count, least, greatest));
        Assert.True(tree.Has(6) && !tree.Has(8));
    }

    // A monoid that counts correctly but reads every count as zero, breaking ICountingAugmentation's one law.
    private readonly struct ZeroCounts : ICountingAugmentation<int, int>
    {
        public static int Identity => 0;

        public static int Combine(int left, int right) => left + right;

        public static int Lift(int value) => 1;

        public static int CountOf(int summary) => 0;
    }
}
