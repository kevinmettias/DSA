using DSAExperimentation.DataStructures.Capabilities.Partitions;

namespace DSAExperimentation.Tests.DataStructures.Capabilities.Partitions;

// The keyed disjoint-sets laws (IKeyedDisjointSets; program S), held by every implementation - the indexed
// partition under several maps and disjoint sets, the hash-map composition, the forest in dictionaries and the
// member lists - over seeded union scripts on word keys checked against a label model after every union: two keys
// are connected exactly when the model connects them, a representative belongs to its key's set, a singleton is
// its own representative, a union of connected keys changes no representative, a key given twice is one key, and
// a key outside the universe is answered with false and changes nothing.
public abstract class KeyedDisjointSetsContractTests<TSets>
    where TSets : IKeyedDisjointSets<string>
{
    private const int Seed = 737;
    private const int Scripts = 40;
    private const int LargestUniverse = 20;
    private const string Unknown = "unknown";

    [Fact]
    public void TryUnion_AfterEveryUnionOfAScript_AgreesWithTheModel()
    {
        foreach (var (count, unions) in RandomScripts())
        {
            var sets = Create(Words(count));
            var model = Enumerable.Range(0, count).ToArray();

            foreach (var (first, second) in unions)
            {
                Assert.True(sets.TryUnion(Word(first), Word(second)));
                Merge(model, first, second);
                AssertPartitionIs(model, sets);
            }
        }
    }

    [Fact]
    public void TryFind_BeforeAnyUnion_IsTheKeyItself()
    {
        var sets = Create(Words(LargestUniverse));

        Assert.All(Words(LargestUniverse), word => Assert.Equal(word, RepresentativeOf(sets, word)));
    }

    [Fact]
    public void TryUnion_OfConnectedKeys_ChangesNoRepresentative()
    {
        foreach (var (count, unions) in RandomScripts())
        {
            var sets = Create(Words(count));
            ApplyAll(sets, unions);
            var before = Words(count).Select(word => RepresentativeOf(sets, word)).ToList();

            ApplyAll(sets, unions);

            Assert.Equal(before, Words(count).Select(word => RepresentativeOf(sets, word)));
        }
    }

    [Fact]
    public void Count_AKeyGivenTwice_CountsOnce() => Assert.Equal(LargestUniverse, Create([.. Words(LargestUniverse), .. Words(LargestUniverse)]).Count);

    [Fact]
    public void HasKey_IsWhetherTheKeyIsInTheUniverse()
    {
        var sets = Create(Words(LargestUniverse));

        Assert.Equal((true, false), (sets.HasKey(Word(0)), sets.HasKey(Unknown)));
    }

    [Fact]
    public void TryFind_AKeyOutsideTheUniverse_IsFalse() => Assert.False(Create(Words(LargestUniverse)).TryFind(Unknown, out _));

    [Fact]
    public void TryUnion_AKeyOutsideTheUniverse_IsFalseAndChangesNothing()
    {
        var sets = Create(Words(LargestUniverse));

        Assert.False(sets.TryUnion(Word(0), Unknown));
        Assert.Equal(Word(0), RepresentativeOf(sets, Word(0)));
    }

    [Fact]
    public void IsConnected_AKeyOutsideTheUniverse_IsFalse() => Assert.False(Create(Words(LargestUniverse)).IsConnected(Word(0), Unknown));

    // The implementation under test, every key in a set of its own.
    protected abstract TSets Create(IEnumerable<string> keys);

    private static string Word(int index) => $"word{index}";

    private static List<string> Words(int count) => [.. Enumerable.Range(0, count).Select(Word)];

    private static string RepresentativeOf(TSets sets, string word)
    {
        Assert.True(sets.TryFind(word, out var representative));

        return representative;
    }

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
            sets.TryUnion(Word(first), Word(second));
        }
    }

    // Relabels every key of the second's set with the first's label.
    private static void Merge(int[] model, int first, int second)
    {
        var (kept, replaced) = (model[first], model[second]);

        for (var index = 0; index < model.Length; index++)
        {
            if (model[index] == replaced)
            {
                model[index] = kept;
            }
        }
    }

    // Every pair is connected exactly when the model connects it, and each representative belongs to its key's set.
    private static void AssertPartitionIs(int[] model, TSets sets)
    {
        for (var x = 0; x < model.Length; x++)
        {
            var representative = RepresentativeOf(sets, Word(x));
            Assert.Equal(model[x], model[int.Parse(representative.AsSpan(4))]);

            for (var y = x + 1; y < model.Length; y++)
            {
                Assert.Equal(model[x] == model[y], sets.IsConnected(Word(x), Word(y)));
            }
        }
    }
}
