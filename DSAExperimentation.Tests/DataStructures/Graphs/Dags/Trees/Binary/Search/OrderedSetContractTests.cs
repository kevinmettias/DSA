using DSAExperimentation.DataStructures.Capabilities.OrderedSets;
using DSAExperimentation.DataStructures.Graphs.Dags.Trees.Binary.Search;

namespace DSAExperimentation.Tests.DataStructures.Graphs.Dags.Trees.Binary.Search;

// The ordered sets' laws, held through their contracts (program S, S4; B6 bound the members through
// delegates before the contracts existed). Under random inserts and lookups every one of the five search
// trees answers as a sorted set does, extremes included (IOrderedSet); the four with deletion do so under
// deletions too (IRemovableOrderedSet); and the order-statistic treap's Select and RankOf agree with the
// model's order (IOrderStatisticSet). The AVL tree is held twice, under its run-time comparer and under
// a static one (S12).
public abstract class OrderedSetContractTests
{
    protected const int Seed = 2026;
    protected const int Operations = 3000;
    protected const int Values = 200;

    [Fact]
    public void InsertsAndLookups_AnswerAsASortedSet()
    {
        var set = Create();
        var model = new SortedSet<int>();
        var random = new Random(Seed);

        Assert.False(set.TryGetMinimum(out _));
        Assert.False(set.TryGetMaximum(out _));

        for (var operation = 0; operation < Operations; operation++)
        {
            var value = random.Next(Values);

            if (random.Next(2) == 0)
            {
                set.Insert(value);
                model.Add(value);
            }
            else
            {
                Assert.Equal(model.Contains(value), set.Has(value));
            }

            AssertMatches(set, model);
        }
    }

    protected abstract IOrderedSet<int> Create();

    protected static void AssertMatches(IOrderedSet<int> set, SortedSet<int> model)
    {
        Assert.Equal(model.Count, set.Count);
        Assert.Equal(model.Count > 0, set.TryGetMinimum(out var minimum));
        Assert.Equal(model.Count > 0, set.TryGetMaximum(out var maximum));

        if (model.Count > 0)
        {
            Assert.Equal((model.Min, model.Max), (minimum, maximum));
        }
    }
}
