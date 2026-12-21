using DSAExperimentation.Learning.Model;

namespace DSAExperimentation.Learning.Concepts;

// The range aggregation family's specialization (ARCHITECTURE 21.4): once the monoid has inverses -
// once it is a group - one stored prefix total per position answers every range as the upper total
// combined with the inverse of the lower one. It is the family's prefix configuration, and the record
// on RangeAggregation points here.
internal sealed record PrefixDifference : Concept
{
    public override string Title => "Prefix difference";

    public override IReadOnlyList<ConceptFamily> Families => [ConceptFamily.IncrementalAggregation];

    // One running total per position is built once, and a range is the upper total with the lower
    // total inverted out of it: O(1) per query on a sequence that never changes.
    public static Variation PrefixTotals { get; } = new()
    {
        Concept = typeof(PrefixDifference),
        Title = "Prefix totals",
        Change = "one running total per position is stored once, so every range is the upper total with the lower total inverted out of it",
    };

    // Start and end events are sorted by coordinate and folded into a running prefix sum
    // whose high-water mark is the maximum simultaneous overlap.
    public static Variation EventSweepDeltaTotals { get; } = new()
    {
        Concept = typeof(PrefixDifference),
        Title = "Event-sweep delta totals",
        Change = "sorted coordinate events are accumulated as a running prefix sum whose high-water mark is the maximum simultaneous overlap",
    };

    // Positive rises between consecutive entries, with an implicit leading zero, count the
    // independent subarray increments needed to build the target array layer by layer.
    public static Variation AdjacentDifferenceScan { get; } = new()
    {
        Concept = typeof(PrefixDifference),
        Title = "Adjacent difference scan",
        Change = "positive rises between consecutive entries, measured from an implicit leading zero, count the subarray increments that must start at each boundary",
    };

    // A running open-minus-close balance dips below zero whenever an unmatched closer appears;
    // the accumulated deficit measures how many characters must be added or swapped to restore balance.
    public static Variation BalanceDeficitScan { get; } = new()
    {
        Concept = typeof(PrefixDifference),
        Title = "Balance-deficit scan",
        Change = "a running open-minus-close balance tracks the maximum deficit below zero, which tells how many unmatched closers must be repaired to balance the string",
    };

    // A running surplus accumulates gains minus costs; whenever it dips negative no earlier
    // position can be a valid start, so the candidate resets past the deficit and the scan resumes.
    public static Variation SurplusResetScan { get; } = new()
    {
        Concept = typeof(PrefixDifference),
        Title = "Surplus-reset scan",
        Change = "a running surplus accumulates gains minus costs, and a negative surplus resets the candidate start past the deficit while total surplus decides feasibility",
    };

    // A running open-minus-close balance tracks nesting depth, and its maximum over the scan
    // is the deepest simultaneous nesting reached by the expression.
    public static Variation BalanceDepthScan { get; } = new()
    {
        Concept = typeof(PrefixDifference),
        Title = "Balance-depth scan",
        Change = "a running open-minus-close balance tracks current nesting depth, and its high-water mark is the deepest nesting reached",
    };

    // At each candidate position the prefix total so far is compared with the remaining
    // suffix total, and the split qualities decide whether the position satisfies the rule.
    public static Variation BalanceSplitScan { get; } = new()
    {
        Concept = typeof(PrefixDifference),
        Title = "Balance-split scan",
        Change = "a running prefix total is compared with total minus prefix at each candidate position, so the balance of the two sides decides its validity",
    };

    // Summing only positive consecutive differences accumulates every independent upward
    // movement between adjacent entries.
    public static Variation PositiveRiseAccumulation { get; } = new()
    {
        Concept = typeof(PrefixDifference),
        Title = "Positive-rise accumulation",
        Change = "positive differences between consecutive entries are summed independently, capturing each upward movement as a separate gain",
    };

    // Each character is assigned to one of two groups by the parity of its nesting depth,
    // halving the maximum depth any single subsequence must carry.
    public static Variation DepthParityProjection { get; } = new()
    {
        Concept = typeof(PrefixDifference),
        Title = "Depth-parity projection",
        Change = "characters are projected into two groups according to the parity of their nesting depth, so alternating levels split the maximum depth in half",
    };

    // A running parity bit toggles sign on each swap, accumulating a signed difference over
    // the scan without tracking each player separately.
    public static Variation ParityToggleAccumulation { get; } = new()
    {
        Concept = typeof(PrefixDifference),
        Title = "Parity-toggle accumulation",
        Change = "a running swap-parity bit decides the sign of each contribution, accumulating one signed total instead of separate player totals",
    };

    // Characters at depth zero delimit primitive pieces; emitting only characters whose
    // nested depth is positive strips the outermost layer of every piece.
    public static Variation DepthLayerProjection { get; } = new()
    {
        Concept = typeof(PrefixDifference),
        Title = "Depth-layer projection",
        Change = "characters whose running nesting depth lies beyond the outermost layer are projected into the result, stripping each primitive's outer pair",
    };

