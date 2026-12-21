using DSAExperimentation.Learning.Model;

namespace DSAExperimentation.Learning.Concepts;

// The candidate-dominance family's concept (ARCHITECTURE 21.4, the review's candidate dominance):
// among candidates in arrival order, one an arriving candidate dominates - no more extreme, and
// younger - can never answer a later query, so it is dropped permanently and the front of what
// remains is the extremum. The library states it as MonotonicDeque over an order witness, with
// MaxWindowOrder and MinWindowOrder as the two witnesses the set closes over, MinMaxWindow as the
// pair kept together when a window is bounded by the distance between its extrema, and ParetoFrontier
// as the partial-order form, where the frontier is a set because no single candidate dominates.
internal sealed record CandidateDominance : Concept
{
    public override string Title => "Candidate dominance";

    public override IReadOnlyList<ConceptFamily> Families => [ConceptFamily.CandidateDominance];

    // The arriving key rules out every resident no larger: the front is the window's maximum, and
    // equal keys are represented by the newest, which stays in the window longest.
    public static Variation WindowMaximum { get; } = new()
    {
        Concept = typeof(CandidateDominance),
        Title = "Window maximum",
        Change = "an arriving key dominates every resident no larger, so the front is the window's maximum",
    };

    // The mirror order: the arriving key rules out every resident no smaller.
    public static Variation WindowMinimum { get; } = new()
    {
        Concept = typeof(CandidateDominance),
        Title = "Window minimum",
        Change = "an arriving key dominates every resident no smaller, so the front is the window's minimum",
    };

    // A window bounded by the spread between its extrema rather than by its width needs both fronts:
    // the minimum and the maximum are advanced together as the left edge steps forward.
    public static Variation PairedExtrema { get; } = new()
    {
        Concept = typeof(CandidateDominance),
        Title = "Paired extrema",
        Change = "both a maximum and a minimum front are kept together, so a window is bounded by the distance between its extrema",
    };

    // The arriving key resolves every resident it dominates, so each popped resident reads the
    // arriving position as its nearest greater (or smaller) element instead of waiting in a window.
    public static Variation NextGreaterResolution { get; } = new()
    {
        Concept = typeof(CandidateDominance),
        Title = "Next-greater resolution",
        Change = "an arriving key dominates and resolves every resident no larger, so each popped resident receives the arriving position as its nearest dominating element",
    };

    // A resident popped by a smaller arriving key has both its nearest smaller boundaries at the
    // moment of the pop, so the span it governs is closed once and contributes its range quantity.
    public static Variation HistogramSpan { get; } = new()
    {
        Concept = typeof(CandidateDominance),
        Title = "Histogram span",
        Change = "a smaller arriving key closes the span of every popped resident between its previous and next smaller boundaries",
    };

    // A monotone stack prunes dominated candidates from the top while removals or remaining counts
    // still permit, keeping the lexicographically best subsequence prefix.
    public static Variation MonotoneSelection { get; } = new()
    {
        Concept = typeof(CandidateDominance),
        Title = "Monotone selection",
        Change = "the stack keeps chosen candidates in monotone order, popping dominated tops whenever the budget or remaining supply allows",
    };

    // After sorting by one coordinate, a running extreme of the other coordinate decides which
    // candidates remain visible: any candidate at or below the extreme is dominated.
    public static Variation SweepExtremeBound { get; } = new()
    {
        Concept = typeof(CandidateDominance),
        Title = "Sweep extreme bound",
        Change = "sorting by one coordinate and maintaining a running extreme of the other decides which candidates stay visible",
    };

    // A monotonic stack of closed chunk maxima merges every chunk whose maximum exceeds an
    // arriving value, so the final stack size is the number of independently sortable chunks.
    public static Variation ChunkMergeBoundary { get; } = new()
    {
        Concept = typeof(CandidateDominance),
        Title = "Chunk merge boundary",
        Change = "a monotonic stack of chunk maxima merges every chunk whose maximum exceeds the arriving value",
    };

    // Each element contributes an interval reaching to its last occurrence, and the furthest
    // interval end seen so far closes every partition boundary where it meets the current index.
    public static Variation IntervalBoundarySweep { get; } = new()
    {
        Concept = typeof(CandidateDominance),
        Title = "Interval boundary sweep",
        Change = "each element reaches to its last occurrence and the furthest end seen so far closes a partition boundary where it meets the scan index",
    };

    // Candidates are sorted by value, the best prefix is selected, and a later candidate from
    // an unrepresented category swaps in for the weakest duplicate only when the objective improves.
    public static Variation SortedSwapSelection { get; } = new()
    {
        Concept = typeof(CandidateDominance),
        Title = "Sorted swap selection",
        Change = "after sorting by value the best prefix is kept, and later unrepresented candidates swap out the weakest duplicate when the combined objective improves",
    };

    // Arriving candidates accumulate into a running capacity pool, and each candidate is accepted
    // when its required weight fits the pool, spending that weight and carrying the rest forward.
    public static Variation BudgetedGreedySelection { get; } = new()
    {
        Concept = typeof(CandidateDominance),
        Title = "Budgeted greedy selection",
        Change = "candidates accumulate into a running capacity pool and each is accepted when its cost fits, spending that cost and carrying the surplus forward",
    };

    // Sorting intervals by right endpoint and greedily accepting the earliest-ending compatible
    // interval leaves the widest room for later intervals or stabbing points.
    public static Variation IntervalEndGreedy { get; } = new()
    {
        Concept = typeof(CandidateDominance),
        Title = "Interval-end greedy",
        Change = "intervals are sorted by right endpoint and each earliest-ending compatible interval is kept or stabbed, leaving maximum room for later intervals",
    };

    // Sorting values ascending and reading every stride-th candidate from a fixed offset selects
    // the optimal subset without comparing competing assignments.
    public static Variation SortedStrideSelection { get; } = new()
    {
        Concept = typeof(CandidateDominance),
        Title = "Sorted stride selection",
        Change = "values are sorted ascending and every stride-th entry from a fixed offset is selected, because the exchange argument pins the winning indices",
    };

    // A candidate held against a running balance is raised on a match and lowered on a
    // non-match; opposing pairs cancel, so a majority candidate beyond the survival threshold remains.
    public static Variation PairCancellation { get; } = new()
    {
        Concept = typeof(CandidateDominance),
        Title = "Pair cancellation",
        Change = "differing candidates cancel against a running balance, so a candidate appearing beyond the survival threshold is the one left standing",
    };

