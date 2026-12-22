using DSAExperimentation.Learning.Model;

namespace DSAExperimentation.Learning.Concepts;

// Sorted two-pointer convergence: one of the direct computations recorded beside the core concept families.
internal sealed record SortedTwoPointer : Concept
{
    public override string Title => "Sorted two-pointer convergence";

    public override IReadOnlyList<ConceptFamily> Families => [ConceptFamily.SequenceScanning];

    // With the array sorted and one element fixed, left and right pointers converge inward:
    // a sum below target moves left forward and a sum above target moves right backward.
    public static Variation SortedTwoPointerConvergence { get; } = new()
    {
        Concept = typeof(SortedTwoPointer),
        Title = "Sorted two-pointer convergence",
        Change = "after sorting and fixing one index, a left and right pointer converge inward by comparing the pair sum against the target",
    };
}
