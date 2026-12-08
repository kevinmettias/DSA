using DSAExperimentation.DataStructures.Graphs.Dags.Trees.Binary.Search;

namespace DSAExperimentation.Tests.DataStructures.Graphs.Dags.Trees.Binary.Search;

// The ordered sets' shared law, held across all five without a contract (program B, B6): no consumer is
// written against what they share, so the law is stated here instead of as an interface (the owner's
// caution against speculative universal contracts). Under the same random inserts, lookups and deletions
// each answers as a sorted set does - the left-leaning red-black tree, which has no deletion, under
// inserts and lookups - and the order-statistic treap's Select and RankOf agree with the model's order.
public sealed class OrderedSetLawTests
{
    private const int Seed = 2026;
    private const int Operations = 3000;
    private const int Values = 200;

    public static TheoryData<string> DeletableSets => ["BinarySearchTree", "AvlTree", "Treap", "OrderStatisticTreap"];

    [Theory]
    [MemberData(nameof(DeletableSets))]
    public void EveryDeletableOrderedSet_AnswersAsASortedSet(string name)
    {
        var set = Deletable(name);
        var model = new SortedSet<int>();
        var random = new Random(Seed);

        for (var operation = 0; operation < Operations; operation++)
        {
            var value = random.Next(Values);

            switch (random.Next(3))
            {
                case 0:
                    set.Insert(value);
                    model.Add(value);
                    break;
                case 1:
                    Assert.Equal(model.Remove(value), set.TryDelete(value));
                    break;
                default:
                    Assert.Equal(model.Contains(value), set.Has(value));
                    break;
            }
        }

        Assert.All(Enumerable.Range(0, Values), value => Assert.Equal(model.Contains(value), set.Has(value)));
    }

    [Fact]
    public void TheLeftLeaningRedBlackTree_AnswersAsASortedSetUnderInsertsAndLookups()
    {
        var tree = new LeftLeaningRedBlackTree<int>();
        var model = new SortedSet<int>();
        var random = new Random(Seed);

        for (var operation = 0; operation < Operations; operation++)
        {
            var value = random.Next(Values);

            if (random.Next(2) == 0)
            {
                tree.Insert(value);
                model.Add(value);
            }
            else
            {
                Assert.Equal(model.Contains(value), tree.Has(value));
            }
        }
    }

    [Fact]
    public void TheOrderStatisticTreap_SelectsAndRanksInTheModelsOrder()
    {
        var treap = new OrderStatisticTreap<int>(new Random(Seed));
        var model = new SortedSet<int>();
        var random = new Random(Seed + 1);

        for (var operation = 0; operation < Operations; operation++)
        {
            var value = random.Next(Values);

            if (random.Next(3) == 0)
            {
                Assert.Equal(model.Remove(value), treap.TryDelete(value));
            }
            else
            {
                treap.Insert(value);
                model.Add(value);
            }
        }

        var ordered = model.ToArray();
        Assert.Equal(ordered.Length, treap.Count);
        Assert.Equal(ordered, Enumerable.Range(0, treap.Count).Select(treap.Select));
        Assert.All(Enumerable.Range(0, Values), value => Assert.Equal(ordered.Count(held => held < value), treap.RankOf(value)));
    }

    // The members the deletable sets share, bound to one of them.
    private static (Action<int> Insert, Func<int, bool> Has, Func<int, bool> TryDelete) Deletable(string name)
    {
        switch (name)
        {
            case "BinarySearchTree":
                var bst = new BinarySearchTree<int>();
                return (bst.Insert, bst.Has, bst.TryDelete);
            case "AvlTree":
                var avl = new AvlTree<int>();
                return (avl.Insert, avl.Has, avl.TryDelete);
            case "Treap":
                var treap = new Treap<int>(new Random(Seed));
                return (treap.Insert, treap.Has, treap.TryDelete);
            default:
                var statistics = new OrderStatisticTreap<int>(new Random(Seed));
                return (statistics.Insert, statistics.Has, statistics.TryDelete);
        }
    }
}
