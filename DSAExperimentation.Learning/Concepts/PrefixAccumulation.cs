using DSAExperimentation.Learning.Model;

namespace DSAExperimentation.Learning.Concepts;

// Running prefix accumulation: one of the direct computations recorded beside the core concept families.
internal sealed record PrefixAccumulation : Concept
{
    public override string Title => "Running prefix accumulation";

    public override IReadOnlyList<ConceptFamily> Families => [ConceptFamily.SequenceScanning];

    // Positive rises between consecutive entries, with an implicit leading zero, count the
    // independent subarray increments needed to build the target array layer by layer.
    public static Variation AdjacentDifferenceScan { get; } = new()
    {
        Concept = typeof(PrefixAccumulation),
        Title = "Adjacent difference scan",
        Change = "positive rises between consecutive entries, measured from an implicit leading zero, count the subarray increments that must start at each boundary",
    };

    // A running open-minus-close balance dips below zero whenever an unmatched closer appears;
    // the accumulated deficit measures how many characters must be added or swapped to restore balance.
    public static Variation BalanceDeficitScan { get; } = new()
    {
        Concept = typeof(PrefixAccumulation),
        Title = "Balance-deficit scan",
        Change = "a running open-minus-close balance tracks the maximum deficit below zero, which tells how many unmatched closers must be repaired to balance the string",
    };

    // A running open-minus-close balance tracks nesting depth, and its maximum over the scan
    // is the deepest simultaneous nesting reached by the expression.
    public static Variation BalanceDepthScan { get; } = new()
    {
        Concept = typeof(PrefixAccumulation),
        Title = "Balance-depth scan",
        Change = "a running open-minus-close balance tracks current nesting depth, and its high-water mark is the deepest nesting reached",
    };

    // At each candidate position the prefix total so far is compared with the remaining
    // suffix total, and the split qualities decide whether the position satisfies the rule.
    public static Variation BalanceSplitScan { get; } = new()
    {
        Concept = typeof(PrefixAccumulation),
        Title = "Balance-split scan",
        Change = "a running prefix total is compared with total minus prefix at each candidate position, so the balance of the two sides decides its validity",
    };

    // Characters at depth zero delimit primitive pieces; emitting only characters whose
    // nested depth is positive strips the outermost layer of every piece.
    public static Variation DepthLayerProjection { get; } = new()
    {
        Concept = typeof(PrefixAccumulation),
        Title = "Depth-layer projection",
        Change = "characters whose running nesting depth lies beyond the outermost layer are projected into the result, stripping each primitive's outer pair",
    };

    // Each character is assigned to one of two groups by the parity of its nesting depth,
    // halving the maximum depth any single subsequence must carry.
    public static Variation DepthParityProjection { get; } = new()
    {
        Concept = typeof(PrefixAccumulation),
        Title = "Depth-parity projection",
        Change = "characters are projected into two groups according to the parity of their nesting depth, so alternating levels split the maximum depth in half",
    };

    // A running parity bit toggles sign on each swap, accumulating a signed difference over
    // the scan without tracking each player separately.
    public static Variation ParityToggleAccumulation { get; } = new()
    {
        Concept = typeof(PrefixAccumulation),
        Title = "Parity-toggle accumulation",
        Change = "a running swap-parity bit decides the sign of each contribution, accumulating one signed total instead of separate player totals",
    };

    // One left-to-right pass records running distinct counts over prefixes and a right-to-left
    // pass folds distinct suffix counts into them to evaluate every split point.
    public static Variation PrefixSuffixDistinctFold { get; } = new()
    {
        Concept = typeof(PrefixAccumulation),
        Title = "Prefix-suffix distinct fold",
        Change = "one pass records running distinct counts over every prefix while a second pass folds distinct suffix counts in to score each split",
    };

    // One running total per position is built once, and a range is the upper total with the lower
    // total inverted out of it: O(1) per query on a sequence that never changes.
    public static Variation PrefixTotals { get; } = new()
    {
        Concept = typeof(PrefixAccumulation),
        Title = "Prefix totals",
        Change = "one running total per position is stored once, so every range is the upper total with the lower total inverted out of it",
    };

    // A running surplus accumulates gains minus costs; whenever it dips negative no earlier
    // position can be a valid start, so the candidate resets past the deficit and the scan resumes.
    public static Variation SurplusResetScan { get; } = new()
    {
        Concept = typeof(PrefixAccumulation),
        Title = "Surplus-reset scan",
        Change = "a running surplus accumulates gains minus costs, and a negative surplus resets the candidate start past the deficit while total surplus decides feasibility",
    };

    // A forward pass enforces constraints from left neighbors and a backward pass enforces
    // the mirrored right-neighbor constraints, combining the two directional maxima.
    public static Variation TwoPassSlopeConstraints { get; } = new()
    {
        Concept = typeof(PrefixAccumulation),
        Title = "Two-pass slope constraints",
        Change = "a forward pass accumulates rises from left neighbors and a backward pass accumulates falls from right neighbors, with the larger requirement kept at each position",
    };
}
