using DSAExperimentation.Benchmarks.StrategySwaps;
using DSAExperimentation.Learning.Model;
using DSAExperimentation.Products.Sequences.Text;
using DSAExperimentation.Relations.Graphs.Acyclic.Forests.Trees.Tries;
using DSAExperimentation.Relations.Graphs.Automata;

namespace DSAExperimentation.Learning.Concepts;

// The prefix-and-suffix-indexing family's general concept (ARCHITECTURE 21.4, the review's prefix
// and suffix indexing): a key is a sequence of letters read as a path from a root, one edge per
// letter, with a node for every prefix; a lookup walks the key and a prefix query enumerates the
// subtree under the prefix's node. The library states one trie over three injected choices - the key
// and its letter order, the store each node keeps its children in, and the node's payload - with
// TrieWalk as the one walk.
internal sealed record PrefixKeyIndex : Concept
{
    public override string Title => "Prefix key index";

    public override IReadOnlyList<ConceptFamily> Families => [ConceptFamily.PrefixAndSuffixIndexing];

    // The fixed-text refinement (ARCHITECTURE 21.4): the keys are one text's suffixes, fixed when the
    // index is built, so every substring is a prefix of some key and a pattern is answered in time
    // proportional to its own length. Trie and EdgeMapTrie are the general prefix indexes;
    // SuffixArrayIndex, SuffixTree and SuffixAutomaton are the refined representations, exercised by
    // SubstringIndexBenchmarks. SuffixTrie is the general one given those keys: a Trie of the suffixes,
    // quadratic in the text, which the other three make smaller.
    public static SpecializationRecord ToSuffixTextIndex { get; } = new(
        RelationshipEnd.Concept(typeof(PrefixKeyIndex)),
        RelationshipEnd.Concept(typeof(SuffixTextIndex)),
        new SpecializationImplementations(
            [
                RelationshipEnd.LibraryType(typeof(Trie<,>)),
                RelationshipEnd.LibraryType(typeof(EdgeMapTrie<>)),
            ],
            [
                RelationshipEnd.LibraryType(typeof(SuffixArrayIndex)),
                RelationshipEnd.LibraryType(typeof(SuffixTree)),
                RelationshipEnd.LibraryType(typeof(SuffixAutomaton)),
                RelationshipEnd.LibraryType(typeof(SuffixTrie<>)),
            ]),
        typeof(SubstringIndexBenchmarks),
        SpecializationKind.Refinement);

    // A slot per letter of a small alphabet: the children are an array indexed by the letter itself,
    // so a step is an indexed access and the children are in letter order.
    public static Variation DenseSlots { get; } = new()
    {
        Concept = typeof(PrefixKeyIndex),
        Title = "Dense slots",
        Change = "each node keeps a slot per letter of a small alphabet, so a step is an array index and the children are ordered",
    };

    // The same small alphabet with its slots packed in letter order, for nodes that are mostly
    // empty: a step searches the packed letters, and the order the tree's walks need stays.
    public static Variation PackedSlots { get; } = new()
    {
        Concept = typeof(PrefixKeyIndex),
        Title = "Packed slots",
        Change = "each node packs its alphabet's slots in letter order, so a sparse node stores only its present children",
    };

    // Any character at all, in a hash map: no alphabet bound, no child order, and therefore no
    // tree-topology witness to read the keys' order from.
    public static Variation HashedChildren { get; } = new()
    {
        Concept = typeof(PrefixKeyIndex),
        Title = "Hashed children",
        Change = "each node keys its children by any character in a hash map, so the alphabet is unbounded and the children have no order",
    };

    // A fixed-depth bit key in a binary trie: every key walks the same 32 bit levels, so a
    // node needs only two child slots and no payload, and the trie answers xor-complement
    // queries by preferring the opposite bit at each level.
    public static Variation FixedDepthBitKey { get; } = new()
    {
        Concept = typeof(PrefixKeyIndex),
        Title = "Fixed depth bit key",
        Change = "each node indexes two bit children over a fixed 32-bit key with no payload, so every lookup walks a constant-depth binary path",
    };

    // Keys are sorted lexicographically once, so every prefix query becomes a contiguous range
    // boundary checked by adjacent comparisons rather than a trie descent.
    public static Variation SortedPathKeys { get; } = new()
    {
        Concept = typeof(PrefixKeyIndex),
        Title = "Sorted path keys",
        Change = "keys are sorted lexicographically once, so every prefix query is a contiguous range boundary check instead of a trie descent",
    };
}