    // A stack holds surviving movers; an incoming opposing mover pops every smaller resident
    // until it is destroyed, both annihilate equally, or it survives on top.
    public static Variation StackCollisionResolution { get; } = new()
    {
        Concept = typeof(CandidateDominance),
        Title = "Stack collision resolution",
        Change = "a stack holds surviving movers, and an incoming opposing mover pops every smaller resident until it is stopped, annihilated equally, or survives on top",
    };

    // Each candidate carries the cost difference between two options; sorting by that
    // difference and taking the required quota picks the globally cheapest assignment.
    public static Variation SortedDifferenceGreedy { get; } = new()
    {
        Concept = typeof(CandidateDominance),
        Title = "Sorted difference greedy",
        Change = "candidates are sorted by the extra cost of one option over the other, and the required quota goes to the most favorable differences",
    };

    // Both sides are sorted and a two-pointer greedy pairs the next compatible extremes,
    // whether matching demands to supplies, seating ranks, or pairing heaviest with lightest.
    public static Variation SortedPairingGreedy { get; } = new()
    {
        Concept = typeof(CandidateDominance),
        Title = "Sorted pairing greedy",
        Change = "both sides are sorted and a two-pointer greedy pairs the next compatible extreme, leaving no crossing pair that could improve the objective",
    };

    // Two monotonic sweeps find the nearest blocking index on each side with asymmetric
    // tie handling, and the span product counts how many subarrays are credited to each index.
    public static Variation SymmetricBoundarySpans { get; } = new()
    {
        Concept = typeof(CandidateDominance),
        Title = "Symmetric boundary spans",
        Change = "two monotonic sweeps find the nearest blocking boundary on each side with asymmetric ties, and the product of distances counts each index's owned subarrays",
    };

    // Sorting arranges the values, after which filling alternating positions from the reversed
    // lower and upper halves guarantees the required wiggle inequalities.
    public static Variation SortedHalfInterleave { get; } = new()
    {
        Concept = typeof(CandidateDominance),
        Title = "Sorted half interleave",
        Change = "after sorting, filling alternating positions from the reversed lower and upper halves guarantees every wiggle inequality",
    };

    // With the array sorted and one element fixed, left and right pointers converge inward:
    // a sum below target moves left forward and a sum above target moves right backward.
    public static Variation SortedTwoPointerConvergence { get; } = new()
    {
        Concept = typeof(CandidateDominance),
        Title = "Sorted two-pointer convergence",
        Change = "after sorting and fixing one index, a left and right pointer converge inward by comparing the pair sum against the target",
    };

    // The extremum over a suffix is monotone as the scan advances; greedily cutting the shortest
    // prefix that attains the suffix extremum maximizes the lexicographic result.
    public static Variation SuffixExtremumCut { get; } = new()
    {
        Concept = typeof(CandidateDominance),
        Title = "Suffix extremum cut",
        Change = "the extremum of each suffix determines the next greedy cut, taking the shortest prefix that attains it before continuing on the remainder",
    };

    // Sweeping a right endpoint maintains the two largest blocking left bounds seen so far;
    // valid subarrays are counted against the maximum and the gain from removing its owner
    // accumulates as max minus second-max.
    public static Variation TwoLargestBoundGain { get; } = new()
    {
        Concept = typeof(CandidateDominance),
        Title = "Two-largest bound gain",
        Change = "a right-endpoint sweep keeps the two largest blocking left bounds, counting valid subarrays against the maximum and removal gain against max minus second-max",
    };

    // Two pointers close inward comparing mirrored characters; a mismatch rejects the string
    // or, with one skip allowed, retries after skipping either pointer.
    public static Variation MirrorPointerScan { get; } = new()
    {
        Concept = typeof(CandidateDominance),
        Title = "Mirror-pointer scan",
        Change = "two pointers close inward comparing mirrored characters, optionally retrying after skipping one side at the first mismatch",
    };

    // Two sorted inputs are merged by repeatedly taking the smaller head into the output
    // until one input is exhausted and the remainder is spliced on.
    public static Variation SortedMergeSelection { get; } = new()
    {
        Concept = typeof(CandidateDominance),
        Title = "Sorted merge selection",
        Change = "two sorted inputs are consumed in order by repeatedly selecting the smaller head for the output and splicing the remaining tail",
    };

    // A read cursor scans every element while a write cursor compacts kept elements into
    // the prefix in place, preserving their relative order.
    public static Variation StableWriteCompaction { get; } = new()
    {
        Concept = typeof(CandidateDominance),
        Title = "Stable write compaction",
        Change = "a read cursor scans every element while a write cursor compacts kept values into the prefix in place, preserving their order",
    };

    // A single pointer walk relinks references around removed nodes (or copies a successor's
    // value before bypassing it) without allocating replacement nodes.
    public static Variation PointerRelinkCompaction { get; } = new()
    {
        Concept = typeof(CandidateDominance),
        Title = "Pointer relink compaction",
        Change = "a single pointer walk relinks references around removed nodes, or copies a successor's value before bypassing it, without reallocating nodes",
    };

    // Bounded keys are partitioned into three contiguous regions in one pass by swapping
    // misplaced extremes inward while a scan cursor advances.
    public static Variation ThreeWayPartition { get; } = new()
    {
        Concept = typeof(CandidateDominance),
        Title = "Three-way partition",
        Change = "bounded values are partitioned into three contiguous regions in one pass by swapping misplaced extremes inward while a scan cursor advances",
    };

    // Walking a linked list rewires each node's next pointer to its predecessor (or to the
    // group's new predecessor), reversing one or more segments in place without reallocating.
    public static Variation PointerReversal { get; } = new()
    {
        Concept = typeof(CandidateDominance),
        Title = "Pointer reversal",
        Change = "a linked-list walk rewires each node's next pointer toward its predecessor or group head, reversing segments in place",
    };

    // Nodes are threaded onto separate chains by a predicate while preserving within-group
    // order, and the chains are concatenated at the end.
    public static Variation PointerStableGrouping { get; } = new()
    {
        Concept = typeof(CandidateDominance),
        Title = "Pointer stable grouping",
        Change = "a single walk threads nodes onto separate links by predicate and concatenates the chains, preserving relative order inside each group",
    };

    // A midpoint split, in-place reversal of the second half, and pairwise interleaving
    // rewires one list into its alternating end-to-middle order.
    public static Variation SplitReverseInterleave { get; } = new()
    {
        Concept = typeof(CandidateDominance),
        Title = "Split-reverse-interleave",
        Change = "the list splits at its midpoint, the second half is reversed in place, and the two halves interleave node by node",
    };

