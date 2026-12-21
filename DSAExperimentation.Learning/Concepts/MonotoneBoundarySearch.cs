using DSAExperimentation.Benchmarks.ProblemSolutions;
using DSAExperimentation.Learning.Model;
using DSAExperimentation.Algorithms.Sequences.Searching;

namespace DSAExperimentation.Learning.Concepts;

// The monotone boundary search (ARCHITECTURE 21.4): the leftmost position where a predicate that is
// false up to some point and true from there on flips. The ordered sequence it searches may be an
// array read in place, an implicit numeric range, or a feasibility test computed per candidate. Its
// strategies take one of four variations, which say what the search reads and what each probe costs.
internal sealed record MonotoneBoundarySearch : Concept
{
    public override string Title => "Monotone boundary search";

    public override IReadOnlyList<ConceptFamily> Families => [ConceptFamily.BoundaryMaintenance];

    // The first monotone record (P1.4-W2): first-true over a monotone predicate specializes to a lower
    // bound over a sorted array once the sequence is stored and sorted and the predicate becomes one
    // comparison. SearchInsertPositionBenchmarks compares the hand-written first-true against
    // BinarySearch.LowerBound on the same question.
    public static SpecializationRecord ToLowerBoundSearch { get; } = new(
        RelationshipEnd.Concept(typeof(MonotoneBoundarySearch)),
        RelationshipEnd.Concept(typeof(LowerBoundSearch)),
        new SpecializationImplementations(
            [RelationshipEnd.LibraryType(typeof(MonotonePredicateSearch))],
            [RelationshipEnd.LibraryType(typeof(BinarySearch))]),
        typeof(SearchInsertPositionBenchmarks),
        SpecializationKind.Refinement);

    // The second monotone record (P1.4-W2): first-true over a monotone predicate specializes to an
    // answer search over an integer range with a computed feasibility test, which drops the stored
    // sequence and keeps only the interval and the rule. KokoEatingBananasBenchmarks compares the
    // hand-written bisection against MonotonePredicateSearch.FirstTrue on that rule.
    public static SpecializationRecord ToAnswerSearch { get; } = new(
        RelationshipEnd.Concept(typeof(MonotoneBoundarySearch)),
        RelationshipEnd.Concept(typeof(AnswerSearch)),
        new SpecializationImplementations(
            [RelationshipEnd.LibraryType(typeof(BinarySearch))],
            [RelationshipEnd.LibraryType(typeof(MonotonePredicateSearch))]),
        typeof(KokoEatingBananasBenchmarks),
        SpecializationKind.Refinement);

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

    // The domain is an array whose adjacent comparison turns from rising to falling once at the
    // peak, so each probe compares a cell with its right neighbour.
    public static Variation UnimodalSlope { get; } = new()
    {
        Concept = typeof(MonotoneBoundarySearch),
        Title = "Unimodal slope",
        Change = "the array rises then falls once, so a midpoint comparison with its right neighbour says which side holds the peak",
    };

    // A matrix or function monotone in both coordinates is searched from a corner by advancing
    // the coordinate whose comparison eliminates a whole row or column at each probe.
    public static Variation MonotoneMatrixStaircase { get; } = new()
    {
        Concept = typeof(MonotoneBoundarySearch),
        Title = "Monotone matrix staircase",
        Change = "a grid or function monotone in both coordinates is probed from a corner, stepping along whichever axis eliminates a row or column",
    };
}
