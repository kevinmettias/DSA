using DSAExperimentation.Algorithms.Prefixes;
using DSAExperimentation.DataStructures.Associative.Prefixes;
using DSAExperimentation.DataStructures.Capabilities.Prefixes;
using DSAExperimentation.Relations.Graphs.Acyclic.Forests.Trees.Tries;

namespace DSAExperimentation.Tests.Algorithms.Prefixes;

// The shortest root of a word: the shortest key that begins it, the word itself when none does, the same over
// every implementation of the prefix-set contract.
public sealed partial class PrefixReadingsTests
{
    private static readonly string[] Roots = ["cat", "bat", "rat", "ca"];

    [Fact]
    public void ShortestRootOf_AWordTwoRootsBegin_IsTheShorter() =>
        Assert.Equal("ca", PrefixReadings.ShortestRootOf(Over(new SortedPrefixMap<bool>()), "cattle"));

    [Fact]
    public void ShortestRootOf_AWordNoRootBegins_IsTheWord() =>
        Assert.Equal("dog", PrefixReadings.ShortestRootOf(Over(new EdgeMapTrie<bool>()), "dog"));

    [Fact]
    public void ShortestRootOf_EveryImplementation_AgreesOnASentence() =>
        Assert.All(
            [
                Answers(Over(new SortedPrefixMap<bool>())),
                Answers(Over(new EdgeMapTrie<bool>())),
                Answers(Over(new PrefixClosureMap<bool>())),
                Answers(Over(new Trie<HashedChildren<bool>, bool>())),
            ],
            answers => Assert.Equal(["ca", "bat", "rat", "by"], answers));

    private static PrefixMapAsPrefixSet<TMap> Over<TMap>(TMap map)
        where TMap : class, IPrefixMap<bool>
    {
        var set = new PrefixMapAsPrefixSet<TMap>(map);

        foreach (var root in Roots)
        {
            set.Add(root);
        }

        return set;
    }

    private static string[] Answers<TSet>(TSet roots)
        where TSet : IPrefixSet =>
        [.. new[] { "cattle", "battery", "rattled", "by" }.Select(word => PrefixReadings.ShortestRootOf(roots, word))];

    // The prefix query is what lets the reading stop: once a prefix begins no key, no longer one can be a key,
    // so no key is asked after the first dead prefix. The answer is the same either way; the cost is what this
    // holds.
    [Fact]
    public void ShortestRootOf_AFirstLetterNoRootBegins_AsksNoKey()
    {
        var roots = new CountingPrefixSet(Over(new SortedPrefixMap<bool>()));

        PrefixReadings.ShortestRootOf(roots, "dogma");

        Assert.Equal(0, roots.KeysAsked);
    }

    // A prefix set that counts the key queries it answers.
    private sealed class CountingPrefixSet(IPrefixSet inner) : IPrefixSet
    {
        public int KeysAsked { get; private set; }

        public int Count => inner.Count;

        public void Add(string key) => inner.Add(key);

        public bool HasKey(string key)
        {
            KeysAsked++;

            return inner.HasKey(key);
        }

        public bool HasPrefix(string prefix) => inner.HasPrefix(prefix);
    }
}
