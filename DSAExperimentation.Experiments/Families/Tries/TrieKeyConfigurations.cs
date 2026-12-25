using DSAExperimentation.DataStructures.Associative.Alphabets;
using DSAExperimentation.DataStructures.Associative.Prefixes;
using DSAExperimentation.Domain.Language.English;
using DSAExperimentation.Domain.Mathematics.Algebra.Notation;
using DSAExperimentation.Experiments.Declarations;
using DSAExperimentation.Relations.Graphs.Acyclic.Forests.Trees.Tries;

namespace DSAExperimentation.Experiments.Families.Tries;

// The trie-key family (program S; phase 5): the one trie's contract as a set of keys, written once over every kind of
// key and every payload - words over the slot store under both layouts and the hashed store, binary text over binary
// digits, and an int's bits over the inline binary store beside TwoFieldBitTrie, the hand-specialized set for that
// layer. Each configuration names its trie type and the hooks that draw keys and ask the trie; the suite
// (TrieContractTests) runs the same facts for every one. The library tries expose no single common interface, so the
// family's contract is object and the hook interface is the suite's contract.
/// <summary>The trie-key family's configurations and their key hooks.</summary>
[Family(typeof(object), LawSuite = "TrieContractTests")]
public static class TrieKeyConfigurations
{
    /// <summary>The hooks a trie-key configuration gives the contract suite.</summary>
    /// <typeparam name="TTrie">The trie type under test.</typeparam>
    /// <typeparam name="TKey">The key type read by the trie.</typeparam>
    /// <typeparam name="TLetter">One letter of a key.</typeparam>
    public interface ITrieKeyHooks<TTrie, TKey, TLetter>
        where TKey : struct, ITrieKey<TLetter>
    {
        /// <summary>Draws a random key and its textual spelling.</summary>
        /// <param name="random">The random source.</param>
        /// <returns>The key and the spelling of the same key.</returns>
        static abstract (TKey Key, string Spelling) RandomKey(Random random);

        /// <summary>Adds a key to the trie.</summary>
        /// <param name="trie">The trie.</param>
        /// <param name="key">The key to add.</param>
        static abstract void Add(TTrie trie, TKey key);

        /// <summary>Whether the trie holds a key.</summary>
        /// <param name="trie">The trie.</param>
        /// <param name="key">The key to look up.</param>
        /// <returns>true when the key is held; false otherwise.</returns>
        static abstract bool HasKey(TTrie trie, TKey key);

        /// <summary>Whether some key held by the trie starts with the key's first letters.</summary>
        /// <param name="trie">The trie.</param>
        /// <param name="key">The key whose prefix is probed.</param>
        /// <param name="length">How many leading letters to probe.</param>
        /// <returns>true when a held key has that prefix; false otherwise.</returns>
        static abstract bool HasPrefix(TTrie trie, TKey key, int length);

        /// <summary>How many distinct keys the trie holds.</summary>
        /// <param name="trie">The trie.</param>
        /// <returns>The number of distinct keys.</returns>
        static abstract int CountOf(TTrie trie);
    }

    /// <summary>The word trie over dense slots.</summary>
    /// <returns>An empty trie.</returns>
    [Configuration(
        "OverDenseSlots",
        Rung.Closed,
        ConfigurationRole.General,
        ConfigurationStatus.Verified,
        LawSuiteArguments = new[] { typeof(TextKey), typeof(char), typeof(WordTrieHooks<AlphabetSlots<EnglishLowercase, DenseTrieLayout, int>>) })]
    public static Trie<AlphabetSlots<EnglishLowercase, DenseTrieLayout, int>, int> OverDenseSlots() => new();

