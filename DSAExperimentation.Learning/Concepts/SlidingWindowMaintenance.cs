using DSAExperimentation.Learning.Model;

namespace DSAExperimentation.Learning.Concepts;

// The boundary-maintenance family's window concept (ARCHITECTURE 21.4, the review's boundary
// maintenance table): one sequence swept with two edges, the left one advanced only when the window's
// condition forces it, and the window the sweep settles on answering the question - the longest, the
// shortest, or the count. The library states the three sweeps as SlidingWindowSearch over a caller's
// mutable window state; each sweep's monotonicity law - which change preserves feasibility - is the
// variation's own.
internal sealed record SlidingWindowMaintenance : Concept
{
    public override string Title => "Sliding-window maintenance";

    public override IReadOnlyList<ConceptFamily> Families => [ConceptFamily.BoundaryMaintenance];

    // The right edge always advances, the left advances while the window is infeasible, and the
    // longest feasible window seen wins; needs shrinking to preserve feasibility.
    public static Variation LongestWindow { get; } = new()
    {
        Concept = typeof(SlidingWindowMaintenance),
        Title = "Longest window",
        Change = "the left edge advances while the window is infeasible, and the longest feasible window seen wins",
    };

    // The right edge always advances, the left advances while the window is feasible, and the shortest
    // feasible window seen wins; needs growing to preserve feasibility - the opposite law.
    public static Variation ShortestWindow { get; } = new()
    {
        Concept = typeof(SlidingWindowMaintenance),
        Title = "Shortest window",
        Change = "the left edge advances while the window is feasible, and the shortest feasible window seen wins",
    };

    // The longest window's loop, adding the run of feasible lefts at each right: every feasible window
    // counted once, under the same shrinking-preserves law.
    public static Variation CountingWindows { get; } = new()
    {
        Concept = typeof(SlidingWindowMaintenance),
        Title = "Counting windows",
        Change = "each right adds the run of feasible lefts before it, counting every feasible window once",
    };

    // The window's length is fixed in advance: each step admits the entering element, reads the
    // window's condition, and evicts the element leaving at the same edge distance.
    public static Variation FixedSizeWindow { get; } = new()
    {
        Concept = typeof(SlidingWindowMaintenance),
        Title = "Fixed-size window",
        Change = "the window's length is fixed in advance, so each step admits one element and evicts the one a window-length behind",
    };

    // For each start position the right edge expands while maintaining the window's state from
    // scratch, recording the best qualifying window or accumulating each window's contribution.
    public static Variation RepeatedStartExpansion { get; } = new()
    {
        Concept = typeof(SlidingWindowMaintenance),
        Title = "Repeated start expansion",
        Change = "for every start position the right edge expands from scratch while maintaining the window state, recording the best window or summing contributions",
    };

    // Each value's most recent index is remembered, so a repeat within the allowed index
    // distance satisfies the window condition without storing older occurrences.
    public static Variation LastOccurrenceDistance { get; } = new()
    {
        Concept = typeof(SlidingWindowMaintenance),
        Title = "Last-occurrence distance",
        Change = "only the most recent index of each value is stored, so a repeat within the allowed index distance establishes the window condition",
    };

    // A segment grows one character at a time; when the accumulated segment has never been
    // seen as a completed segment before, it closes and the next segment starts fresh.
    public static Variation SeenSegmentReset { get; } = new()
    {
        Concept = typeof(SlidingWindowMaintenance),
        Title = "Seen-segment reset",
        Change = "a segment extends character by character until its text has never appeared as a completed segment, then records it and resets the current segment",
    };
}
