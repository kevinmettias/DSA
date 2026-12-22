using DSAExperimentation.Learning.Model;

namespace DSAExperimentation.Learning.Concepts;

// Two-largest blocking-bound gain: one of the direct computations recorded beside the core concept families.
internal sealed record TwoLargestBoundGain : Concept
{
    public override string Title => "Two-largest blocking-bound gain";

    public override IReadOnlyList<ConceptFamily> Families => [ConceptFamily.SequenceScanning];

    // Sweeping a right endpoint maintains the two largest blocking left bounds seen so far;
    // valid subarrays are counted against the maximum and the gain from removing its owner
    // accumulates as max minus second-max.
    public static Variation TwoLargestBound { get; } = new()
    {
        Concept = typeof(TwoLargestBoundGain),
        Title = "Two-largest bound gain",
        Change = "a right-endpoint sweep keeps the two largest blocking left bounds, counting valid subarrays against the maximum and removal gain against max minus second-max",
    };
}
