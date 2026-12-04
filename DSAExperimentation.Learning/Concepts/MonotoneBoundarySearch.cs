using DSAExperimentation.Learning.Model;

namespace DSAExperimentation.Learning.Concepts;

// The monotone boundary search (ARCHITECTURE 21.4): the leftmost position where a predicate that is
// false up to some point and true from there on flips. The ordered sequence it searches may be an
// array read in place, an implicit numeric range, or a feasibility test computed per candidate. Its
// strategies take one of four variations, which say what the search reads and what each probe costs.
internal sealed record MonotoneBoundarySearch : Concept
{
    public override string Title => "Monotone boundary search";

    public override IReadOnlyList<ConceptFamily> Families => [ConceptFamily.BoundaryMaintenance];

    // An array already sorted, searched in place: a probe reads an element.
    public static Variation ExplicitSortedSequence { get; } = new()
    {
        Concept = typeof(MonotoneBoundarySearch),
        Title = "Explicit sorted sequence",
        Change = "the ordered sequence is a sorted array read in place, so each probe reads an element",
    };

    // The integers of a range computed from the input: a probe computes its place rather than reads it.
    public static Variation ImplicitNumericRange { get; } = new()
    {
        Concept = typeof(MonotoneBoundarySearch),
        Title = "Implicit numeric range",
        Change = "the ordered sequence is a range of integers derived from the input, so each probe computes a candidate",
    };

    // A feasibility test whose verdict is monotone in the candidate: a probe runs that test.
    public static Variation ComputedFeasibility { get; } = new()
    {
        Concept = typeof(MonotoneBoundarySearch),
        Title = "Computed feasibility",
        Change = "the predicate is a feasibility test computed for each candidate, not a comparison against a stored element",
    };

    // A feasibility test that is itself an algorithm over the input, composed with the search.
    public static Variation ComposedFeasibility { get; } = new()
    {
        Concept = typeof(MonotoneBoundarySearch),
        Title = "Composed feasibility",
        Change = "the feasibility test is itself an algorithm over the input, composed with the search as a subroutine",
    };
}