    /// <summary>The word trie over packed slots.</summary>
    /// <returns>An empty trie.</returns>
    [Configuration(
        "OverPackedSlots",
        Rung.Closed,
        ConfigurationRole.General,
        ConfigurationStatus.Verified,
        LawSuiteArguments = new[] { typeof(TextKey), typeof(char), typeof(WordTrieHooks<AlphabetSlots<EnglishLowercase, PackedTrieLayout, int>>) })]
    public static Trie<AlphabetSlots<EnglishLowercase, PackedTrieLayout, int>, int> OverPackedSlots() => new();

    /// <summary>The word trie over hashed children.</summary>
    /// <returns>An empty trie.</returns>
    [Configuration(
        "OverHashedChildren",
        Rung.Closed,
        ConfigurationRole.General,
        ConfigurationStatus.Verified,
        LawSuiteArguments = new[] { typeof(TextKey), typeof(char), typeof(WordTrieHooks<HashedChildren<int>>) })]
    public static Trie<HashedChildren<int>, int> OverHashedChildren() => new();

    /// <summary>The word trie over binary text.</summary>
    /// <returns>An empty trie.</returns>
    [Configuration(
        "OverBinaryText",
        Rung.Closed,
        ConfigurationRole.General,
        ConfigurationStatus.Verified,
        LawSuiteArguments = new[] { typeof(TextKey), typeof(char), typeof(BinaryTextTrieHooks<AlphabetSlots<BinaryDigits, DenseTrieLayout, int>>) })]
    public static Trie<AlphabetSlots<BinaryDigits, DenseTrieLayout, int>, int> OverBinaryText() => new();

    /// <summary>An int's bits over the inline binary store, with no payload.</summary>
    /// <returns>An empty trie.</returns>
    [Configuration(
        "OverInt32Bits",
        Rung.FullySpecialized,
        ConfigurationRole.Dedicated,
        ConfigurationStatus.Verified,
        LawSuiteArguments = new[] { typeof(Int32BitsKey), typeof(int), typeof(BitTrieKeyHooks) })]
    public static BitTrie OverInt32Bits() => new();

    /// <summary>An int's bits in TwoFieldBitTrie.</summary>
    /// <returns>An empty trie.</returns>
    [Configuration(
        "OverTwoFieldBits",
        Rung.FullySpecialized,
        ConfigurationRole.Dedicated,
        ConfigurationStatus.Verified,
        LawSuiteArguments = new[] { typeof(Int32BitsKey), typeof(int), typeof(TwoFieldBitTrieKeyHooks) })]
    public static TwoFieldBitTrie OverTwoFieldBits() => TwoFieldBitTrie.Empty();

    /// <summary>The hook implementation for word tries over English lowercase keys.</summary>
    /// <typeparam name="TStore">The trie's child store.</typeparam>
    public readonly struct WordTrieHooks<TStore> : ITrieKeyHooks<Trie<TStore, int>, TextKey, char>
        where TStore : struct, ILetteredTrieChildStore<TStore, TrieNode<TStore, int>, char>
    {
        private const int LongestKey = 6;

        /// <inheritdoc/>
        public static (TextKey Key, string Spelling) RandomKey(Random random) =>
            TrieKeyDraws.Word<EnglishLowercase>(random, LongestKey);

        /// <inheritdoc/>
        public static void Add(Trie<TStore, int> trie, TextKey key) => trie.Set(key, 1);

        /// <inheritdoc/>
        public static bool HasKey(Trie<TStore, int> trie, TextKey key) => trie.HasKey(key);

        /// <inheritdoc/>
        public static bool HasPrefix(Trie<TStore, int> trie, TextKey key, int length) => trie.HasPrefix(key, length);

        /// <inheritdoc/>
        public static int CountOf(Trie<TStore, int> trie) => trie.Count;
    }