    // Summing absolute differences between consecutive entries, with an implicit leading
    // zero, accumulates total travel distance along a one-dimensional sequence of stops.
    public static Variation ConsecutiveDistanceAccumulation { get; } = new()
    {
        Concept = typeof(PrefixDifference),
        Title = "Consecutive-distance accumulation",
        Change = "absolute differences between consecutive entries, measured from an implicit leading zero, are summed to give total distance along the sequence",
    };

    // A forward pass enforces constraints from left neighbors and a backward pass enforces
    // the mirrored right-neighbor constraints, combining the two directional maxima.
    public static Variation TwoPassSlopeConstraints { get; } = new()
    {
        Concept = typeof(PrefixDifference),
        Title = "Two-pass slope constraints",
        Change = "a forward pass accumulates rises from left neighbors and a backward pass accumulates falls from right neighbors, with the larger requirement kept at each position",
    };

    // One left-to-right pass records running distinct counts over prefixes and a right-to-left
    // pass folds distinct suffix counts into them to evaluate every split point.
    public static Variation PrefixSuffixDistinctFold { get; } = new()
    {
        Concept = typeof(PrefixDifference),
        Title = "Prefix-suffix distinct fold",
        Change = "one pass records running distinct counts over every prefix while a second pass folds distinct suffix counts in to score each split",
    };

    // A right-to-left bit scan propagates carry across runs of ones, counting each digit's
    // contribution to the total number of halving and increment steps.
    public static Variation BinaryCarryScan { get; } = new()
    {
        Concept = typeof(PrefixDifference),
        Title = "Binary carry scan",
        Change = "a right-to-left bit scan carries across runs of ones, accumulating each digit's contribution to the step count",
    };

    // Digits are consumed from least significant to most significant with a running carry,
    // emitting each place value's result digit and forwarding the remaining carry.
    public static Variation DigitCarryAddition { get; } = new()
    {
        Concept = typeof(PrefixDifference),
        Title = "Digit carry addition",
        Change = "digits are processed from least significant to most significant with a running carry, emitting result digits and forwarding any remaining carry",
    };

    // Two integers are added by XOR-ing carry-less bits while shifting the bitwise AND
    // carry left and folding it back in until no carry remains.
    public static Variation BitwiseCarryLoop { get; } = new()
    {
        Concept = typeof(PrefixDifference),
        Title = "Bitwise carry loop",
        Change = "bitwise XOR gives the carry-less sum while shifted AND carries are folded back in repeated steps until the carry vanishes",
    };

    public static Variation BitMaskCountingScan { get; } = new()
    {
        Concept = typeof(PrefixDifference),
        Title = "Bit-mask counting scan",
        Change = "each bit position is inspected by shift-and-mask or cleared together with its lowest set bit, accumulating the count of set bits",
    };

    public static Variation BitReversalShift { get; } = new()
    {
        Concept = typeof(PrefixDifference),
        Title = "Bit reversal shift",
        Change = "bits are consumed from the low end and shifted into a result so their order within the fixed word width is reversed",
    };

    public static Variation BitPatternPowerCheck { get; } = new()
    {
        Concept = typeof(PrefixDifference),
        Title = "Bit-pattern power check",
        Change = "a bitwise pattern check decides whether a positive value has exactly one set bit, identifying powers of two",
    };

    public static Variation BaseDivisionPredicate { get; } = new()
    {
        Concept = typeof(PrefixDifference),
        Title = "Base-division predicate",
        Change = "repeatedly dividing by the base until a remainder or the value one decides whether the value is a power of that base",
    };

    public static Variation BitModuloCounter { get; } = new()
    {
        Concept = typeof(PrefixDifference),
        Title = "Bit modulo counter",
        Change = "each bit position is counted across all values modulo the required multiplicity and its residue reconstructs the unique value",
    };

    public static Variation DigitalRootReduction { get; } = new()
    {
        Concept = typeof(PrefixDifference),
        Title = "Digital-root reduction",
        Change = "repeatedly summing decimal digits collapses a number to its single-digit digital root",
    };

    public static Variation DigitReversalAccumulation { get; } = new()
    {
        Concept = typeof(PrefixDifference),
        Title = "Digit reversal accumulation",
        Change = "digits are peeled from the low end and accumulated into a reversed result with overflow checks at each step",
    };

    public static Variation BinomialReductionProjection { get; } = new()
    {
        Concept = typeof(PrefixDifference),
        Title = "Binomial reduction projection",
        Change = "repeated adjacent sums project the string onto a linear combination of its original digits weighted by binomial coefficients",
    };

    public static Variation BitCountPrimeLookup { get; } = new()
    {
        Concept = typeof(PrefixDifference),
        Title = "Bit-count prime lookup",
        Change = "each integer's set-bit count is looked up in a precomputed set of prime populations to decide whether it qualifies",
    };

    public static Variation BinaryDigitAccumulation { get; } = new()
    {
        Concept = typeof(PrefixDifference),
        Title = "Binary digit accumulation",
        Change = "digits are folded left to right with result = result × 2 + digit, converting a bit sequence into its numeric value",
    };

    public static Variation RunningGcdAccumulation { get; } = new()
    {
        Concept = typeof(PrefixDifference),
        Title = "Running GCD accumulation",
        Change = "a running greatest common divisor is combined with each array value until the overall divisor stabilizes",
    };
}
