using DSAExperimentation.Learning.Model;

namespace DSAExperimentation.Learning.Concepts;

// Pair cancellation: one of the direct computations recorded beside the core concept families.
internal sealed record PairCancellation : Concept
{
    public override string Title => "Pair cancellation";

    public override IReadOnlyList<ConceptFamily> Families => [ConceptFamily.SequenceScanning];

    // A candidate held against a running balance is raised on a match and lowered on a
    // non-match; opposing pairs cancel, so a majority candidate beyond the survival threshold remains.
    public static Variation VoteCancellation { get; } = new()
    {
        Concept = typeof(PairCancellation),
        Title = "Pair cancellation",
        Change = "differing candidates cancel against a running balance, so a candidate appearing beyond the survival threshold is the one left standing",
    };
}
