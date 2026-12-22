using DSAExperimentation.Learning.Model;

namespace DSAExperimentation.Learning.Concepts;

// Sorted greedy selection: one of the direct computations recorded beside the core concept families.
internal sealed record SortedGreedySelection : Concept
{
    public override string Title => "Sorted greedy selection";

    public override IReadOnlyList<ConceptFamily> Families => [ConceptFamily.OrderingAndSelection];

    // Arriving candidates accumulate into a running capacity pool, and each candidate is accepted
    // when its required weight fits the pool, spending that weight and carrying the rest forward.
    public static Variation BudgetedGreedySelection { get; } = new()
    {
        Concept = typeof(SortedGreedySelection),
        Title = "Budgeted greedy selection",
        Change = "candidates accumulate into a running capacity pool and each is accepted when its cost fits, spending that cost and carrying the surplus forward",
    };

    // Sorting intervals by right endpoint and greedily accepting the earliest-ending compatible
    // interval leaves the widest room for later intervals or stabbing points.
    public static Variation IntervalEndGreedy { get; } = new()
    {
        Concept = typeof(SortedGreedySelection),
        Title = "Interval-end greedy",
        Change = "intervals are sorted by right endpoint and each earliest-ending compatible interval is kept or stabbed, leaving maximum room for later intervals",
    };

    // Each candidate carries the cost difference between two options; sorting by that
    // difference and taking the required quota picks the globally cheapest assignment.
    public static Variation SortedDifferenceGreedy { get; } = new()
    {
        Concept = typeof(SortedGreedySelection),
        Title = "Sorted difference greedy",
        Change = "candidates are sorted by the extra cost of one option over the other, and the required quota goes to the most favorable differences",
    };

    // Both sides are sorted and a two-pointer greedy pairs the next compatible extremes,
    // whether matching demands to supplies, seating ranks, or pairing heaviest with lightest.
    public static Variation SortedPairingGreedy { get; } = new()
    {
        Concept = typeof(SortedGreedySelection),
        Title = "Sorted pairing greedy",
        Change = "both sides are sorted and a two-pointer greedy pairs the next compatible extreme, leaving no crossing pair that could improve the objective",
    };

    // Sorting values ascending and reading every stride-th candidate from a fixed offset selects
    // the optimal subset without comparing competing assignments.
    public static Variation SortedStrideSelection { get; } = new()
    {
        Concept = typeof(SortedGreedySelection),
        Title = "Sorted stride selection",
        Change = "values are sorted ascending and every stride-th entry from a fixed offset is selected, because the exchange argument pins the winning indices",
    };
}
