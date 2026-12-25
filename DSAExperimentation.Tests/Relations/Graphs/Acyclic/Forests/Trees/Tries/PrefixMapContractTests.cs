using DSAExperimentation.DataStructures.Capabilities.Prefixes;
using DSAExperimentation.Domain.Language.English;

namespace DSAExperimentation.Tests.Relations.Graphs.Acyclic.Forests.Trees.Tries;

// IPrefixMap's contract, run over every implementation (program S): the word trie under the slot store in both layouts
// and the hashed store, the edge-map trie, the sorted array and the prefix closure. Each fact holds for every
// configuration, and in each a seeded script of sets and lookups must answer as a dictionary of the same keys does, so
// a store that answers wrongly anywhere a map can see shows up here. What only one store promises is checked beside the
// contract in TrieTests, and the one trie's other key contracts are the nested TrieContractTests configurations there.
public abstract class PrefixMapContractTests
{
    private const int ScriptLength = 2_000;
    private const int ScriptSeed = 208;
    private const int LongestScriptKey = 6;

    [Fact]
    public void Set_ThenTryGetValue_ReturnsTheStoredValue()
    {
        var map = Create();
        map.Set("tree", 7);

        Assert.True(map.TryGetValue("tree", out var value));
        Assert.Equal(7, value);
    }

    [Fact]
    public void Set_ExistingKey_ReplacesTheValueAndKeepsTheCount()
    {
        var map = Create();
        map.Set("tree", 1);
        map.Set("tree", 2);

        Assert.True(map.TryGetValue("tree", out var value));
        Assert.Equal((2, 1), (value, map.Count));
    }

    [Fact]
    public void Set_EmptyKey_IsAKeyLikeAnyOther()
    {
        var map = Create();
        map.Set(string.Empty, 3);

        Assert.True(map.HasKey(string.Empty));
        Assert.Equal(1, map.Count);
    }

    [Fact]
    public void HasKey_PrefixOfAStoredKey_IsNoKey()
    {
        var map = Create();
        map.Set("trees", 1);

        Assert.False(map.HasKey("tree"));
    }

    [Fact]
    public void HasKey_KeyThatIsAPrefixOfAnother_IsAKeyOfItsOwn()
    {
        var map = Create();
        map.Set("trees", 1);
        map.Set("tree", 2);

        Assert.True(map.HasKey("tree") && map.HasKey("trees"));
    }

    [Fact]
    public void TryGetValue_UnknownKey_ReturnsFalse() => Assert.False(Create().TryGetValue("tree", out _));

    [Fact]
    public void HasPrefix_PrefixOfAStoredKey_IsTrueAndAnyOtherFalse()
    {
        var map = Create();
        map.Set("tree", 1);

        Assert.Equal((true, false), (map.HasPrefix("tr"), map.HasPrefix("ta")));
    }

    [Fact]
    public void HasPrefix_EmptyPrefix_IsTrueOnlyOnceAKeyIsStored()
    {
        var map = Create();
        var isPrefixOfEmptyMap = map.HasPrefix(string.Empty);
        map.Set("a", 1);

        Assert.Equal((false, true), (isPrefixOfEmptyMap, map.HasPrefix(string.Empty)));
    }

    [Fact]
    public void Count_CountsDistinctKeys()
    {
        var map = Create();

        foreach (var key in new[] { "a", "ab", "a", "b", string.Empty })
        {
            map.Set(key, 1);
        }

        Assert.Equal(4, map.Count);
    }

    // One seeded script of sets over short lowercase keys, each followed by two lookups: a prefix of the
    // key just set, and a key drawn afresh, which is often no prefix of any key. Every answer must be the
    // one a dictionary of the keys set so far gives.
    [Fact]
    public void SeededScript_AnswersAsADictionaryOfTheSameKeysDoes()
    {
        var map = Create();
        var model = new Dictionary<string, int>();
        var random = new Random(ScriptSeed);

        for (var step = 0; step < ScriptLength; step++)
        {
            var key = RandomKey(random);
            var value = random.Next();
            map.Set(key, value);
            model[key] = value;

            foreach (var probe in new[] { key[..random.Next(key.Length + 1)], RandomKey(random) })
            {
                Assert.Equal(ModelAnswers(model, probe), Answers(map, probe));
            }
        }
    }

    // The implementation under test, empty.
    protected abstract IPrefixMap<int> Create();

    private static string RandomKey(Random random) =>
        new([.. Enumerable.Range(0, random.Next(LongestScriptKey)).Select(_ => EnglishLowercase.LetterAt(random.Next(EnglishLetters.Size)))]);

    // A prefix is a prefix of some stored key, so the empty prefix is one only once a key is stored.
    private static (bool HasKey, bool HasPrefix, int Value, int Count) ModelAnswers(Dictionary<string, int> model, string probe)
    {
        model.TryGetValue(probe, out var value);
        return (model.ContainsKey(probe), model.Keys.Any(key => key.StartsWith(probe, StringComparison.Ordinal)), value, model.Count);
    }

    private static (bool HasKey, bool HasPrefix, int Value, int Count) Answers(IPrefixMap<int> map, string probe)
    {
        map.TryGetValue(probe, out var value);
        return (map.HasKey(probe), map.HasPrefix(probe), value, map.Count);
    }
}