    // Two pointers separated by a fixed count advance together; when the lead reaches the
    // end, the trail points at the target index counted from the end.
    public static Variation GapWindowPointers { get; } = new()
    {
        Concept = typeof(CandidateDominance),
        Title = "Gap-window pointers",
        Change = "two pointers separated by a fixed gap advance together, so when the leader reaches the end the trailer marks the indexed-from-end node",
    };

    // Two pointers advance at different speeds so the slower one lands on the list's
    // midpoint when the faster one reaches the end.
    public static Variation FastSlowMidpoint { get; } = new()
    {
        Concept = typeof(CandidateDominance),
        Title = "Fast-slow midpoint",
        Change = "a fast pointer advances two steps for each slow pointer step, leaving the slow pointer at the midpoint when the fast one finishes",
    };

    // A length walk finds the rotation cut, then two pointer rewires make the tail cyclic
    // and break the link at the new tail.
    public static Variation PointerRingRotation { get; } = new()
    {
        Concept = typeof(CandidateDominance),
        Title = "Pointer ring rotation",
        Change = "the tail links back to the head to form a ring and the new tail's link is broken at the rotation cut",
    };

    // Values sorted descending are scanned while the running ordinal rises; the largest
    // ordinal still covered by the current value fixes the threshold statistic.
    public static Variation SortedThresholdBoundary { get; } = new()
    {
        Concept = typeof(CandidateDominance),
        Title = "Sorted threshold boundary",
        Change = "values sorted descending are scanned while the running ordinal stays within the current value, yielding the largest threshold statistic",
    };

    // Each incoming node is inserted into a growing sorted chain by walking pointers to its
    // sorted position and splicing it after the predecessor.
    public static Variation SortedPointerInsertion { get; } = new()
    {
        Concept = typeof(CandidateDominance),
        Title = "Sorted pointer insertion",
        Change = "each incoming node is walked along a growing sorted chain to its insertion point and spliced after its predecessor",
    };

    // Each arriving value probes a hash set or map for a previously seen duplicate or
    // complement before inserting itself as a future partner.
    public static Variation HashMembershipProbe { get; } = new()
    {
        Concept = typeof(CandidateDominance),
        Title = "Hash membership probe",
        Change = "each arriving value probes a hash set or map for a seen duplicate or complement before recording itself for later arrivals",
    };

    // A sorted copy defines the expected rank order; scanning the original alongside it
    // counts positions whose values disagree with their sorted rank.
    public static Variation SortedRankComparison { get; } = new()
    {
        Concept = typeof(CandidateDominance),
        Title = "Sorted rank comparison",
        Change = "a sorted copy gives the expected value at every rank, and a parallel scan counts positions whose original value differs",
    };

    // Values present in a custom priority list receive its index as sort rank; unranked
    // values sort after them by natural value order.
    public static Variation CustomOrderRanking { get; } = new()
    {
        Concept = typeof(CandidateDominance),
        Title = "Custom-order ranking",
        Change = "values appearing in the custom order receive that index as priority rank, and remaining values sort after all of them by value",
    };

    // A structure is flattened into a value array, sorted there, and rebuilt into the
    // output structure, making the sorting step independent of the original nodes.
    public static Variation FlattenSortRebuild { get; } = new()
    {
        Concept = typeof(CandidateDominance),
        Title = "Flatten-sort-rebuild",
        Change = "the structure is flattened into a value array, sorted, and rebuilt into the output structure",
    };

    // Querying an ordered list reports the searched value's current index and moves it to
    // the front, shifting later positions by one.
    public static Variation MoveToFrontList { get; } = new()
    {
        Concept = typeof(CandidateDominance),
        Title = "Move-to-front list",
        Change = "each query reports its value's current list index and then moves that value to the front, shifting intervening positions",
    };

    // Points sorted by x are scanned in consecutive triples; a segment closes exactly when
    // the cross-multiplied slope between consecutive pairs changes.
    public static Variation SortedSlopeRunCount { get; } = new()
    {
        Concept = typeof(CandidateDominance),
        Title = "Sorted slope-run count",
        Change = "points sorted by x are scanned in triples and a new segment starts whenever cross-multiplied consecutive slopes differ",
    };

    // A length pass fixes the base part size and remainder, then a pointer walk cuts the list
    // at computed boundaries so leading parts carry one extra node.
    public static Variation PointerChunkSplit { get; } = new()
    {
        Concept = typeof(CandidateDominance),
        Title = "Pointer chunk split",
        Change = "a length pass derives part sizes and a pointer walk cuts the list at computed boundaries, giving leading parts the remainder nodes",
    };

    // Query indices are order-ranked by comparing fixed-length trimmed digit suffixes, and
    // the requested rank selects the original index.
    public static Variation TrimmedSuffixRanking { get; } = new()
    {
        Concept = typeof(CandidateDominance),
        Title = "Trimmed suffix ranking",
        Change = "indices are ordered by comparing fixed-length trimmed suffixes of their number strings, and the k-th ranked index is returned",
    };

    public static Variation AdjacentNodeSplice { get; } = new()
    {
        Concept = typeof(CandidateDominance),
        Title = "Adjacent node splice",
        Change = "a walk over adjacent node pairs splices a computed node between them while preserving the original chain",
    };

    public static Variation LengthAlignedWalk { get; } = new()
    {
        Concept = typeof(CandidateDominance),
        Title = "Length-aligned walk",
        Change = "list lengths are aligned by advancing the longer head, then two pointers advance in lockstep until they meet",
    };

    public static Variation PairedEndSumScan { get; } = new()
    {
        Concept = typeof(CandidateDominance),
        Title = "Paired-end sum scan",
        Change = "the list is materialized or drained from both ends so mirror positions are paired and their twin sums maximized",
    };

    public static Variation SegmentSumRelink { get; } = new()
    {
        Concept = typeof(CandidateDominance),
        Title = "Segment sum relink",
        Change = "a pointer walk sums each run between delimiter nodes and relinks a single summed node in its place",
    };

    public static Variation SortedAdjacentGapScan { get; } = new()
    {
        Concept = typeof(CandidateDominance),
        Title = "Sorted adjacent gap scan",
        Change = "values are sorted and consecutive entries are scanned for the largest gap between neighbours",
    };

    public static Variation SortedExtremePairing { get; } = new()
    {
        Concept = typeof(CandidateDominance),
        Title = "Sorted extreme pairing",
        Change = "values are sorted and the two largest and two smallest entries are paired to maximize the product difference",
    };

    public static Variation LocalExtremumIndexScan { get; } = new()
    {
        Concept = typeof(CandidateDominance),
        Title = "Local-extremum index scan",
        Change = "a single list walk compares each node with its neighbours, recording positions of local extrema and the gap between consecutive ones",
    };

