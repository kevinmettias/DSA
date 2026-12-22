using DSAExperimentation.Learning.Model;

namespace DSAExperimentation.Learning.Concepts;

// Linked-list traversal: one of the direct computations recorded beside the core concept families. A
// linked configuration is a rooted functional graph: its forward link is a unary partial successor
// relation stated by ITrySuccessor, and LinkedNode<,> is the sequence identity; the linked topology
// witnesses stay in Sequences/Linked beside the node they read.
internal sealed record LinkedListTraversal : Concept
{
    public override string Title => "Linked-list traversal";

    public override IReadOnlyList<ConceptFamily> Families => [ConceptFamily.StructuredDataManipulation];

    public static Variation AdjacentNodeSplice { get; } = new()
    {
        Concept = typeof(LinkedListTraversal),
        Title = "Adjacent node splice",
        Change = "a walk over adjacent node pairs splices a computed node between them while preserving the original chain",
    };

    // Two pointers advance at different speeds so the slower one lands on the list's
    // midpoint when the faster one reaches the end.
    public static Variation FastSlowMidpoint { get; } = new()
    {
        Concept = typeof(LinkedListTraversal),
        Title = "Fast-slow midpoint",
        Change = "a fast pointer advances two steps for each slow pointer step, leaving the slow pointer at the midpoint when the fast one finishes",
    };

    // Two pointers separated by a fixed count advance together; when the lead reaches the
    // end, the trail points at the target index counted from the end.
    public static Variation GapWindowPointers { get; } = new()
    {
        Concept = typeof(LinkedListTraversal),
        Title = "Gap-window pointers",
        Change = "two pointers separated by a fixed gap advance together, so when the leader reaches the end the trailer marks the indexed-from-end node",
    };

    public static Variation InterleavedRandomClone { get; } = new()
    {
        Concept = typeof(LinkedListTraversal),
        Title = "Interleaved random-pointer clone",
        Change = "each original node is cloned into a map or interleaved after its source so next and random references can be rewired in one pass",
    };

    public static Variation LengthAlignedWalk { get; } = new()
    {
        Concept = typeof(LinkedListTraversal),
        Title = "Length-aligned walk",
        Change = "list lengths are aligned by advancing the longer head, then two pointers advance in lockstep until they meet",
    };

    public static Variation LocalExtremumIndexScan { get; } = new()
    {
        Concept = typeof(LinkedListTraversal),
        Title = "Local-extremum index scan",
        Change = "a single list walk compares each node with its neighbours, recording positions of local extrema and the gap between consecutive ones",
    };

    // Two pointers close inward comparing mirrored characters; a mismatch rejects the string
    // or, with one skip allowed, retries after skipping either pointer.
    public static Variation MirrorPointerScan { get; } = new()
    {
        Concept = typeof(LinkedListTraversal),
        Title = "Mirror-pointer scan",
        Change = "two pointers close inward comparing mirrored characters, optionally retrying after skipping one side at the first mismatch",
    };

    public static Variation PairedEndSumScan { get; } = new()
    {
        Concept = typeof(LinkedListTraversal),
        Title = "Paired-end sum scan",
        Change = "the list is materialized or drained from both ends so mirror positions are paired and their twin sums maximized",
    };

    // A length pass fixes the base part size and remainder, then a pointer walk cuts the list
    // at computed boundaries so leading parts carry one extra node.
    public static Variation PointerChunkSplit { get; } = new()
    {
        Concept = typeof(LinkedListTraversal),
        Title = "Pointer chunk split",
        Change = "a length pass derives part sizes and a pointer walk cuts the list at computed boundaries, giving leading parts the remainder nodes",
    };

    // A single pointer walk relinks references around removed nodes (or copies a successor's
    // value before bypassing it) without allocating replacement nodes.
    public static Variation PointerRelinkCompaction { get; } = new()
    {
        Concept = typeof(LinkedListTraversal),
        Title = "Pointer relink compaction",
        Change = "a single pointer walk relinks references around removed nodes, or copies a successor's value before bypassing it, without reallocating nodes",
    };

    // Walking a linked list rewires each node's next pointer to its predecessor (or to the
    // group's new predecessor), reversing one or more segments in place without reallocating.
    public static Variation PointerReversal { get; } = new()
    {
        Concept = typeof(LinkedListTraversal),
        Title = "Pointer reversal",
        Change = "a linked-list walk rewires each node's next pointer toward its predecessor or group head, reversing segments in place",
    };

    // A length walk finds the rotation cut, then two pointer rewires make the tail cyclic
    // and break the link at the new tail.
    public static Variation PointerRingRotation { get; } = new()
    {
        Concept = typeof(LinkedListTraversal),
        Title = "Pointer ring rotation",
        Change = "the tail links back to the head to form a ring and the new tail's link is broken at the rotation cut",
    };

    // Nodes are threaded onto separate chains by a predicate while preserving within-group
    // order, and the chains are concatenated at the end.
    public static Variation PointerStableGrouping { get; } = new()
    {
        Concept = typeof(LinkedListTraversal),
        Title = "Pointer stable grouping",
        Change = "a single walk threads nodes onto separate links by predicate and concatenates the chains, preserving relative order inside each group",
    };

    public static Variation SegmentSumRelink { get; } = new()
    {
        Concept = typeof(LinkedListTraversal),
        Title = "Segment sum relink",
        Change = "a pointer walk sums each run between delimiter nodes and relinks a single summed node in its place",
    };

    // Two sorted inputs are merged by repeatedly taking the smaller head into the output
    // until one input is exhausted and the remainder is spliced on.
    public static Variation SortedMergeSelection { get; } = new()
    {
        Concept = typeof(LinkedListTraversal),
        Title = "Sorted merge selection",
        Change = "two sorted inputs are consumed in order by repeatedly selecting the smaller head for the output and splicing the remaining tail",
    };

    // Each incoming node is inserted into a growing sorted chain by walking pointers to its
    // sorted position and splicing it after the predecessor.
    public static Variation SortedPointerInsertion { get; } = new()
    {
        Concept = typeof(LinkedListTraversal),
        Title = "Sorted pointer insertion",
        Change = "each incoming node is walked along a growing sorted chain to its insertion point and spliced after its predecessor",
    };

    // A midpoint split, in-place reversal of the second half, and pairwise interleaving
    // rewires one list into its alternating end-to-middle order.
    public static Variation SplitReverseInterleave { get; } = new()
    {
        Concept = typeof(LinkedListTraversal),
        Title = "Split-reverse-interleave",
        Change = "the list splits at its midpoint, the second half is reversed in place, and the two halves interleave node by node",
    };
}
