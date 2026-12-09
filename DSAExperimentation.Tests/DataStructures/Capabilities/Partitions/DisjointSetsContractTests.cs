using DSAExperimentation.DataStructures.Capabilities.Partitions;

namespace DSAExperimentation.Tests.DataStructures.Capabilities.Partitions;

// The disjoint-sets laws (IDisjointSets; program S), held by every implementation - the reachability partition,
// the union-find forest under several policies, quick-find and the hard-coded DisjointSet - over seeded random
// union scripts checked against a label model after every union: two elements share a representative exactly
// when the model connects them, a representative belongs to its own set, a singleton is its own representative,
// a union of connected elements changes no representative, a union changes no representative outside the two
// sets it merges, and an element outside the universe is refused.
public abstract class DisjointSetsContractTests<TSets>
    where TSets : IDisjointSets
{
    private const int Seed = 2026;
    private const int Scripts = 60;
    private const int LargestUniverse = 24;

    [Fact]
    public void Find_AfterEveryUnionOfAScript_AgreesWithTheModel()
    {
        foreach (var (count, unions) in RandomScripts())
        {
            var sets = Create(count);
            var model = Enumerable.Range(0, count).ToArray();

            foreach (var (first, second) in unions)
            {
                sets.Union(first, second);
                Merge(model, first, second);
                AssertPartitionIs(model, sets);
            }
        }
    }

    [Fact]
    public void Find_BeforeAnyUnion_IsTheElementItself()
    {
        var sets = Create(LargestUniverse);

        Assert.All(Enumerable.Range(0, LargestUniverse), element => Assert.Equal(element, sets.Find(element)));
    }

    [Fact]
    public void Union_OfConnectedElements_ChangesNoRepresentative()
    {
        foreach (var (count, unions) in RandomScripts())
        {
            var sets = Create(count);
            ApplyAll(sets, unions);
            var before = Representatives(sets);

            foreach (var (first, second) in unions)
            {
                sets.Union(first, second);
            }

            Assert.Equal(before, Representatives(sets));
        }
    }

    [Fact]
    public void Union_ChangesNoRepresentativeOutsideTheTwoSets()
    {
        foreach (var (count, unions) in RandomScripts())
        {
            var sets = Create(count);
            ApplyAll(sets, unions.Take(unions.Count / 2));
            var (first, second) = unions[^1];
            var untouched = Enumerable.Range(0, count).Where(e => !sets.IsConnected(e, first) && !sets.IsConnected(e, second)).ToList();
            var before = untouched.Select(sets.Find).ToList();

            sets.Union(first, second);

            Assert.Equal(before, untouched.Select(sets.Find));
        }
    }

    [Fact]
    public void Count_IsTheUniverseSize() => Assert.Equal(LargestUniverse, Create(LargestUniverse).Count);

    [Fact]
    public void Find_AnElementOutsideTheUniverse_IsRefused()
    {
        var sets = Create(LargestUniverse);

        Assert.Throws<ArgumentOutOfRangeException>(() => sets.Find(LargestUniverse));
        Assert.Throws<ArgumentOutOfRangeException>(() => sets.Find(-1));
    }

    [Fact]
    public void Union_AnElementOutsideTheUniverse_IsRefused() =>
        Assert.Throws<ArgumentOutOfRangeException>(() => Create(LargestUniverse).Union(0, LargestUniverse));

    // The implementation under test, every element in a set of its own.
    protected abstract TSets Create(int count);

    private static IEnumerable<(int Count, List<(int First, int Second)> Unions)> RandomScripts()
    {
        var random = new Random(Seed);

        for (var script = 0; script < Scripts; script++)
        {
            var count = random.Next(2, LargestUniverse + 1);
            var unions = Enumerable.Range(0, count).Select(_ => (random.Next(count), random.Next(count))).ToList();

            yield return (count, unions);
        }
    }

    private static void ApplyAll(TSets sets, IEnumerable<(int First, int Second)> unions)
    {
        foreach (var (first, second) in unions)
        {
            sets.Union(first, second);
        }
    }

    private static List<int> Representatives(TSets sets) => [.. Enumerable.Range(0, sets.Count).Select(sets.Find)];

    // Relabels every element of the second's set with the first's label.
    private static void Merge(int[] model, int first, int second)
    {
        var (kept, replaced) = (model[first], model[second]);

        for (var element = 0; element < model.Length; element++)
        {
            if (model[element] == replaced)
            {
                model[element] = kept;
            }
        }
    }

    // Every pair shares a representative exactly when the model connects it, and each representative belongs to
    // its element's set.
    private static void AssertPartitionIs(int[] model, TSets sets)
    {
        for (var x = 0; x < model.Length; x++)
        {
            Assert.Equal(model[x], model[sets.Find(x)]);

            for (var y = x + 1; y < model.Length; y++)
            {
                Assert.Equal(model[x] == model[y], sets.IsConnected(x, y));
            }
        }
    }
}
