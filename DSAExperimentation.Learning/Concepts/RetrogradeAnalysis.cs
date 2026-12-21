using DSAExperimentation.Learning.Model;

namespace DSAExperimentation.Learning.Concepts;

// The adversarial-search family's first specialization (ARCHITECTURE 21.4): a finite game graph
// whose every position is valued once, backward from the positions the rules decide - a win when a
// move reaches a position the opponent loses, a loss when every move does, a draw for whatever the
// saturation never decides. It refines AdversarialSearch: it adds the finite graph guarantee and
// the full table, pays one visit per position and move, and is free of the cycle the forward
// recursion cannot survive.
internal sealed record RetrogradeAnalysis : Concept
{
    public override string Title => "Retrograde analysis";

    public override IReadOnlyList<ConceptFamily> Families => [ConceptFamily.AdversarialSearch];

    // The solved game reports each position's outcome and best-play length before play begins,
    // classifying cycles that never resolve as draws.
    public static Variation SolvedGameOutcome { get; } = new()
    {
        Concept = typeof(RetrogradeAnalysis),
        Title = "Solved game outcome",
        Change = "every position is valued backward from the terminal rules, classifying unresolved cycles as draws",
    };
}