    public static Variation RunningMinimumGain { get; } = new()
    {
        Concept = typeof(CandidateDominance),
        Title = "Running minimum gain",
        Change = "a scan tracks the smallest earlier value and the best later gain over it in one pass",
    };

    public static Variation PrefixSuffixExtremumScan { get; } = new()
    {
        Concept = typeof(CandidateDominance),
        Title = "Prefix-suffix extremum scan",
        Change = "left prefix maxima and right suffix minima identify the boundaries of the out-of-order window",
    };

    public static Variation CoprimePairEnumeration { get; } = new()
    {
        Concept = typeof(CandidateDominance),
        Title = "Coprime pair enumeration",
        Change = "pairs of bounded values are enumerated and kept when their greatest common divisor is one",
    };

    public static Variation PositionSuffixOrdering { get; } = new()
    {
        Concept = typeof(CandidateDominance),
        Title = "Position-suffix ordering",
        Change = "tokens carrying a trailing position digit are placed directly at the index that digit names",
    };

    public static Variation SieveMarkingScan { get; } = new()
    {
        Concept = typeof(CandidateDominance),
        Title = "Sieve marking scan",
        Change = "once a prime candidate is found, its multiples are marked composite so later candidates skip marked entries",
    };

    public static Variation KeyedSumMerge { get; } = new()
    {
        Concept = typeof(CandidateDominance),
        Title = "Keyed sum merge",
        Change = "records sharing a key are accumulated into a map and emitted in sorted key order",
    };

    public static Variation FirstLastPredicateSpan { get; } = new()
    {
        Concept = typeof(CandidateDominance),
        Title = "First-last predicate span",
        Change = "a scan records the first and last positions satisfying a predicate and returns the span between them",
    };

    public static Variation CappedServiceSum { get; } = new()
    {
        Concept = typeof(CandidateDominance),
        Title = "Capped service sum",
        Change = "each queue member contributes the smaller of its remaining demand and the target member's limit, accumulated in one pass",
    };

    public static Variation CircularBanQueue { get; } = new()
    {
        Concept = typeof(CandidateDominance),
        Title = "Circular ban queue",
        Change = "two party queues rotate through the senate, with the earlier index banning the later opponent and re-entering behind it",
    };

    public static Variation CircularQueueSimulation { get; } = new()
    {
        Concept = typeof(CandidateDominance),
        Title = "Circular queue simulation",
        Change = "preferences are held in a queue whose front rotates to the back whenever it disagrees with the current stack demand",
    };

    public static Variation DivisorPairEnumeration { get; } = new()
    {
        Concept = typeof(CandidateDominance),
        Title = "Divisor pair enumeration",
        Change = "each value's divisor pairs are enumerated up to its square root to count divisors and add them when the count is four",
    };

    public static Variation CommonFactorEnumeration { get; } = new()
    {
        Concept = typeof(CandidateDominance),
        Title = "Common-factor enumeration",
        Change = "candidates dividing the first value are tested against the second value, counting those that divide both",
    };

    public static Variation AdjacentPrimeGapScan { get; } = new()
    {
        Concept = typeof(CandidateDominance),
        Title = "Adjacent prime gap scan",
        Change = "primes in the range are listed by a sieve and consecutive pairs are compared to find the smallest gap",
    };

    public static Variation GridAdjacentNumberFrequency { get; } = new()
    {
        Concept = typeof(CandidateDominance),
        Title = "Grid adjacent number frequency",
        Change = "each cell starts walks through its four directions accumulating numbers, and prime values are tallied by frequency",
    };

    public static Variation ReverseStampElimination { get; } = new()
    {
        Concept = typeof(CandidateDominance),
        Title = "Reverse stamp elimination",
        Change = "matching stamp placements are removed from the target in reverse order, clearing positions until only wildcards remain",
    };

    public static Variation RowMajorReshape { get; } = new()
    {
        Concept = typeof(CandidateDominance),
        Title = "Row-major reshape",
        Change = "cells are read in row-major order and written into a target shape by dividing the linear index into quotient and remainder",
    };

    public static Variation DimensionSwapTraversal { get; } = new()
    {
        Concept = typeof(CandidateDominance),
        Title = "Dimension-swap traversal",
        Change = "source cells at row and column coordinates are written to the swapped coordinate in a new matrix",
    };

    public static Variation FlattenTransformRebuild { get; } = new()
    {
        Concept = typeof(CandidateDominance),
        Title = "Flatten-transform-rebuild",
        Change = "the square matrix is flattened, reversed along its row order, and rebuilt so each row's reversal realizes a quarter-turn",
    };

    public static Variation RowColumnMarkerScan { get; } = new()
    {
        Concept = typeof(CandidateDominance),
        Title = "Row-column marker scan",
        Change = "zero positions are collected first, then their entire rows and columns are cleared while preserving the marking information outside the marked cells",
    };

    public static Variation SpiralBoundaryWalk { get; } = new()
    {
        Concept = typeof(CandidateDominance),
        Title = "Spiral boundary walk",
        Change = "top, bottom, left, and right boundaries shrink inward as cells are read or written along each side in turn",
    };

    public static Variation DiagonalZigzagTraversal { get; } = new()
    {
        Concept = typeof(CandidateDominance),
        Title = "Diagonal zigzag traversal",
        Change = "diagonals are visited in alternating up-right and down-left directions, toggling direction after each diagonal",
    };

    public static Variation RowMajorRotation { get; } = new()
    {
        Concept = typeof(CandidateDominance),
        Title = "Row-major rotation",
        Change = "the flattened grid is rotated by modular index arithmetic and mapped back into rows and columns",
    };

    public static Variation ConcentricRingRotation { get; } = new()
    {
        Concept = typeof(CandidateDominance),
        Title = "Concentric-ring rotation",
        Change = "each concentric ring of cells is extracted, rotated by its ring-specific step count, and written back in place",
    };

    public static Variation RowMirrorInversion { get; } = new()
    {
        Concept = typeof(CandidateDominance),
        Title = "Row-mirror inversion",
        Change = "each row is reversed while every bit is inverted, swapping its two ends as pointers close inward",
    };

    public static Variation NeighborhoodStateUpdate { get; } = new()
    {
        Concept = typeof(CandidateDominance),
        Title = "Neighbourhood state update",
        Change = "each cell's live neighbour count decides its next state, recorded in a snapshot or marker so in-place updates do not corrupt later reads",
    };

