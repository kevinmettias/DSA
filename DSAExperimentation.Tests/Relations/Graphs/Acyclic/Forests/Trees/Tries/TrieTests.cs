using DSAExperimentation.DataStructures.Associative.Prefixes;
using DSAExperimentation.DataStructures.Capabilities.Prefixes;
using DSAExperimentation.Domain.Language.English;
using DSAExperimentation.Domain.Mathematics.Algebra.Notation;
using DSAExperimentation.Domain.Science.Dna;
using DSAExperimentation.Experiments.Declarations;
using DSAExperimentation.Experiments.Families.Tries;
using DSAExperimentation.Relations.Graphs.Acyclic.Forests.Trees.Tries;
using DSAExperimentation.Tests.DataStructures.Associative.Alphabets.Fixtures;
using DSAExperimentation.Tests.Relations.Graphs.Acyclic.Forests.Trees.Tries.Fixtures;

namespace DSAExperimentation.Tests.Relations.Graphs.Acyclic.Forests.Trees.Tries;

// IPrefixMap's contract, run over every implementation (program S): the word trie under the slot store in both
// layouts and the hashed store, the edge-map trie, the sorted array and the prefix closure. Each fact holds for every configuration, and in each a seeded script of
// sets and lookups must answer as a dictionary of the same keys does, so a store that answers wrongly
// anywhere a map can see shows up here. What only one store promises is checked beside the contract: the characters each takes, and
// the slot store over other alphabets (case folded, a table alphabet with a letter out of code order,
// DNA's bases). The slot store's tree-topology witness is TrieTopologyTests'. The nested classes
// run TrieContractTests, the one trie's contract over any kind of key, for words, binary text and
// an int's bits, and over the int's bits for TwoFieldBitTrie too, the hand-specialized set that
// layer may swap in; those configurations are generated from TrieKeyConfigurations.
[LawConfigurations(typeof(TrieKeyConfigurations))]
public sealed partial class TrieTests
{
    [Fact]
    public void HashedChildren_TakesAnyCharacter()
    {
        var map = new Trie<HashedChildren<int>, int>();
        map.Set("Été 2026!", 1);

        Assert.True(map.HasKey("Été 2026!"));
    }

    [Fact]
    public void AlphabetSlots_LetterOutsideTheAlphabet_IsRefused() =>
        Assert.Throws<ArgumentOutOfRangeException>(() => new Trie<AlphabetSlots<EnglishLowercase, PackedTrieLayout, int>, int>().Set("Tree", 1));

    [Fact]
    public void Root_IsTheSameNodeAcrossCalls()
    {
        var map = new Trie<HashedChildren<int>, int>();

        Assert.Same(map.Root, map.Root);
    }

    // What the documentation of Count and of the root says about an algorithm that writes nodes itself.
    [Fact]
    public void Count_ValueWrittenIntoANode_CountsOnlyWhatSetStored()
    {
        var map = new Trie<HashedChildren<int>, int>();
        var node = map.Root.Children.GetOrAddChildFor('a');
        (node.HasValue, node.Value) = (true, 7);

        Assert.Equal((0, true, false), (map.Count, map.HasKey("a"), map.HasPrefix("")));

        map.Set("b", 1);
        Assert.Equal((1, true), (map.Count, map.HasPrefix("")));
    }

    // "Cat" and "cat" are one key once case is folded, so the second Set overwrites the first, and a
    // lookup in a third spelling finds it.
    [Fact]
    public void Set_CaseFoldedAlphabet_StoresBothCasesUnderOneKey()
    {
        var trie = new Trie<AlphabetSlots<EnglishLetters, PackedTrieLayout, int>, int>();

        trie.Set("Cat", 1);
        trie.Set("cat", 2);
        trie.TryGetValue("cAT", out var value);

        Assert.Equal(2, value);
    }

    // ё is the seventh Russian letter but coded after я, so its slot comes from the alphabet's table:
    // "ёж" and "еж" differ only in it, and are two keys: setting the second leaves the first's value.
    [Fact]
    public void Set_TableAlphabet_KeepsALetterCodedOutOfOrderApart()
    {
        var trie = new Trie<AlphabetSlots<RussianLowercase, DenseTrieLayout, int>, int>();

        trie.Set("ёж", 1);
        trie.Set("еж", 2);
        trie.TryGetValue("ёж", out var value);

        Assert.Equal(1, value);
    }

    [Fact]
    public void Set_DnaAlphabet_RefusesALetterThatIsNoBase()
    {
        var trie = new Trie<AlphabetSlots<DnaBases, PackedTrieLayout, int>, int>();

        trie.Set("ACGT", 1);

        Assert.True(trie.HasPrefix("ACG"));
        Assert.Throws<ArgumentOutOfRangeException>(() => trie.Set("ACGU", 1));
    }

    [Fact]
    public void Constructor_AlphabetOfMoreThan64Letters_ThrowsNotSupportedException() =>
        Assert.Throws<NotSupportedException>(() => new Trie<AlphabetSlots<SixtyFiveLetters, PackedTrieLayout, int>, int>());
}
