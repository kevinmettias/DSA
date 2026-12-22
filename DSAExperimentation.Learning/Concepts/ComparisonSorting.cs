using DSAExperimentation.Learning.Model;

namespace DSAExperimentation.Learning.Concepts;

// Comparison sorting: one of the direct computations recorded beside the core concept families.
internal sealed record ComparisonSorting : Concept
{
    public override string Title => "Comparison sorting";

    public override IReadOnlyList<ConceptFamily> Families => [ConceptFamily.OrderingAndSelection];

    public static Variation ComputedKeyRanking { get; } = new()
    {
        Concept = typeof(ComparisonSorting),
        Title = "Computed-key ranking",
        Change = "each candidate value's computed key determines its rank, with ties broken by the value's natural order",
    };

    // Values present in a custom priority list receive its index as sort rank; unranked
    // values sort after them by natural value order.
    public static Variation CustomOrderRanking { get; } = new()
    {
        Concept = typeof(ComparisonSorting),
        Title = "Custom-order ranking",
        Change = "values appearing in the custom order receive that index as priority rank, and remaining values sort after all of them by value",
    };

    public static Variation DivideConquerMergeSort { get; } = new()
    {
        Concept = typeof(ComparisonSorting),
        Title = "Divide-conquer merge sort",
        Change = "the array is split in halves, each half is sorted recursively, and the sorted halves are merged in linear time",
    };

    public static Variation DivisibilityRankSelection { get; } = new()
    {
        Concept = typeof(ComparisonSorting),
        Title = "Divisibility rank selection",
        Change = "values are ordered ascending and scanned to find the first prefix whose elements satisfy the divisibility requirement",
    };

    // A structure is flattened into a value array, sorted there, and rebuilt into the
    // output structure, making the sorting step independent of the original nodes.
    public static Variation FlattenSortRebuild { get; } = new()
    {
        Concept = typeof(ComparisonSorting),
        Title = "Flatten-sort-rebuild",
        Change = "the structure is flattened into a value array, sorted, and rebuilt into the output structure",
    };

    public static Variation SortedAdjacentGapScan { get; } = new()
    {
        Concept = typeof(ComparisonSorting),
        Title = "Sorted adjacent gap scan",
        Change = "values are sorted and consecutive entries are scanned for the largest gap between neighbours",
    };

    public static Variation SortedExtremePairing { get; } = new()
    {
        Concept = typeof(ComparisonSorting),
        Title = "Sorted extreme pairing",
        Change = "values are sorted and the two largest and two smallest entries are paired to maximize the product difference",
    };

    // Sorting arranges the values, after which filling alternating positions from the reversed
    // lower and upper halves guarantees the required wiggle inequalities.
    public static Variation SortedHalfInterleave { get; } = new()
    {
        Concept = typeof(ComparisonSorting),
        Title = "Sorted half interleave",
        Change = "after sorting, filling alternating positions from the reversed lower and upper halves guarantees every wiggle inequality",
    };

    // A sorted copy defines the expected rank order; scanning the original alongside it
    // counts positions whose values disagree with their sorted rank.
    public static Variation SortedRankComparison { get; } = new()
    {
        Concept = typeof(ComparisonSorting),
        Title = "Sorted rank comparison",
        Change = "a sorted copy gives the expected value at every rank, and a parallel scan counts positions whose original value differs",
    };

    // Points sorted by x are scanned in consecutive triples; a segment closes exactly when
    // the cross-multiplied slope between consecutive pairs changes.
    public static Variation SortedSlopeRunCount { get; } = new()
    {
        Concept = typeof(ComparisonSorting),
        Title = "Sorted slope-run count",
        Change = "points sorted by x are scanned in triples and a new segment starts whenever cross-multiplied consecutive slopes differ",
    };

    // Sorting values ascending and reading every stride-th candidate from a fixed offset selects
    // the optimal subset without comparing competing assignments.
    public static Variation SortedStrideSelection { get; } = new()
    {
        Concept = typeof(ComparisonSorting),
        Title = "Sorted stride selection",
        Change = "values are sorted ascending and every stride-th entry from a fixed offset is selected, because the exchange argument pins the winning indices",
    };

    // Candidates are sorted by value, the best prefix is selected, and a later candidate from
    // an unrepresented category swaps in for the weakest duplicate only when the objective improves.
    public static Variation SortedSwapSelection { get; } = new()
    {
        Concept = typeof(ComparisonSorting),
        Title = "Sorted swap selection",
        Change = "after sorting by value the best prefix is kept, and later unrepresented candidates swap out the weakest duplicate when the combined objective improves",
    };

    // Values sorted descending are scanned while the running ordinal rises; the largest
    // ordinal still covered by the current value fixes the threshold statistic.
    public static Variation SortedThresholdBoundary { get; } = new()
    {
        Concept = typeof(ComparisonSorting),
        Title = "Sorted threshold boundary",
        Change = "values sorted descending are scanned while the running ordinal stays within the current value, yielding the largest threshold statistic",
    };

    // After sorting by one coordinate, a running extreme of the other coordinate decides which
    // candidates remain visible: any candidate at or below the extreme is dominated.
    public static Variation SweepExtremeBound { get; } = new()
    {
        Concept = typeof(ComparisonSorting),
        Title = "Sweep extreme bound",
        Change = "sorting by one coordinate and maintaining a running extreme of the other decides which candidates stay visible",
    };

    // Query indices are order-ranked by comparing fixed-length trimmed digit suffixes, and
    // the requested rank selects the original index.
    public static Variation TrimmedSuffixRanking { get; } = new()
    {
        Concept = typeof(ComparisonSorting),
        Title = "Trimmed suffix ranking",
        Change = "indices are ordered by comparing fixed-length trimmed suffixes of their number strings, and the k-th ranked index is returned",
    };
}
