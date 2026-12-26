using DSAExperimentation.Benchmarks.ProblemSolutions;
using DSAExperimentation.Benchmarks.StrategySwaps;
using DSAExperimentation.Learning.Model;
using DSAExperimentation.Products.Sequences.Aggregates;
using DSAExperimentation.Relations.Graphs.Acyclic.Folding.Maintenance;
using DSAExperimentation.Relations.Graphs.Acyclic.Forests.Fenwick;
using DSAExperimentation.Relations.Graphs.Acyclic.Forests.Trees.Binary.Segment;

namespace DSAExperimentation.Learning.Concepts;

// The range aggregation family's general concept (ARCHITECTURE 21.4, the review's incremental
// aggregation family): combining a monoid's identity with a sequence's elements over any contiguous
// part of the sequence, answered by combining stored partial aggregates rather than reading the part.
// Which partials are stored, and therefore how a query decomposes and what an update rebuilds, is the
// concept's specialization axis; the monoid's laws are the precondition every configuration keeps.
internal sealed record RangeAggregation : Concept
{
    public override string Title => "Range aggregation";

    public override IReadOnlyList<ConceptFamily> Families => [ConceptFamily.IncrementalAggregation];

    // The family's specialization record (ARCHITECTURE 21.4): once the algebra has inverses, storing
    // each prefix total alone answers any range as one inversion and one combination, so the tree is
    // no longer needed. RangeSumQueryImmutableBenchmarks is the evidence: it exercises PrefixSums'
    // totals view on the immutable range-sum question the other configurations also answer.
    public static SpecializationRecord ToPrefixDifference { get; } = new(
        RelationshipEnd.Concept(typeof(RangeAggregation)),
        RelationshipEnd.Concept(typeof(PrefixDifference)),
        new SpecializationImplementations(
            [
                RelationshipEnd.LibraryType(typeof(SegmentTree<,>)),
                RelationshipEnd.LibraryType(typeof(FenwickTree<,>)),
                RelationshipEnd.LibraryType(typeof(SparseTable<,>)),
            ],
            [RelationshipEnd.LibraryType(typeof(PrefixSums<,>))]),
        typeof(RangeSumQueryImmutableBenchmarks),
        SpecializationKind.Refinement);

    // The children of one vertex are a sequence whose elements change, and the vertex wants all of them combined, so the
    // repair of a vertex with many children is a range aggregation. FoldMaintenanceBenchmarks has wide shapes, where this
    // counts, and a complete binary tree, where the maintained fold does the segment tree's work with more to keep.
    public static SpecializationRecord ToMaintainedFold { get; } = new(
        RelationshipEnd.Concept(typeof(RangeAggregation)),
        RelationshipEnd.Concept(typeof(MaintainedFold)),
        new SpecializationImplementations(
            [RelationshipEnd.LibraryType(typeof(BottomUpSegmentTree<,>))],
            [RelationshipEnd.LibraryType(typeof(KeepChildTree<,>))]),
        typeof(FoldMaintenanceBenchmarks),
        SpecializationKind.Composition);

    // The partials are the nodes of a binary tree over halves: a query meets O(log n) subtrees, and
    // only associativity is needed because the subtrees are combined in index order.
    public static Variation HierarchicalHalving { get; } = new()
    {
        Concept = typeof(RangeAggregation),
        Title = "Hierarchical halving",
        Change = "the partials are the nodes of a binary tree over halves, so a query combines O(log n) subtrees in index order",
    };

    // Each index owns the block its lowest set bit spans: a query meets O(log n) aligned blocks, and
    // a point update rebuilds the O(log n) blocks that contain the index.
    public static Variation LowBitBlocks { get; } = new()
    {
        Concept = typeof(RangeAggregation),
        Title = "Low-bit blocks",
        Change = "each index owns the block its lowest set bit spans, so a query combines O(log n) aligned blocks",
    };

    // Every power-of-two block is stored once: an idempotent monoid lets the two largest blocks cover
    // a range even though they overlap, so a query combines exactly two.
    public static Variation OverlappingPowerBlocks { get; } = new()
    {
        Concept = typeof(RangeAggregation),
        Title = "Overlapping power blocks",
        Change = "every power-of-two block is stored once, and an idempotent monoid lets two overlapping blocks cover any range",
    };

    // For all subarrays ending at each position, an idempotent bitwise aggregate changes only at
    // most once per bit, so only the distinct aggregate values and their start counts are kept.
    public static Variation CompressedAggregateRuns { get; } = new()
    {
        Concept = typeof(RangeAggregation),
        Title = "Compressed aggregate runs",
        Change = "subarrays ending at each position carry only their distinct idempotent aggregate values, with run counts of starts, because each extra element can change at most one bit",
    };

    // The sequence is partitioned into square-root-sized blocks whose precomputed summaries
    // answer most of a range, while only boundary fragments are inspected individually.
    public static Variation BlockDecomposition { get; } = new()
    {
        Concept = typeof(RangeAggregation),
        Title = "Block decomposition",
        Change = "the sequence is divided into square-root-sized blocks with precomputed block summaries, so each range query inspects whole blocks and only its boundary fragments",
    };

    // Each stack frame stores the aggregate of the stack prefix up to that depth, so a push
    // combines the new value with the previous prefix aggregate and a pop restores the prior one.
    public static Variation StackPrefixAggregate { get; } = new()
    {
        Concept = typeof(RangeAggregation),
        Title = "Stack prefix aggregate",
        Change = "each stack frame stores the aggregate of the prefix up to its depth, so push combines into the running aggregate and pop restores the previous frame's result",
    };

    // A running aggregate over the sequence is repaired in O(1) when one point changes, by
    // removing the old contribution of that index and adding its new contribution.
    public static Variation IncrementalAggregateRepair { get; } = new()
    {
        Concept = typeof(RangeAggregation),
        Title = "Incremental aggregate repair",
        Change = "a running aggregate is repaired when one point changes by subtracting the changed index's old contribution and adding its new one",
    };

    // A query updates every k-th index in a range directly by striding through indices l, l+k,
    // l+2k, ... and applying its combinable update to each visited position.
    public static Variation StridedRangeMultiplication { get; } = new()
    {
        Concept = typeof(RangeAggregation),
        Title = "Strided range multiplication",
        Change = "each query strides through l, l+k, l+2k, ... and applies a multiplicative update directly to every visited index in the arithmetic progression",
    };

    // For each candidate divisor, the running gcd is folded over all present multiples of that
    // divisor; reaching the candidate exactly marks it as an achievable subsequence gcd.
    public static Variation DivisorMultipleFold { get; } = new()
    {
        Concept = typeof(RangeAggregation),
        Title = "Divisor-multiple fold",
        Change = "each candidate divisor folds gcd over the present values that are its multiples, and landing back on the candidate marks it achievable",
    };

    // Items grouped by an invariant contribute pair counts; cross-group pairs follow from
    // (sum of pair counts)^2 minus sum of squares, with corrections for degenerate cases.
    public static Variation GroupPairProductIdentity { get; } = new()
    {
        Concept = typeof(RangeAggregation),
        Title = "Group pair-product identity",
        Change = "items are grouped by a shared invariant, each group contributes its pair count, and cross-group pair products come from a running sum and sum of squares",
    };

    // A rectangular range update overwrites every cell inside its bounds directly, while
    // point queries read back the stored cell value.
    public static Variation SubrectangleOverwrite { get; } = new()
    {
        Concept = typeof(RangeAggregation),
        Title = "Subrectangle overwrite",
        Change = "a rectangular range update overwrites every cell inside its bounds, and point queries read the stored cell value",
    };
}
