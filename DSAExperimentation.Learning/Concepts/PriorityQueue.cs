using DSAExperimentation.Benchmarks.StrategySwaps;
using DSAExperimentation.Learning.Model;
using DSAExperimentation.Relations.Graphs.Acyclic.Forests.Trees.Complete.Heaps;

namespace DSAExperimentation.Learning.Concepts;

// The priority queue (ARCHITECTURE 21.4; program S, S15): a multiset released one element at a time,
// always one that no remaining element outranks. It is the frontier-exploration family's best-first
// frontier and the heap family's general concept, whose general implementation composes order, shape,
// storage and maintenance (ComposedHeap, DaryHeap). Its variations say what a queue is used to keep.
internal sealed record PriorityQueue : Concept
{
    public override string Title => "Priority queue";

    public override IReadOnlyList<ConceptFamily> Families => [ConceptFamily.FrontierExploration];

    // At most k elements are held, the lowest-ranked evicted on overflow, so the queue ends with the k best.
    public static Variation BoundedSelection { get; } = new()
    {
        Concept = typeof(PriorityQueue),
        Title = "Bounded selection",
        Change = "at most k elements are held, the lowest-ranked evicted on overflow, so the queue ends holding the k best",
    };

    // One head per sorted stream is held, and releasing a head pushes its successor, merging the streams.
    public static Variation MergedStreams { get; } = new()
    {
        Concept = typeof(PriorityQueue),
        Title = "Merged streams",
        Change = "one head per sorted stream is held, and releasing a head pushes its stream's next, so the streams merge in order",
    };

    // Each key is held once and its priority changed in place, so the queue never exceeds the key count.
    public static Variation KeyedPriorities { get; } = new()
    {
        Concept = typeof(PriorityQueue),
        Title = "Keyed priorities",
        Change = "each key is held once and its priority changed in place, so the queue never holds more than the key count",
    };

    // The current extreme is released repeatedly while newly eligible items are inserted, so each greedy step reads the best available.
    public static Variation GreedyExtraction { get; } = new()
    {
        Concept = typeof(PriorityQueue),
        Title = "Greedy extraction",
        Change = "the current extreme is released repeatedly while newly eligible items are inserted, so each greedy step reads the best available",
    };

    // Removed items stay in the queue marked stale and are discarded only when they reach the root,
    // so the visible extreme is the best live item without an arbitrary remove.
    public static Variation LazyRemoval { get; } = new()
    {
        Concept = typeof(PriorityQueue),
        Title = "Lazy removal",
        Change = "removed items stay in the queue marked stale and are discarded only when they reach the root, so the visible extreme is the best live item",
    };

    // Two queues of opposite order partition the elements around their middle, kept balanced in
    // size so the median is read from their roots.
    public static Variation TwoSidedBalance { get; } = new()
    {
        Concept = typeof(PriorityQueue),
        Title = "Two-sided balance",
        Change = "a max-queue of the lower half and a min-queue of the upper half are kept balanced in size, so the median sits between their roots",
    };

    // A released item is held out on cooldown and re-enters the queue once eligible, so each step
    // takes the best item currently available.
    public static Variation DelayedReentry { get; } = new()
    {
        Concept = typeof(PriorityQueue),
        Title = "Delayed re-entry",
        Change = "a released item is held out on cooldown and re-enters the queue once eligible, so each step takes the best item currently available",
    };

    // Priorities are small integer frequencies kept in one bucket per priority, so the extreme
    // bucket is read directly from the maintained maximum frequency.
    public static Variation BucketedPriorities { get; } = new()
    {
        Concept = typeof(PriorityQueue),
        Title = "Bucketed priorities",
        Change = "priorities are small integer frequencies kept in one bucket per priority, so the extreme priority is read from the maintained maximum frequency",
    };

    // The binary heap record (program S, S15): arity bound to two, the child and parent positions computed by
    // shifts, and the maintenance written for that shape. The heap-sift experiment is the evidence: it
    // measures the dedicated heap's sift against the general top-down walk over the same binary array.
    public static SpecializationRecord ToBinaryHeap { get; } = new(
        RelationshipEnd.Concept(typeof(PriorityQueue)),
        RelationshipEnd.Concept(typeof(DSAExperimentation.Learning.Concepts.BinaryHeap)),
        new SpecializationImplementations(
            [
                RelationshipEnd.LibraryType(typeof(ComposedHeap<,,,,>)),
                RelationshipEnd.LibraryType(typeof(DaryHeap<,,,>)),
            ],
            [
                RelationshipEnd.LibraryType(typeof(Relations.Graphs.Acyclic.Forests.Trees.Complete.Heaps.BinaryHeap<,,>)),
                RelationshipEnd.LibraryType(typeof(Heap<,>)),
            ]),
        typeof(HeapSiftBenchmarks),
        SpecializationKind.Representation);
}
