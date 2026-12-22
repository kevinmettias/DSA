using DSAExperimentation.Learning.Model;

namespace DSAExperimentation.Learning.Concepts;

// Linear sequence scan: one of the direct computations recorded beside the core concept families.
internal sealed record LinearSequenceScan : Concept
{
    public override string Title => "Linear sequence scan";

    public override IReadOnlyList<ConceptFamily> Families => [ConceptFamily.SequenceScanning];

    public static Variation IndexTransformMapping { get; } = new()
    {
        Concept = typeof(LinearSequenceScan),
        Title = "Index transform mapping",
        Change = "each index maps to a transformed index by a step or modulo rule, placing the source value at its destination",
    };

    // Each element contributes an interval reaching to its last occurrence, and the furthest
    // interval end seen so far closes every partition boundary where it meets the current index.
    public static Variation IntervalBoundarySweep { get; } = new()
    {
        Concept = typeof(LinearSequenceScan),
        Title = "Interval boundary sweep",
        Change = "each element reaches to its last occurrence and the furthest end seen so far closes a partition boundary where it meets the scan index",
    };

    public static Variation PrefixSuffixExtremumScan { get; } = new()
    {
        Concept = typeof(LinearSequenceScan),
        Title = "Prefix-suffix extremum scan",
        Change = "left prefix maxima and right suffix minima identify the boundaries of the out-of-order window",
    };

    public static Variation RunningMinimumGain { get; } = new()
    {
        Concept = typeof(LinearSequenceScan),
        Title = "Running minimum gain",
        Change = "a scan tracks the smallest earlier value and the best later gain over it in one pass",
    };

    // A read cursor scans every element while a write cursor compacts kept elements into
    // the prefix in place, preserving their relative order.
    public static Variation StableWriteCompaction { get; } = new()
    {
        Concept = typeof(LinearSequenceScan),
        Title = "Stable write compaction",
        Change = "a read cursor scans every element while a write cursor compacts kept values into the prefix in place, preserving their order",
    };

    // After sorting by one coordinate, a running extreme of the other coordinate decides which
    // candidates remain visible: any candidate at or below the extreme is dominated.
    public static Variation SweepExtremeBound { get; } = new()
    {
        Concept = typeof(LinearSequenceScan),
        Title = "Sweep extreme bound",
        Change = "sorting by one coordinate and maintaining a running extreme of the other decides which candidates stay visible",
    };

    // Bounded keys are partitioned into three contiguous regions in one pass by swapping
    // misplaced extremes inward while a scan cursor advances.
    public static Variation ThreeWayPartition { get; } = new()
    {
        Concept = typeof(LinearSequenceScan),
        Title = "Three-way partition",
        Change = "bounded values are partitioned into three contiguous regions in one pass by swapping misplaced extremes inward while a scan cursor advances",
    };

    public static Variation TripletCoordinateCap { get; } = new()
    {
        Concept = typeof(LinearSequenceScan),
        Title = "Triplet coordinate cap",
        Change = "triplets whose coordinates do not exceed the target are scanned, combining coordinates with a running maximum toward the target",
    };

    // Summing absolute differences between consecutive entries, with an implicit leading
    // zero, accumulates total travel distance along a one-dimensional sequence of stops.
    public static Variation ConsecutiveDistanceAccumulation { get; } = new()
    {
        Concept = typeof(LinearSequenceScan),
        Title = "Consecutive-distance accumulation",
        Change = "absolute differences between consecutive entries, measured from an implicit leading zero, are summed to give total distance along the sequence",
    };

    // Summing only positive consecutive differences accumulates every independent upward
    // movement between adjacent entries.
    public static Variation PositiveRiseAccumulation { get; } = new()
    {
        Concept = typeof(LinearSequenceScan),
        Title = "Positive-rise accumulation",
        Change = "positive differences between consecutive entries are summed independently, capturing each upward movement as a separate gain",
    };
}