    public static Variation RowZigzagSkipTraversal { get; } = new()
    {
        Concept = typeof(CandidateDominance),
        Title = "Row-zigzag skip traversal",
        Change = "rows are visited in alternating directions while skipping every other cell within each row",
    };

    public static Variation FactorEnumeration { get; } = new()
    {
        Concept = typeof(CandidateDominance),
        Title = "Factor enumeration",
        Change = "candidates from one upward are tested as divisors and the requested rank-th divisor is returned as a factor",
    };

    public static Variation FrequencyGcdCheck { get; } = new()
    {
        Concept = typeof(CandidateDominance),
        Title = "Frequency GCD check",
        Change = "value frequencies are tallied in a map, and the greatest common divisor of all counts decides whether groups of some size can form",
    };

    public static Variation ComputedKeyRanking { get; } = new()
    {
        Concept = typeof(CandidateDominance),
        Title = "Computed-key ranking",
        Change = "each candidate value's computed key determines its rank, with ties broken by the value's natural order",
    };

    public static Variation StackScoreReplay { get; } = new()
    {
        Concept = typeof(CandidateDominance),
        Title = "Stack score replay",
        Change = "ops are replayed on a stack, combining the top two entries for additions, pushing a doubled top, or popping the top",
    };

    public static Variation RowColumnCountScan { get; } = new()
    {
        Concept = typeof(CandidateDominance),
        Title = "Row-column count scan",
        Change = "row and column totals are precomputed so each populated cell is counted only when its row or column contains another populated cell",
    };

    public static Variation CooldownMapScan { get; } = new()
    {
        Concept = typeof(CandidateDominance),
        Title = "Cooldown map scan",
        Change = "each task's next allowed day is stored in a map, and the current day advances past its cooldown before scheduling it",
    };

    public static Variation TripletCoordinateCap { get; } = new()
    {
        Concept = typeof(CandidateDominance),
        Title = "Triplet coordinate cap",
        Change = "triplets whose coordinates do not exceed the target are scanned, combining coordinates with a running maximum toward the target",
    };

    public static Variation DirectionVectorSimulation { get; } = new()
    {
        Concept = typeof(CandidateDominance),
        Title = "Direction-vector simulation",
        Change = "instructions move a position along a facing vector that rotates by quarter turns, and the resulting state decides boundedness",
    };

    public static Variation DivideConquerMergeSort { get; } = new()
    {
        Concept = typeof(CandidateDominance),
        Title = "Divide-conquer merge sort",
        Change = "the array is split in halves, each half is sorted recursively, and the sorted halves are merged in linear time",
    };

    public static Variation FisherYatesShuffle { get; } = new()
    {
        Concept = typeof(CandidateDominance),
        Title = "Fisher-Yates shuffle",
        Change = "each position swaps with a uniformly chosen remaining position, producing every permutation with equal probability",
    };

    public static Variation ReservoirSamplingPick { get; } = new()
    {
        Concept = typeof(CandidateDominance),
        Title = "Reservoir sampling pick",
        Change = "a single pass keeps a candidate with probability one over the number of qualifying elements seen so far",
    };

    public static Variation DequeRevealOrder { get; } = new()
    {
        Concept = typeof(CandidateDominance),
        Title = "Deque reveal order",
        Change = "sorted cards are assigned to positions by simulating the reveal-and-move-to-back process on a deque of indices",
    };

    public static Variation IndexTransformMapping { get; } = new()
    {
        Concept = typeof(CandidateDominance),
        Title = "Index transform mapping",
        Change = "each index maps to a transformed index by a step or modulo rule, placing the source value at its destination",
    };

    public static Variation RowExtremumSum { get; } = new()
    {
        Concept = typeof(CandidateDominance),
        Title = "Row extremum sum",
        Change = "each row is sorted or scanned so its maximum is selected, and selected row maxima are accumulated",
    };

    public static Variation DivisibilityRankSelection { get; } = new()
    {
        Concept = typeof(CandidateDominance),
        Title = "Divisibility rank selection",
        Change = "values are ordered ascending and scanned to find the first prefix whose elements satisfy the divisibility requirement",
    };

    public static Variation DigitTripleEnumeration { get; } = new()
    {
        Concept = typeof(CandidateDominance),
        Title = "Digit triple enumeration",
        Change = "three digit positions are chosen from the available digits, deduplicated in a set, and filtered for three-digit even values",
    };

    public static Variation KeyedTableAggregation { get; } = new()
    {
        Concept = typeof(CandidateDominance),
        Title = "Keyed table aggregation",
        Change = "orders are grouped into a table keyed by table number and food item, then rows are emitted in numeric key order with per-item counts",
    };

    public static Variation BoundedSplitCounting { get; } = new()
    {
        Concept = typeof(CandidateDominance),
        Title = "Bounded split counting",
        Change = "ways to split candies among three children with a per-child cap are counted by enumeration or inclusion-exclusion over the bounded sum",
    };

    public static Variation CrossProductCollinearityCheck { get; } = new()
    {
        Concept = typeof(CandidateDominance),
        Title = "Cross-product collinearity check",
        Change = "an anchored direction vector's cross product with each remaining point's vector is tested for zero to decide collinearity",
    };

    public static Variation TriangleAngleComputation { get; } = new()
    {
        Concept = typeof(CandidateDominance),
        Title = "Triangle angle computation",
        Change = "valid side lengths form a triangle and the law of cosines or supplementary angle identities compute its interior angles",
    };

    public static Variation SideLengthClassification { get; } = new()
    {
        Concept = typeof(CandidateDominance),
        Title = "Side-length classification",
        Change = "sorted side lengths are checked for the triangle inequality and equalities to classify the triangle by its angles and sides",
    };

    public static Variation DistanceSignatureCheck { get; } = new()
    {
        Concept = typeof(CandidateDominance),
        Title = "Distance-signature check",
        Change = "all pairwise squared distances between four points are compared against the pattern of four equal sides and two equal diagonals",
    };

    public static Variation AxisIntervalOverlapCheck { get; } = new()
    {
        Concept = typeof(CandidateDominance),
        Title = "Axis-interval overlap check",
        Change = "each rectangle's projections onto both axes are compared as intervals to decide whether their interiors overlap",
    };

    public static Variation InclusionExclusionArea { get; } = new()
    {
        Concept = typeof(CandidateDominance),
        Title = "Inclusion-exclusion area",
        Change = "two rectangle areas are summed and the area of their axis-aligned overlap is subtracted once",
    };