    /// <summary>The hook implementation for word tries over binary text keys.</summary>
    /// <typeparam name="TStore">The trie's child store.</typeparam>
    public readonly struct BinaryTextTrieHooks<TStore> : ITrieKeyHooks<Trie<TStore, int>, TextKey, char>
        where TStore : struct, ILetteredTrieChildStore<TStore, TrieNode<TStore, int>, char>
    {
        private const int LongestText = 12;

        /// <inheritdoc/>
        public static (TextKey Key, string Spelling) RandomKey(Random random) =>
            TrieKeyDraws.Word<BinaryDigits>(random, LongestText);

        /// <inheritdoc/>
        public static void Add(Trie<TStore, int> trie, TextKey key) => trie.Set(key, 1);

        /// <inheritdoc/>
        public static bool HasKey(Trie<TStore, int> trie, TextKey key) => trie.HasKey(key);

        /// <inheritdoc/>
        public static bool HasPrefix(Trie<TStore, int> trie, TextKey key, int length) => trie.HasPrefix(key, length);

        /// <inheritdoc/>
        public static int CountOf(Trie<TStore, int> trie) => trie.Count;
    }

    /// <summary>The hook implementation for the inline binary trie.</summary>
    public readonly struct BitTrieKeyHooks : ITrieKeyHooks<BitTrie, Int32BitsKey, int>
    {
        /// <inheritdoc/>
        public static (Int32BitsKey Key, string Spelling) RandomKey(Random random) =>
            TrieKeyDraws.Bits(random);

        /// <inheritdoc/>
        public static void Add(BitTrie trie, Int32BitsKey key) => trie.Insert(TrieKeyDraws.ValueOf(key));

        /// <inheritdoc/>
        public static bool HasKey(BitTrie trie, Int32BitsKey key) => trie.HasKey(key);

        /// <inheritdoc/>
        public static bool HasPrefix(BitTrie trie, Int32BitsKey key, int length) => trie.HasPrefix(key, length);

        /// <inheritdoc/>
        public static int CountOf(BitTrie trie) => trie.Count;
    }

    /// <summary>The hook implementation for the hand-specialized two-field bit trie.</summary>
    public readonly struct TwoFieldBitTrieKeyHooks : ITrieKeyHooks<TwoFieldBitTrie, Int32BitsKey, int>
    {
        /// <inheritdoc/>
        public static (Int32BitsKey Key, string Spelling) RandomKey(Random random) =>
            TrieKeyDraws.Bits(random);

        /// <inheritdoc/>
        public static void Add(TwoFieldBitTrie trie, Int32BitsKey key) => trie.Insert(TrieKeyDraws.ValueOf(key));

        /// <inheritdoc/>
        public static bool HasKey(TwoFieldBitTrie trie, Int32BitsKey key) => trie.HasKey(TrieKeyDraws.ValueOf(key));

        /// <inheritdoc/>
        public static bool HasPrefix(TwoFieldBitTrie trie, Int32BitsKey key, int length) =>
            trie.HasPrefix(TrieKeyDraws.ValueOf(key), length);

        /// <inheritdoc/>
        public static int CountOf(TwoFieldBitTrie trie) => trie.Count;
    }

    private static class TrieKeyDraws
    {
        private const int HighBits = 3;
        private const int LowBits = 3;

        public static (TextKey Key, string Spelling) Word<TAlphabet>(Random random, int longest)
            where TAlphabet : IAlphabet
        {
            var text = new string([.. Enumerable.Range(0, random.Next(longest)).Select(_ => TAlphabet.LetterAt(random.Next(TAlphabet.Size)))]);

            return (text, text);
        }

        public static (Int32BitsKey Key, string Spelling) Bits(Random random)
        {
            var value = (random.Next(1 << HighBits) << (Int32BitsKey.Bits - HighBits)) | random.Next(1 << LowBits);

            return (value, Convert.ToString(value, 2).PadLeft(Int32BitsKey.Bits, BinaryDigits.Zero));
        }

        public static int ValueOf(Int32BitsKey key) =>
            Enumerable.Range(0, Int32BitsKey.Bits).Aggregate(0, (value, position) => (value << 1) | key.LetterAt(position));
    }
}
