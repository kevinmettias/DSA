using DSAExperimentation.Learning.Model;

namespace DSAExperimentation.Learning.Concepts;

// Hash-backed lookup: one of the direct computations recorded beside the core concept families.
internal sealed record HashBackedLookup : Concept
{
    public override string Title => "Hash-backed lookup";

    public override IReadOnlyList<ConceptFamily> Families => [ConceptFamily.StructuredDataManipulation];

    public static Variation FrequencyGcdCheck { get; } = new()
    {
        Concept = typeof(HashBackedLookup),
        Title = "Frequency GCD check",
        Change = "value frequencies are tallied in a map, and the greatest common divisor of all counts decides whether groups of some size can form",
    };

    // Each arriving value probes a hash set or map for a previously seen duplicate or
    // complement before inserting itself as a future partner.
    public static Variation HashMembershipProbe { get; } = new()
    {
        Concept = typeof(HashBackedLookup),
        Title = "Hash membership probe",
        Change = "each arriving value probes a hash set or map for a seen duplicate or complement before recording itself for later arrivals",
    };

    public static Variation KeyedSumMerge { get; } = new()
    {
        Concept = typeof(HashBackedLookup),
        Title = "Keyed sum merge",
        Change = "records sharing a key are accumulated into a map and emitted in sorted key order",
    };

    public static Variation KeyedTableAggregation { get; } = new()
    {
        Concept = typeof(HashBackedLookup),
        Title = "Keyed table aggregation",
        Change = "orders are grouped into a table keyed by table number and food item, then rows are emitted in numeric key order with per-item counts",
    };

    // A single pointer walk relinks references around removed nodes (or copies a successor's
    // value before bypassing it) without allocating replacement nodes.
    public static Variation PointerRelinkCompaction { get; } = new()
    {
        Concept = typeof(HashBackedLookup),
        Title = "Pointer relink compaction",
        Change = "a single pointer walk relinks references around removed nodes, or copies a successor's value before bypassing it, without reallocating nodes",
    };

    // Each string is reduced to its character-count signature, so equality or grouping is
    // decided by comparing letter-frequency signatures rather than character order.
    public static Variation CharacterCountSignature { get; } = new()
    {
        Concept = typeof(HashBackedLookup),
        Title = "Character-count signature",
        Change = "strings are reduced to character-frequency signatures, so equality, grouping, or first unique position is decided by count signatures",
    };

    // Each filled cell contributes composite row, column, and box keys to one set; a
    // duplicate key reveals a constraint violation.
    public static Variation CompositeKeySetValidation { get; } = new()
    {
        Concept = typeof(HashBackedLookup),
        Title = "Composite key-set validation",
        Change = "each item contributes composite string keys to one set, and a duplicate key reveals a constraint violation",
    };

    // Letter counts yield half of each letter in ascending order as the left half, one odd
    // letter as the center, and the reversed left half as the mirrored right half.
    public static Variation PalindromeHalfMirror { get; } = new()
    {
        Concept = typeof(HashBackedLookup),
        Title = "Palindrome half mirror",
        Change = "halved letter counts build the ascending left half, one odd letter sits at the center, and mirroring the half supplies the right side",
    };

    // Every prefix and suffix pair of each word is precomputed into a hash key whose value is the
    // largest index of a word having that prefix and suffix.
    public static Variation PrefixSuffixPairIndex { get; } = new()
    {
        Concept = typeof(HashBackedLookup),
        Title = "Prefix-suffix pair index",
        Change = "every prefix and suffix combination of each word is precomputed into a hash key mapping to the largest matching word index",
    };

    // Every eligible subarray is serialized into a signature string and deduplicated in a
    // set, so the answer is the count of distinct subarray signatures.
    public static Variation SubarraySignatureSet { get; } = new()
    {
        Concept = typeof(HashBackedLookup),
        Title = "Subarray signature set",
        Change = "eligible subarrays are serialized into signature strings and recorded in a set, so distinctness is decided by string membership",
    };

    // The paragraph is tokenized into lower-case words, banned words are skipped, and
    // surviving words are tallied in a frequency map while tracking the running best.
    public static Variation TokenFrequencyScan { get; } = new()
    {
        Concept = typeof(HashBackedLookup),
        Title = "Token frequency scan",
        Change = "a paragraph tokenizes into lower-case words, banned tokens are skipped, and counts are tallied while updating a running most-frequent word",
    };
}
