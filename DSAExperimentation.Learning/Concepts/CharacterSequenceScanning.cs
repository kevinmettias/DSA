using DSAExperimentation.Learning.Model;

namespace DSAExperimentation.Learning.Concepts;

// Character-sequence scanning: one of the direct computations recorded beside the core concept families.
internal sealed record CharacterSequenceScanning : Concept
{
    public override string Title => "Character-sequence scanning";

    public override IReadOnlyList<ConceptFamily> Families => [ConceptFamily.SimulationAndText];

    // Two pointers close inward comparing mirrored characters; a mismatch rejects the string
    // or, with one skip allowed, retries after skipping either pointer.
    public static Variation MirrorPointerScan { get; } = new()
    {
        Concept = typeof(CharacterSequenceScanning),
        Title = "Mirror-pointer scan",
        Change = "two pointers close inward comparing mirrored characters, optionally retrying after skipping one side at the first mismatch",
    };

    public static Variation ParenthesisInsertionEnumeration { get; } = new()
    {
        Concept = typeof(CharacterSequenceScanning),
        Title = "Parenthesis-insertion enumeration",
        Change = "every split position and parenthesis placement is generated between two coordinate numbers and validated as an integer or decimal",
    };

    public static Variation PositionSuffixOrdering { get; } = new()
    {
        Concept = typeof(CharacterSequenceScanning),
        Title = "Position-suffix ordering",
        Change = "tokens carrying a trailing position digit are placed directly at the index that digit names",
    };

    public static Variation ReverseStampElimination { get; } = new()
    {
        Concept = typeof(CharacterSequenceScanning),
        Title = "Reverse stamp elimination",
        Change = "matching stamp placements are removed from the target in reverse order, clearing positions until only wildcards remain",
    };

    // One running total per position is built once, and a range is the upper total with the lower
    // total inverted out of it: O(1) per query on a sequence that never changes.
    public static Variation PrefixTotals { get; } = new()
    {
        Concept = typeof(CharacterSequenceScanning),
        Title = "Prefix totals",
        Change = "one running total per position is stored once, so every range is the upper total with the lower total inverted out of it",
    };

    public static Variation BackspaceReplayComparison { get; } = new()
    {
        Concept = typeof(CharacterSequenceScanning),
        Title = "Backspace replay comparison",
        Change = "each text is replayed through a stack that pops on a backspace character, and the resulting stacks are compared for equality",
    };

    // Forward and backward character maps enforce that each source letter maps to exactly
    // one target letter and no two source letters collapse onto the same target.
    public static Variation BijectiveCharacterMapping { get; } = new()
    {
        Concept = typeof(CharacterSequenceScanning),
        Title = "Bijective character mapping",
        Change = "paired forward and backward maps enforce a one-to-one character correspondence at every position",
    };

    public static Variation CamelCaseSubsequenceMatch { get; } = new()
    {
        Concept = typeof(CharacterSequenceScanning),
        Title = "Camel-case subsequence match",
        Change = "a pattern is matched as a subsequence of a query while every uppercase query letter must be consumed by the pattern",
    };

    // Any character whose count in a range is insufficient cannot appear in a valid substring, so
    // the range splits around every occurrence of such a character and recurses on both sides.
    public static Variation CharacterSplitDivideConquer { get; } = new()
    {
        Concept = typeof(CharacterSequenceScanning),
        Title = "Character-split divide and conquer",
        Change = "a character whose count cannot satisfy the property splits the range at its occurrences and both sides recurse",
    };

    public static Variation ComplexPairProductParse { get; } = new()
    {
        Concept = typeof(CharacterSequenceScanning),
        Title = "Complex-pair product parse",
        Change = "two complex number strings are parsed into real and imaginary parts before multiplying and formatting the product",
    };

    public static Variation IncrementalTargetPrefixSequence { get; } = new()
    {
        Concept = typeof(CharacterSequenceScanning),
        Title = "Incremental target-prefix sequence",
        Change = "a target string is built one character at a time, appending 'a' and incrementing the last character while recording every intermediate prefix",
    };

    public static Variation LinearExpressionParse { get; } = new()
    {
        Concept = typeof(CharacterSequenceScanning),
        Title = "Linear expression parse",
        Change = "an equation string is parsed into left and right coefficient and constant totals, solving the one linear equation they form",
    };

    // The two ends of the string are matched greedily, walking the nearest matching occurrence
    // from the opposite end inward one adjacent swap at a time.
    public static Variation PalindromeGreedySwaps { get; } = new()
    {
        Concept = typeof(CharacterSequenceScanning),
        Title = "Palindrome greedy swaps",
        Change = "outer characters are matched against the nearest equal occurrence from the opposite end, charging each adjacent swap as it walks inward",
    };

    // Matching allows each pattern position to match a source letter either literally or through
    // a replacement-pair relation, checked by a hash lookup per position.
    public static Variation ReplacementPairMatching { get; } = new()
    {
        Concept = typeof(CharacterSequenceScanning),
        Title = "Replacement pair matching",
        Change = "each pattern position matches a source character directly or through an allowed replacement pair checked by hash lookup",
    };

    public static Variation ReversedPrefixReplay { get; } = new()
    {
        Concept = typeof(CharacterSequenceScanning),
        Title = "Reversed-prefix replay",
        Change = "keystrokes are replayed with each special character reversing the string built so far",
    };

    // Each candidate word waits in a bucket keyed by the next character it needs while one
    // left-to-right scan of the text advances every word waiting on each character in turn.
    public static Variation SubsequenceWaitingBuckets { get; } = new()
    {
        Concept = typeof(CharacterSequenceScanning),
        Title = "Subsequence waiting buckets",
        Change = "candidate words wait in buckets keyed by their next needed character, so one scan of the text advances every waiting subsequence in step",
    };

    public static Variation VerticalColumnRead { get; } = new()
    {
        Concept = typeof(CharacterSequenceScanning),
        Title = "Vertical column read",
        Change = "words are read column by column for each character index, trimming trailing spaces from every column",
    };
}
