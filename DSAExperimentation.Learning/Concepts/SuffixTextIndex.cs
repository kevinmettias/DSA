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

    // A single pattern's border table indexes the longest proper prefix that is also a suffix at
    // every position, so matching a text falls back along borders instead of restating comparisons.
    public static Variation PrefixFunctionBorders { get; } = new()
    {
        Concept = typeof(SuffixTextIndex),
        Title = "Prefix-function borders",
        Change = "a pattern's prefix-function table records the longest border at every position, so search and periodic queries fall back along borders in linear time",
    };

    // Equal-length substrings are compared by their polynomial hash over a sliding window instead
    // of by reading characters, giving constant-time equality checks with negligible collision risk.
    public static Variation RollingHashEquality { get; } = new()
    {
        Concept = typeof(SuffixTextIndex),
        Title = "Rolling-hash equality",
        Change = "equal-length substrings compare by polynomial hash values maintained in O(1) as a window slides",
    };

    // Palindromic spans are stored as radii at every odd and even center, so palindrome extent and
    // longest-palindrome queries read from the radii instead of expanding per center.
    public static Variation PalindromeRadii { get; } = new()
    {
        Concept = typeof(SuffixTextIndex),
        Title = "Palindrome radii",
        Change = "radius arrays at every odd and even center record the maximal palindrome around each, answering extent queries directly",
    };

    // The Z-array records at every position the longest prefix of the string matching there, so
    // pattern-prefix occurrences and near-equality checks read matching lengths in O(1).
    public static Variation ZFunctionPrefixMatch { get; } = new()
    {
        Concept = typeof(SuffixTextIndex),
        Title = "Z-function prefix match",
        Change = "the Z-array stores the longest prefix match at every position, so occurrence and almost-equal checks read prefix lengths directly",
    };

    // Every prefix and suffix pair of each word is precomputed into a hash key whose value is the
    // largest index of a word having that prefix and suffix.
    public static Variation PrefixSuffixPairIndex { get; } = new()
    {
        Concept = typeof(SuffixTextIndex),
        Title = "Prefix-suffix pair index",
        Change = "every prefix and suffix combination of each word is precomputed into a hash key mapping to the largest matching word index",
    };

    // Matching allows each pattern position to match a source letter either literally or through
    // a replacement-pair relation, checked by a hash lookup per position.
    public static Variation ReplacementPairMatching { get; } = new()
    {
        Concept = typeof(SuffixTextIndex),
        Title = "Replacement pair matching",
        Change = "each pattern position matches a source character directly or through an allowed replacement pair checked by hash lookup",
    };

    // Any character whose count in a range is insufficient cannot appear in a valid substring, so
    // the range splits around every occurrence of such a character and recurses on both sides.
    public static Variation CharacterSplitDivideConquer { get; } = new()
    {
        Concept = typeof(SuffixTextIndex),
        Title = "Character-split divide and conquer",
        Change = "a character whose count cannot satisfy the property splits the range at its occurrences and both sides recurse",
    };

    // Each candidate word waits in a bucket keyed by the next character it needs while one
    // left-to-right scan of the text advances every word waiting on each character in turn.
    public static Variation SubsequenceWaitingBuckets { get; } = new()
    {
        Concept = typeof(SuffixTextIndex),
        Title = "Subsequence waiting buckets",
        Change = "candidate words wait in buckets keyed by their next needed character, so one scan of the text advances every waiting subsequence in step",
    };

    // The two ends of the string are matched greedily, walking the nearest matching occurrence
    // from the opposite end inward one adjacent swap at a time.
    public static Variation PalindromeGreedySwaps { get; } = new()
    {
        Concept = typeof(SuffixTextIndex),
        Title = "Palindrome greedy swaps",
        Change = "outer characters are matched against the nearest equal occurrence from the opposite end, charging each adjacent swap as it walks inward",
    };

    // Letter counts yield half of each letter in ascending order as the left half, one odd
    // letter as the center, and the reversed left half as the mirrored right half.
    public static Variation PalindromeHalfMirror { get; } = new()
    {
        Concept = typeof(SuffixTextIndex),
        Title = "Palindrome half mirror",
        Change = "halved letter counts build the ascending left half, one odd letter sits at the center, and mirroring the half supplies the right side",
    };

    // Every word collapses to a 26-bit letter-presence mask stored in a hash table with its
    // longest length, so disjoint pairs are found by one bitwise AND over mask keys.
    public static Variation LetterSetMaskIndex { get; } = new()
    {
        Concept = typeof(SuffixTextIndex),
        Title = "Letter-set mask index",
        Change = "words collapse into 26-bit letter-presence masks in a hash table keeping the longest word per mask, and disjoint pairs are tested by bitwise AND",
    };

    // Dictionary words are transformed through a character mapping and tallied in a hash
    // table keyed by the transformed word, so match counts are one lookup per query.
    public static Variation MappedWordFrequencyIndex { get; } = new()
    {
        Concept = typeof(SuffixTextIndex),
        Title = "Mapped word frequency index",
        Change = "dictionary words are transformed through a character mapping and counted in a frequency table keyed by the transformed word",
    };

    // Every eligible subarray is serialized into a signature string and deduplicated in a
    // set, so the answer is the count of distinct subarray signatures.
    public static Variation SubarraySignatureSet { get; } = new()
    {
        Concept = typeof(SuffixTextIndex),
        Title = "Subarray signature set",
        Change = "eligible subarrays are serialized into signature strings and recorded in a set, so distinctness is decided by string membership",
    };

    // Each string is reduced to its character-count signature, so equality or grouping is
    // decided by comparing letter-frequency signatures rather than character order.
    public static Variation CharacterCountSignature { get; } = new()
    {
        Concept = typeof(SuffixTextIndex),
        Title = "Character-count signature",
        Change = "strings are reduced to character-frequency signatures, so equality, grouping, or first unique position is decided by count signatures",
    };

    // Forward and backward character maps enforce that each source letter maps to exactly
    // one target letter and no two source letters collapse onto the same target.
    public static Variation BijectiveCharacterMapping { get; } = new()
    {
        Concept = typeof(SuffixTextIndex),
        Title = "Bijective character mapping",
        Change = "paired forward and backward maps enforce a one-to-one character correspondence at every position",
    };

    // The paragraph is tokenized into lower-case words, banned words are skipped, and
    // surviving words are tallied in a frequency map while tracking the running best.
    public static Variation TokenFrequencyScan { get; } = new()
    {
        Concept = typeof(SuffixTextIndex),
        Title = "Token frequency scan",
        Change = "a paragraph tokenizes into lower-case words, banned tokens are skipped, and counts are tallied while updating a running most-frequent word",
    };

    // Each filled cell contributes composite row, column, and box keys to one set; a
    // duplicate key reveals a constraint violation.
    public static Variation CompositeKeySetValidation { get; } = new()
    {
        Concept = typeof(SuffixTextIndex),
        Title = "Composite key-set validation",
        Change = "each item contributes composite string keys to one set, and a duplicate key reveals a constraint violation",
    };

    // Each word's character frequencies determine its multinomial permutation count
    // n! / product(count!), multiplied across words modulo the modulus.
    public static Variation MultinomialFrequencySignature { get; } = new()
    {
        Concept = typeof(SuffixTextIndex),
        Title = "Multinomial frequency signature",
        Change = "a word's character frequencies determine its distinct-permutation count n! / product(count!), multiplied across words modulo the modulus",
    };

    public static Variation CamelCaseSubsequenceMatch { get; } = new()
    {
        Concept = typeof(SuffixTextIndex),
        Title = "Camel-case subsequence match",
        Change = "a pattern is matched as a subsequence of a query while every uppercase query letter must be consumed by the pattern",
    };

    public static Variation ColumnDigitProduct { get; } = new()
    {
        Concept = typeof(SuffixTextIndex),
        Title = "Column digit product",
        Change = "decimal digits of two number strings are multiplied column by column and the carries are propagated into the result string",
    };

    public static Variation VerticalColumnRead { get; } = new()
    {
        Concept = typeof(SuffixTextIndex),
        Title = "Vertical column read",
        Change = "words are read column by column for each character index, trimming trailing spaces from every column",
    };

    public static Variation LinearExpressionParse { get; } = new()
    {
        Concept = typeof(SuffixTextIndex),
        Title = "Linear expression parse",
        Change = "an equation string is parsed into left and right coefficient and constant totals, solving the one linear equation they form",
    };

    public static Variation BackspaceReplayComparison { get; } = new()
    {
        Concept = typeof(SuffixTextIndex),
        Title = "Backspace replay comparison",
        Change = "each text is replayed through a stack that pops on a backspace character, and the resulting stacks are compared for equality",
    };

    public static Variation ShortScaleWordComposition { get; } = new()
    {
        Concept = typeof(SuffixTextIndex),
        Title = "Short-scale word composition",
        Change = "a number is decomposed into short-scale chunks that are recursively rendered as words and joined with scale names",
    };

    public static Variation ComplexPairProductParse { get; } = new()
    {
        Concept = typeof(SuffixTextIndex),
        Title = "Complex-pair product parse",
        Change = "two complex number strings are parsed into real and imaginary parts before multiplying and formatting the product",
    };

    public static Variation ReversedPrefixReplay { get; } = new()
    {
        Concept = typeof(SuffixTextIndex),
        Title = "Reversed-prefix replay",
        Change = "keystrokes are replayed with each special character reversing the string built so far",
    };

    public static Variation IncrementalTargetPrefixSequence { get; } = new()
    {
        Concept = typeof(SuffixTextIndex),
        Title = "Incremental target-prefix sequence",
        Change = "a target string is built one character at a time, appending 'a' and incrementing the last character while recording every intermediate prefix",
    };
}