    public static Variation SortedTriangleTripleScan { get; } = new()
    {
        Concept = typeof(CandidateDominance),
        Title = "Sorted triangle triple scan",
        Change = "side lengths are sorted descending and consecutive triples are tested against the triangle inequality to find the largest perimeter",
    };

    public static Variation TripleCoordinateAreaEnumeration { get; } = new()
    {
        Concept = typeof(CandidateDominance),
        Title = "Triple coordinate area enumeration",
        Change = "point triples are enumerated and their cross-product area is compared to keep the largest triangle area",
    };

    public static Variation LineOfSightMoveCheck { get; } = new()
    {
        Concept = typeof(CandidateDominance),
        Title = "Line-of-sight move check",
        Change = "the queen is tested for one-move capture along rook or bishop sight lines, with a single blocking piece checked between them",
    };

    public static Variation ReflectionDivisibilityCheck { get; } = new()
    {
        Concept = typeof(CandidateDominance),
        Title = "Reflection divisibility check",
        Change = "the corner reached by the reflected ray is determined by the greatest common divisor of the room dimensions and the reduced parities",
    };

    public static Variation ExponentialCoverageCheck { get; } = new()
    {
        Concept = typeof(CandidateDominance),
        Title = "Exponential coverage check",
        Change = "each round multiplies the test capacity by the number of outcomes per pig, and the smallest count covering all buckets is found",
    };

    public static Variation DirectionalQueenReach { get; } = new()
    {
        Concept = typeof(CandidateDominance),
        Title = "Directional queen reach",
        Change = "eight ray directions radiate from the king, and the first queen encountered on each ray is the only attacker along that direction",
    };

    public static Variation OrthogonalProjectionSum { get; } = new()
    {
        Concept = typeof(CandidateDominance),
        Title = "Orthogonal projection sum",
        Change = "grid heights are summed as top projections while row maxima and column maxima give the two side projections",
    };

    public static Variation ExposedSurfaceAccumulation { get; } = new()
    {
        Concept = typeof(CandidateDominance),
        Title = "Exposed-surface accumulation",
        Change = "each cell contributes exposed top and bottom faces plus side faces determined by the height difference with its neighbours",
    };

    public static Variation SlopeFrequencyScan { get; } = new()
    {
        Concept = typeof(CandidateDominance),
        Title = "Slope-frequency scan",
        Change = "for each anchor point reduced slope keys are tallied in a map, and the largest collinear count is the maximum anchor frequency",
    };

    public static Variation DiagonalPairAreaScan { get; } = new()
    {
        Concept = typeof(CandidateDominance),
        Title = "Diagonal-pair area scan",
        Change = "pairs of points sharing an x-coordinate suggest rectangle diagonals, and a lookup confirms the other two corners to minimize area",
    };

    public static Variation RectangleCoverageValidation { get; } = new()
    {
        Concept = typeof(CandidateDominance),
        Title = "Rectangle-coverage validation",
        Change = "rectangle areas sum to the bounding rectangle's area and corner parity toggling must leave only the four outer corners",
    };

    public static Variation CyclicCutSymmetryCount { get; } = new()
    {
        Concept = typeof(CandidateDominance),
        Title = "Cyclic-cut symmetry count",
        Change = "cuts across a circular cake are counted with even-slice symmetry halving the number of distinct symmetric divisions",
    };

    public static Variation TimedCycleLookup { get; } = new()
    {
        Concept = typeof(CandidateDominance),
        Title = "Timed-cycle lookup",
        Change = "a periodic timer maps to a signal color by reducing within the repeating cycle and testing range boundaries",
    };

    public static Variation RingBufferQueueOperations { get; } = new()
    {
        Concept = typeof(CandidateDominance),
        Title = "Ring-buffer queue operations",
        Change = "a fixed-capacity ring buffer tracks head, tail, and count so enqueue, dequeue, front, and rear operate in constant time",
    };

    public static Variation RingBufferDequeOperations { get; } = new()
    {
        Concept = typeof(CandidateDominance),
        Title = "Ring-buffer deque operations",
        Change = "a fixed-capacity ring buffer supports insertion and removal at both ends by advancing head and tail in opposite directions",
    };

    public static Variation TwoDequeMiddleOperations { get; } = new()
    {
        Concept = typeof(CandidateDominance),
        Title = "Two-deque middle operations",
        Change = "two deques split the sequence around its midpoint so front, middle, and back insertions and removals stay near constant time",
    };

    public static Variation KeySetBackingStore { get; } = new()
    {
        Concept = typeof(CandidateDominance),
        Title = "Key-set backing store",
        Change = "presence is tracked in a compact keyed backing store with add, remove, and contains probing the stored keys",
    };

    public static Variation KeyValueMapBackingStore { get; } = new()
    {
        Concept = typeof(CandidateDominance),
        Title = "Key-value backing store",
        Change = "keys map to values in a backing store with put, get, and remove operations replacing or erasing entries",
    };

    public static Variation DynamicSequenceBackingStore { get; } = new()
    {
        Concept = typeof(CandidateDominance),
        Title = "Dynamic sequence backing store",
        Change = "a growable sequence supports indexed get, add, and insert and remove operations while maintaining element order",
    };

    public static Variation StackPrefixIncrementOperations { get; } = new()
    {
        Concept = typeof(CandidateDominance),
        Title = "Stack prefix-increment operations",
        Change = "a bounded stack supports push, pop, and incrementing the bottom k elements, draining or indexing a backing array to apply increments",
    };

    public static Variation TextCursorEditOperations { get; } = new()
    {
        Concept = typeof(CandidateDominance),
        Title = "Text-cursor edit operations",
        Change = "a text buffer with a cursor supports insert, delete, and cursor movement by list or sequence operations around the cursor position",
    };

    public static Variation LazyFlipBitsetOperations { get; } = new()
    {
        Concept = typeof(CandidateDominance),
        Title = "Lazy-flip bitset operations",
        Change = "a fixed bitset supports set, clear, flip, and count operations, tracking an eager or lazy flip flag over stored bits",
    };

    public static Variation HistoryStackNavigation { get; } = new()
    {
        Concept = typeof(CandidateDominance),
        Title = "History stack navigation",
        Change = "browser history maintains a back stack and forward stack so visit, back, and forward move between visited pages",
    };

    public static Variation ContiguousBlockAllocation { get; } = new()
    {
        Concept = typeof(CandidateDominance),
        Title = "Contiguous-block allocation",
        Change = "a linear memory array allocates the leftmost contiguous block of a requested size and frees blocks by id",
    };

    public static Variation PointFrequencyLookup { get; } = new()
    {
        Concept = typeof(CandidateDominance),
        Title = "Point-frequency lookup",
        Change = "points are counted by coordinates and queries enumerate square side lengths to count matching point quadruples",
    };

