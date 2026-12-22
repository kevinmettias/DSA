using DSAExperimentation.Learning.Model;

namespace DSAExperimentation.Learning.Concepts;

// Binary search: halve a sorted interval by comparing the midpoint against the target.
internal sealed record BisectionSearch : Concept
{
    public override string Title => "Binary search";

    public override IReadOnlyList<ConceptFamily> Families => [ConceptFamily.OrderingAndSelection];

    public static Variation SortedBisectionProbe { get; } = new()
    {
        Concept = typeof(BisectionSearch),
        Title = "Sorted bisection probe",
        Change = "the midpoint of a narrowing sorted interval is compared against the target to halve the search range each step",
    };
}
