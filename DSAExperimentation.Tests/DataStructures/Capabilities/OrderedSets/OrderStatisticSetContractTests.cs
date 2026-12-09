using DSAExperimentation.DataStructures.Capabilities.OrderedSets;

namespace DSAExperimentation.Tests.DataStructures.Capabilities.OrderedSets;

// The order-statistic laws (IOrderStatisticSet; program S), held by every implementation - the treap, the sorted
// array and the Fenwick counts over a bounded universe - over seeded scripts of inserts and deletes of small
// values, checked against a sorted model after every step: the count, membership, the least and greatest members,
// Select at every rank and RankOf at every value; a rank outside the members is refused.
public abstract class OrderStatisticSetContractTests<TSet>
    where TSet : IOrderStatisticSet<int>
{
    protected const int Universe = 48;

    private const int Seed = 2026;
    private const int Scripts = 30;
    private const int LongestScript = 120;

    [Fact]
    public void Script_OfInsertsAndDeletes_AgreesWithASortedModel()
    {
        var random = new Random(Seed);

        for (var script = 0; script < Scripts; script++)
        {
            var set = Create();
            var model = new SortedSet<int>();

            for (var step = 0; step < random.Next(1, LongestScript); step++)
            {
                Apply(random, set, model);
                AssertAgrees(set, model);
            }
        }
    }

    [Fact]
    public void Select_ARankOutsideTheMembers_IsRefused()
    {
        var set = Create();
        set.Insert(1);

        Assert.Throws<ArgumentOutOfRangeException>(() => set.Select(-1));
        Assert.Throws<ArgumentOutOfRangeException>(() => set.Select(1));
    }

    [Fact]
    public void Insert_AMemberAgain_KeepsTheCount()
    {
        var set = Create();
        set.Insert(5);

        set.Insert(5);

        Assert.Equal(1, set.Count);
    }

    // The implementation under test, empty, able to hold every value from 0 to Universe - 1.
    protected abstract TSet Create();

    // An insert three times in five, otherwise a delete, of a value in the universe, applied to both.
    private static void Apply(Random random, TSet set, SortedSet<int> model)
    {
        var value = random.Next(Universe);

        if (random.Next(5) < 3)
        {
            set.Insert(value);
            model.Add(value);
            return;
        }

        Assert.Equal(model.Remove(value), set.TryDelete(value));
    }

    private static void AssertAgrees(TSet set, SortedSet<int> model)
    {
        Assert.Equal(model.Count, set.Count);
        Assert.Equal(model.ToList(), Enumerable.Range(0, set.Count).Select(set.Select));
        Assert.Equal(Enumerable.Range(0, Universe + 1).Select(v => model.Count(member => member < v)), Enumerable.Range(0, Universe + 1).Select(set.RankOf));
        Assert.Equal(Enumerable.Range(0, Universe).Select(model.Contains), Enumerable.Range(0, Universe).Select(set.Has));
        Assert.Equal((model.Count > 0, model.Min), (set.TryGetMinimum(out var least), least));
        Assert.Equal((model.Count > 0, model.Max), (set.TryGetMaximum(out var greatest), greatest));
    }
}
