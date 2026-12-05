using DSAExperimentation.Learning.Model;

namespace DSAExperimentation.Learning.Concepts;

// The adversarial-search family's first specialization (ARCHITECTURE 21.4): a finite game graph
// whose every position is valued once, backward from the positions the rules decide - a win when a
// move reaches a position the opponent loses, a loss when every move does, a draw for whatever the
// saturation never decides. It refines AdversarialSearch: it adds the finite graph guarantee and
// the full table, pays one visit per position and move, and is free of the cycle the forward
// recursion cannot survive. It declares no variations.
internal sealed record RetrogradeAnalysis : Concept
{
    public override string Title => "Retrograde analysis";

    public override IReadOnlyList<ConceptFamily> Families => [ConceptFamily.AdversarialSearch];
}
