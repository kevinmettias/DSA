using DSAExperimentation.Learning.Model;

namespace DSAExperimentation.Learning.Concepts;

// The prefix-and-suffix-indexing family's specialization (ARCHITECTURE 21.4): every suffix of one
// fixed text indexed at once, so any pattern is answered by the time it takes to read the pattern -
// presence, occurrence count, locating, or the longest repeat. It refines PrefixKeyIndex: a suffix
// index is the trie of the text's suffixes, with the keys fixed by the text, and the library states
// it three ways - the sorted suffixes with their common prefixes, the compressed trie built from
// them, and the minimal automaton recognizing the text's substrings.
internal sealed record SuffixTextIndex : Concept
{
    public override string Title => "Suffix text index";

    public override IReadOnlyList<ConceptFamily> Families => [ConceptFamily.PrefixAndSuffixIndexing];

    // The suffixes in lexicographic order, each tagged with the longest prefix it shares with its
    // neighbour: a pattern is found by bisecting the order, and the run of matches is its count.
    public static Variation SortedSuffixes { get; } = new()
    {
        Concept = typeof(SuffixTextIndex),
        Title = "Sorted suffixes",
        Change = "the text's suffixes are stored in lexicographic order with their adjacent common prefixes, and a pattern is found by search",
    };

    // The sorted suffixes' compressed trie: each edge is labelled by a range of the text, so a
    // pattern walks by matching edge labels, and the longest repeat is the deepest branching node.
    public static Variation CompressedSuffixTrie { get; } = new()
    {
        Concept = typeof(SuffixTextIndex),
        Title = "Compressed suffix trie",
        Change = "the suffixes form a compressed trie whose edges are text ranges, so a pattern walks by matching labels rather than reading suffixes",
    };

    // The minimal automaton recognizing the text's substrings: its states are the sets of positions
    // ending the same way, and a pattern is followed transition by transition.
    public static Variation MinimalAutomaton { get; } = new()
    {
        Concept = typeof(SuffixTextIndex),
        Title = "Minimal automaton",
        Change = "a minimal automaton recognizes exactly the text's substrings, so a pattern is followed transition by transition",
    };

    // The strings are stored reversed in a character trie, so a suffix query walks its own
    // reversed text downward and reads the best word stored at the deepest matching node.
    public static Variation ReversedWordTrie { get; } = new()
    {
        Concept = typeof(SuffixTextIndex),
        Title = "Reversed word trie",
        Change = "strings are stored reversed in a trie, so a suffix query walks its reversed text and reads the deepest matching node",
    };
}
