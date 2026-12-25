using DSAExperimentation.Benchmarks.ProblemSolutions;
using DSAExperimentation.Learning.Model;
using DSAExperimentation.Products.Sequences.Searching;
using DSAExperimentation.Products.Sequences.Sorted;
using DSAExperimentation.Relations.Graphs.Acyclic.Forests.Trees.Binary.Search.Balanced;

namespace DSAExperimentation.Learning.Concepts;

// The ordered set (ARCHITECTURE 21.4; program S, S16): a set of distinct values under a total order kept
// through insertions and deletions, answering membership and its least and greatest members. It is the
// boundary-maintenance family's dynamic sorted domain; its contracts are IOrderedSet and its refinements.
// Search trees are one family of realizations (BinarySearchTree, AvlTree, Treap, LeftLeaningRedBlackTree,
// OrderStatisticTreap); SkipList is the library's one that is not a tree; B-trees are another, and once the
// set stops changing a sorted array, which the record below reaches.
internal sealed record OrderedSet : Concept
{
    public override string Title => "Ordered set";

    public override IReadOnlyList<ConceptFamily> Families => [ConceptFamily.BoundaryMaintenance];

    // The set also answers the k-th smallest member and a member's rank; a search tree answers both along one
    // path by carrying each subtree's size.
    public static Variation OrderStatistics { get; } = new()
    {
        Concept = typeof(OrderedSet),
        Title = "Order statistics",
        Change = "the set also answers the k-th smallest member and a value's rank, which a search tree finds along one path by carrying each subtree's size",
    };

    // The least and greatest held are read while any member may be inserted or removed.
    public static Variation RollingExtremes { get; } = new()
    {
        Concept = typeof(OrderedSet),
        Title = "Rolling extremes",
        Change = "the least and greatest members are read while any member, not only an extreme, may be inserted or removed",
    };

    // The set answers the member nearest a query value, a predecessor or successor query found
    // in one ordered descent, while members arrive incrementally.
    public static Variation NearestValue { get; } = new()
    {
        Concept = typeof(OrderedSet),
        Title = "Nearest value",
        Change = "the set answers the member nearest a query value by one ordered descent while members arrive incrementally",
    };

    // The sorted order is scanned once so consecutive-value runs are maximal stretches where each
    // value is its predecessor plus one.
    public static Variation ConsecutiveRuns { get; } = new()
    {
        Concept = typeof(OrderedSet),
        Title = "Consecutive runs",
        Change = "scanning the ordered values once finds maximal runs where each value is its predecessor plus one",
    };

    // Counts are keyed by ordered value and consumed in ascending order: each value with copies
    // remaining starts a run of consecutive values of the required length, decrementing each step.
    public static Variation OrderedRunConsumption { get; } = new()
    {
        Concept = typeof(OrderedSet),
        Title = "Ordered run consumption",
        Change = "ordered value counts are consumed in ascending order, with each remaining value starting a run of the required consecutive length",
    };

    // Items arrive in descending priority and each carries the rank it must occupy among the
    // already-placed items, so inserting at that rank builds the final ordered sequence directly.
    public static Variation RankInsertion { get; } = new()
    {
        Concept = typeof(OrderedSet),
        Title = "Rank insertion",
        Change = "items arrive in priority order carrying the rank they must occupy among earlier items, so inserting at that rank yields the final ordering",
    };

    // Slots sit in a fixed index order; each arriving item claims the first unused slot whose
    // capacity meets its requirement, or is reported unplaceable.
    public static Variation IndexedCapacityScan { get; } = new()
    {
        Concept = typeof(OrderedSet),
        Title = "Indexed capacity scan",
        Change = "slots remain in index order and each arriving item claims the first unused slot whose capacity satisfies it",
    };

    // Keys arrive out of order in a known sequence; a cursor advances while consecutive keys
    // remain present, reporting the contiguous prefix or the block it just completed.
    public static Variation ConsecutivePrefixFrontier { get; } = new()
    {
        Concept = typeof(OrderedSet),
        Title = "Consecutive prefix frontier",
        Change = "keys arrive out of order while a cursor advances through consecutive present keys, maintaining the contiguous prefix frontier",
    };

    // Keys are ordered by a priority tuple and removing the minimum ordered key evicts the
    // least-recently or least-frequently used entry.
    public static Variation EvictionOrder { get; } = new()
    {
        Concept = typeof(OrderedSet),
        Title = "Eviction order",
        Change = "keys are kept in a priority order where removing the minimum ordered key evicts the cache entry",
    };

    // The static record (program S, S16): once the set stops changing it can be laid out as a sorted array and
    // searched by bisection, which drops the tree's nodes, links and rebalancing. The closest-nodes experiment
    // is the evidence: it flattens a search tree to its sorted order once and bisects it per query, against a
    // rescan per query; a per-query tree descent is the arm it lacks, which waits for the measurement round.
    // SortedArraySet is the ordered set that this leaves: every question it answers is a bisection.
    public static SpecializationRecord ToLowerBoundSearch { get; } = new(
        RelationshipEnd.Concept(typeof(OrderedSet)),
        RelationshipEnd.Concept(typeof(LowerBoundSearch)),
        new SpecializationImplementations(
            [
                RelationshipEnd.LibraryType(typeof(AvlTree<>)),
                RelationshipEnd.LibraryType(typeof(Treap<>)),
                RelationshipEnd.LibraryType(typeof(LeftLeaningRedBlackTree<>)),
                RelationshipEnd.LibraryType(typeof(SortedArraySet<>)),
            ],
            [RelationshipEnd.LibraryType(typeof(BinarySearch))]),
        typeof(ClosestNodesQueriesInABinarySearchTreeBenchmarks),
        SpecializationKind.Reduction);
}
