using DSAExperimentation.DataStructures.Associative.Prefixes;
using DSAExperimentation.Domain.Language.English;
using DSAExperimentation.Domain.Mathematics.Numerals;
using DSAExperimentation.Domain.Science.Dna;
using DSAExperimentation.DataStructures.Graphs.Dags.Trees.Tries;
using DSAExperimentation.Tests.DataStructures.Associative.Alphabets.Fixtures;
using DSAExperimentation.Tests.DataStructures.Graphs.Dags.Trees.Tries.Fixtures;
using DSAExperimentation.DataStructures.Capabilities.Prefixes;

namespace DSAExperimentation.Tests.DataStructures.Graphs.Dags.Trees.Tries;

// IPrefixMap's contract, run over every implementation (program S): the word trie under the slot store in both
// layouts and the hashed store, the edge-map trie, the sorted array and the prefix closure. Each fact holds for every configuration, and in each a seeded script of
// sets and lookups must answer as a dictionary of the same keys does, so a store that answers wrongly
// anywhere a map can see shows up here. What only one store promises is checked beside the contract: the characters each takes, and
// the slot store over other alphabets (case folded, a table alphabet with a letter out of code order,
// DNA's bases). The slot store's tree-topology witness is TrieTopologyTests'. The nested classes
// run TrieContractTests, the one trie's contract over any kind of key, for words, binary text and
// an int's bits, and over the int's bits for TwoFieldBitTrie too, the hand-specialized set that
// layer may swap in.
public sealed partial class TrieTests
{
    private const int LongestScriptKey = 6;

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

    private static string RandomKey(Random random) =>
        new([.. Enumerable.Range(0, random.Next(LongestScriptKey)).Select(_ => EnglishLowercase.LetterAt(random.Next(EnglishLetters.Size)))]);

    private static (TextKey Key, string Spelling) RandomWord(Random random)
    {
        var word = RandomKey(random);

        return (word, word);
    }

    public sealed class OverDenseSlots : WordTrieContract<AlphabetSlots<EnglishLowercase, DenseTrieLayout, int>>;

    public sealed class OverPackedSlots : WordTrieContract<AlphabetSlots<EnglishLowercase, PackedTrieLayout, int>>;

    public sealed class OverHashedChildren : WordTrieContract<HashedChildren<int>>;

    // Binary text, '0' and '1', over the slot store: the same digits a bit trie reads, as
    // characters.
    public sealed class OverBinaryText : WordTrieContract<AlphabetSlots<BinaryDigits, DenseTrieLayout, int>>
    {
        private const int LongestText = 12;

        protected override (TextKey Key, string Spelling) RandomKey(Random random)
        {
            var text = new string([.. Enumerable.Range(0, random.Next(LongestText)).Select(_ => BinaryDigits.LetterAt(random.Next(BinaryDigits.Size)))]);

            return (text, text);
        }
    }

    // An int's bits over the inline binary store, with no payload: BitTrie itself.
    public sealed class OverInt32Bits : Int32BitsContract<BitTrie>
    {
        protected override BitTrie CreateTrie() => new();

        protected override void Add(BitTrie trie, Int32BitsKey key) => trie.Insert(ValueOf(key));

        protected override bool HasKey(BitTrie trie, Int32BitsKey key) => trie.HasKey(key);

        protected override bool HasPrefix(BitTrie trie, Int32BitsKey key, int length) => trie.HasPrefix(key, length);

        protected override int CountOf(BitTrie trie) => trie.Count;
    }

    // An int's bits in TwoFieldBitTrie, the hand-specialized set that swaps in for BitTrie, asked
    // by the int each key spells, as LC 2932 asks it.
    public sealed class OverTwoFieldBits : Int32BitsContract<TwoFieldBitTrie>
    {
        protected override TwoFieldBitTrie CreateTrie() => TwoFieldBitTrie.Empty();

        protected override void Add(TwoFieldBitTrie trie, Int32BitsKey key) => trie.Insert(ValueOf(key));

        protected override bool HasKey(TwoFieldBitTrie trie, Int32BitsKey key) => trie.HasKey(ValueOf(key));

        protected override bool HasPrefix(TwoFieldBitTrie trie, Int32BitsKey key, int length) =>
            trie.HasPrefix(ValueOf(key), length);

        protected override int CountOf(TwoFieldBitTrie trie) => trie.Count;
    }

    // An int's bits as keys, for any set of them. Each value is spelled by the framework's own
    // binary formatting, most significant first. The values are drawn so that they repeat and share
    // long runs of high bits, and a set sign bit makes half of them negative.
    public abstract class Int32BitsContract<TTrie> : TrieContractTests<TTrie, Int32BitsKey, int>
    {
        private const int HighBits = 3;
        private const int LowBits = 3;

        protected override (Int32BitsKey Key, string Spelling) RandomKey(Random random)
        {
            var value = (random.Next(1 << HighBits) << (Int32BitsKey.Bits - HighBits)) | random.Next(1 << LowBits);

            return (value, Convert.ToString(value, 2).PadLeft(Int32BitsKey.Bits, BinaryDigits.Zero));
        }

        // The int a key reads, back from its letters, so the set is handed the value the key
        // spells.
        protected static int ValueOf(Int32BitsKey key) =>
            Enumerable.Range(0, Int32BitsKey.Bits).Aggregate(0, (value, position) => (value << 1) | key.LetterAt(position));
    }

    // The word trie with the value payload, a value of 1 under each key added: the configurations
    // above differ only in their store and, for binary text, their keys.
    public abstract class WordTrieContract<TStore> : TrieContractTests<Trie<TStore, int>, TextKey, char>
        where TStore : struct, ILetteredTrieChildStore<TStore, TrieNode<TStore, int>, char>
    {
        protected override Trie<TStore, int> CreateTrie() => new();

        protected override (TextKey Key, string Spelling) RandomKey(Random random) => RandomWord(random);

        protected override void Add(Trie<TStore, int> trie, TextKey key) => trie.Set(key, 1);

        protected override bool HasKey(Trie<TStore, int> trie, TextKey key) => trie.HasKey(key);

        protected override bool HasPrefix(Trie<TStore, int> trie, TextKey key, int length) => trie.HasPrefix(key, length);

        protected override int CountOf(Trie<TStore, int> trie) => trie.Count;
    }
}
