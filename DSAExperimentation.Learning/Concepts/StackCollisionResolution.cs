using DSAExperimentation.Learning.Model;

namespace DSAExperimentation.Learning.Concepts;

// Stack collision resolution: one of the direct computations recorded beside the core concept families.
internal sealed record StackCollisionResolution : Concept
{
    public override string Title => "Stack collision resolution";

    public override IReadOnlyList<ConceptFamily> Families => [ConceptFamily.SequenceScanning];

    // A stack holds surviving movers; an incoming opposing mover pops every smaller resident
    // until it is destroyed, both annihilate equally, or it survives on top.
    public static Variation StackCollision { get; } = new()
    {
        Concept = typeof(StackCollisionResolution),
        Title = "Stack collision resolution",
        Change = "a stack holds surviving movers, and an incoming opposing mover pops every smaller resident until it is stopped, annihilated equally, or survives on top",
    };
}