    public static Variation AtmDenominationWithdrawal { get; } = new()
    {
        Concept = typeof(CandidateDominance),
        Title = "ATM denomination withdrawal",
        Change = "available banknotes are tracked by denomination and withdrawals prefer larger notes while rolling back when exact change is impossible",
    };

    public static Variation ParkingSlotCountTracking { get; } = new()
    {
        Concept = typeof(CandidateDominance),
        Title = "Parking-slot count tracking",
        Change = "available spots are tracked per car type so each arrival is accepted while its category has a remaining slot",
    };

    public static Variation NamedTableRowOperations { get; } = new()
    {
        Concept = typeof(CandidateDominance),
        Title = "Named-table row operations",
        Change = "named tables store inserted rows by id and answer select projections by scanning stored rows in insertion order",
    };

    public static Variation GridCellValueOperations { get; } = new()
    {
        Concept = typeof(CandidateDominance),
        Title = "Grid-cell value operations",
        Change = "cell values are stored by row and column in a map or array and adjacent cells are summed for update and sum queries",
    };

    public static Variation FrequencyCountTracking { get; } = new()
    {
        Concept = typeof(CandidateDominance),
        Title = "Frequency-count tracking",
        Change = "value frequencies are tracked alongside frequency-of-frequency counts so add and existence queries inspect matching buckets",
    };

    public static Variation TwoStackQueueOperations { get; } = new()
    {
        Concept = typeof(CandidateDominance),
        Title = "Two-stack queue operations",
        Change = "an input stack and output stack transfer elements when the output is empty, giving queue order from stack operations",
    };

    public static Variation TwoQueueStackOperations { get; } = new()
    {
        Concept = typeof(CandidateDominance),
        Title = "Two-queue stack operations",
        Change = "an incoming queue and auxiliary queue rotate elements so the most recently pushed item stays at the front for popping",
    };

    public static Variation SwapRemoveRandomizedSet { get; } = new()
    {
        Concept = typeof(CandidateDominance),
        Title = "Swap-remove randomized set",
        Change = "values map to array indices and removal swaps the last element into the removed slot, allowing uniform random selection by index",
    };

    public static Variation LinkedIndexRandomizedCollection { get; } = new()
    {
        Concept = typeof(CandidateDominance),
        Title = "Linked-index randomized collection",
        Change = "duplicate values map to index sets in an array, and removal swaps the last occurrence into the removed slot to keep uniform sampling",
    };

    public static Variation PeekingIteratorBuffer { get; } = new()
    {
        Concept = typeof(CandidateDominance),
        Title = "Peeking-iterator buffer",
        Change = "an index cursor or one-element buffer caches the next element so peek returns it without consuming advance",
    };

    public static Variation RunLengthEncodedIterator { get; } = new()
    {
        Concept = typeof(CandidateDominance),
        Title = "Run-length-encoded iterator",
        Change = "encoded count-value pairs are consumed by decrementing the current run count and advancing to the next pair when exhausted",
    };

    public static Variation TimeWindowFrequencyQuery { get; } = new()
    {
        Concept = typeof(CandidateDominance),
        Title = "Time-window frequency query",
        Change = "tweet timestamps are stored per user and queries count entries falling within fixed-size time chunks of a range",
    };

    public static Variation ParenthesisInsertionEnumeration { get; } = new()
    {
        Concept = typeof(CandidateDominance),
        Title = "Parenthesis-insertion enumeration",
        Change = "every split position and parenthesis placement is generated between two coordinate numbers and validated as an integer or decimal",
    };

    public static Variation RookDirectionCaptureScan { get; } = new()
    {
        Concept = typeof(CandidateDominance),
        Title = "Rook direction capture scan",
        Change = "four rays from the rook's square are walked until the first piece, counting a capture when that piece is a black pawn",
    };

    public static Variation SortedBisectionProbe { get; } = new()
    {
        Concept = typeof(CandidateDominance),
        Title = "Sorted bisection probe",
        Change = "the midpoint of a narrowing sorted interval is compared against the target to halve the search range each step",
    };

    public static Variation BracketProgressiveTaxSum { get; } = new()
    {
        Concept = typeof(CandidateDominance),
        Title = "Bracket progressive tax sum",
        Change = "income is walked bracket by bracket, taxing each slice up to the next upper bound at its marginal rate",
    };

    public static Variation KnightMoveGridValidation { get; } = new()
    {
        Concept = typeof(CandidateDominance),
        Title = "Knight-move grid validation",
        Change = "the sequence of grid positions is checked to start at zero and each successive position to be a legal knight move from the previous one",
    };

    public static Variation CircleRectangleDistanceCheck { get; } = new()
    {
        Concept = typeof(CandidateDominance),
        Title = "Circle-rectangle distance check",
        Change = "the nearest point of the rectangle to the circle's center is clamped from coordinates and its distance is compared to the radius",
    };

    public static Variation ClosestFactorPairSearch { get; } = new()
    {
        Concept = typeof(CandidateDominance),
        Title = "Closest factor-pair search",
        Change = "candidate divisors near the square root are scanned for both num+1 and num+2 to find the closest product pair",
    };

    public static Variation InterleavedRandomClone { get; } = new()
    {
        Concept = typeof(CandidateDominance),
        Title = "Interleaved random-pointer clone",
        Change = "each original node is cloned into a map or interleaved after its source so next and random references can be rewired in one pass",
    };

    public static Variation LatticeCircleEnumeration { get; } = new()
    {
        Concept = typeof(CandidateDominance),
        Title = "Lattice-circle enumeration",
        Change = "integer grid points within bounded circle radii are enumerated by bounding boxes and deduplicated in a set",
    };

    public static Variation ShortUrlRegistryLookup { get; } = new()
    {
        Concept = typeof(CandidateDominance),
        Title = "Short-URL registry lookup",
        Change = "long URLs are mapped to generated short identifiers and stored in a list or map that decodes identifiers back to URLs",
    };

    public static Variation PeriodicDiscountBilling { get; } = new()
    {
        Concept = typeof(CandidateDominance),
        Title = "Periodic-discount billing",
        Change = "each bill adds item prices looked up from a catalog, applying a percentage discount on every n-th order",
    };

    public static Variation ConvexHullMonotoneChain { get; } = new()
    {
        Concept = typeof(CandidateDominance),
        Title = "Convex-hull monotone chain",
        Change = "points sorted by coordinates form lower and upper hulls by popping while the cross product turns clockwise",
    };

