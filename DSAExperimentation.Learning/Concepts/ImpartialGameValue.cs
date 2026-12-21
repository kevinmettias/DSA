using DSAExperimentation.Learning.Model;

namespace DSAExperimentation.Learning.Concepts;

// The adversarial-search family's second specialization (ARCHITECTURE 21.4): an impartial game,
// where both players share their moves, values each position by a Grundy number - the minimum
// excludant of its moves' numbers - and the number says who wins under normal play. It refines
// AdversarialSearch with the impartial restriction and a different value: not the score the mover can
// force but a nimber, whose exclusive or across independent games decides their sum.
internal sealed record ImpartialGameValue : Concept
{
    public override string Title => "Impartial game value";

    public override IReadOnlyList<ConceptFamily> Families => [ConceptFamily.AdversarialSearch];

    // The Grundy number's zero test is the win/loss verdict: zero loses for the mover, non-zero wins.
    public static Variation GrundyZeroTest { get; } = new()
    {
        Concept = typeof(ImpartialGameValue),
        Title = "Grundy zero test",
        Change = "the mover wins exactly when the position's Grundy number is non-zero",
    };
}