    public static Variation SortedPolygonPerimeterScan { get; } = new()
    {
        Concept = typeof(CandidateDominance),
        Title = "Sorted polygon perimeter scan",
        Change = "side lengths are sorted ascending and a running sum confirms each candidate side against the polygon inequality",
    };

    public static Variation PathNeighborColorChoice { get; } = new()
    {
        Concept = typeof(CandidateDominance),
        Title = "Path-neighbour colour choice",
        Change = "gardens on a path graph receive the first colour not used by already-coloured adjacent gardens",
    };

    public static Variation CircleRejectionSampling { get; } = new()
    {
        Concept = typeof(CandidateDominance),
        Title = "Circle rejection sampling",
        Change = "points are drawn uniformly from the enclosing square and rejected until one falls inside the circle, or sampled directly by polar angle",
    };

    public static Variation RejectionSamplingUniform { get; } = new()
    {
        Concept = typeof(CandidateDominance),
        Title = "Rejection-sampling uniform range",
        Change = "independent uniform draws are mapped into a target range and rejected when they fall in an incomplete rejection region",
    };

    public static Variation GridValleyRunTracking { get; } = new()
    {
        Concept = typeof(CandidateDominance),
        Title = "Grid valley-run tracking",
        Change = "diagonal runs are tracked by direction as cells descend then ascend, accumulating a V-shaped segment length",
    };

    public static Variation PointDiagonalRectangleScan { get; } = new()
    {
        Concept = typeof(CandidateDominance),
        Title = "Point-diagonal rectangle scan",
        Change = "point pairs are treated as rectangle diagonals and a corner lookup confirms whether the other two corners exist",
    };

    public static Variation DigitPositionCounting { get; } = new()
    {
        Concept = typeof(CandidateDominance),
        Title = "Digit-position counting",
        Change = "each decimal place's contribution to the count of digit one is computed from higher and lower parts with boundary corrections",
    };

    public static Variation RootPathSumSearch { get; } = new()
    {
        Concept = typeof(CandidateDominance),
        Title = "Root-path sum search",
        Change = "a depth-first walk carries the remaining target sum from the root and accepts a leaf whose path sum reaches zero",
    };

    public static Variation PalindromePrimeSearch { get; } = new()
    {
        Concept = typeof(CandidateDominance),
        Title = "Palindrome-prime search",
        Change = "candidates are scanned or generated as palindromes until one is verified prime above the lower bound",
    };

    public static Variation ReverseSubtractionReachability { get; } = new()
    {
        Concept = typeof(CandidateDominance),
        Title = "Reverse-subtraction reachability",
        Change = "the target coordinates are reduced backward by subtracting the smaller from the larger until reaching the start pair or overshooting",
    };

    public static Variation TriangleSpreadExtremum { get; } = new()
    {
        Concept = typeof(CandidateDominance),
        Title = "Triangle spread extremum",
        Change = "coordinate extremes by row or column bound the base and height, and their product gives the maximum triangle area",
    };

    public static Variation SortedPairSquareScan { get; } = new()
    {
        Concept = typeof(CandidateDominance),
        Title = "Sorted pair-square scan",
        Change = "rectangle pairs are sorted and pruned to intersect, taking the smaller side of each overlapping pair as the largest square side",
    };

    public static Variation PairwiseManhattanSum { get; } = new()
    {
        Concept = typeof(CandidateDominance),
        Title = "Pairwise Manhattan sum",
        Change = "coordinate differences are summed over all position pairs by closed-form row and column contributions",
    };

    public static Variation CandidateCircleDartSweep { get; } = new()
    {
        Concept = typeof(CandidateDominance),
        Title = "Candidate-circle dart sweep",
        Change = "candidate dartboards are placed through pairs of darts and each candidate's contained darts are counted to keep the maximum",
    };

    public static Variation ManhattanTransformPairing { get; } = new()
    {
        Concept = typeof(CandidateDominance),
        Title = "Manhattan-transform pairing",
        Change = "points are transformed into u and v coordinates where Manhattan distance becomes a maximum, and sorted sweeps find the closest pair",
    };

    public static Variation DiagonalGroupAreaScan { get; } = new()
    {
        Concept = typeof(CandidateDominance),
        Title = "Diagonal-group area scan",
        Change = "point pairs are grouped by shared midpoint and diagonal length, and orthogonal diagonals form rectangles whose minimum area is tracked",
    };

    public static Variation XorBasisMaxPartition { get; } = new()
    {
        Concept = typeof(CandidateDominance),
        Title = "XOR-basis partition maximum",
        Change = "the linear XOR basis over the array values and their sum determine the maximum partition value",
    };

    public static Variation SwapRemoveGridFlip { get; } = new()
    {
        Concept = typeof(CandidateDominance),
        Title = "Swap-remove grid flip",
        Change = "unchosen cells are tracked in an index array with swap-remove so each random flip chooses a uniform remaining cell",
    };

    public static Variation BlacklistRemapSampling { get; } = new()
    {
        Concept = typeof(CandidateDominance),
        Title = "Blacklist remap sampling",
        Change = "blacklisted values are remapped above the allowed prefix so uniform draws from the reduced range avoid them, or rejection retries bad draws",
    };

    public static Variation RowColumnRightTriangleTally { get; } = new()
    {
        Concept = typeof(CandidateDominance),
        Title = "Row-column right-triangle tally",
        Change = "row and column one-counts are tallied so each cell contributes (rowOnes - 1) × (colOnes - 1) right triangles with that cell at the corner",
    };

    public static Variation GrowingStrideSpiralWalk { get; } = new()
    {
        Concept = typeof(CandidateDominance),
        Title = "Growing-stride spiral walk",
        Change = "a walk moves in alternating horizontal and vertical strides of increasing length, emitting visited cells within the grid bounds",
    };

    public static Variation SweepLineUnionArea { get; } = new()
    {
        Concept = typeof(CandidateDominance),
        Title = "Sweep-line union area",
        Change = "rectangle edge events are swept by x-coordinate while an active y-interval union measures covered height between consecutive events",
    };

    public static Variation SweepLineAreaBisection { get; } = new()
    {
        Concept = typeof(CandidateDominance),
        Title = "Sweep-line area bisection",
        Change = "squares are swept by x to compute covered width as a function of y, and binary search finds the horizontal line halving total area",
    };

    public static Variation AncestorPathDirections { get; } = new()
    {
        Concept = typeof(CandidateDominance),
        Title = "Ancestor-path directions",
        Change = "root-to-node paths locate the lowest common ancestor, and directions from start up to it then down to destination form the route",
    };
}
