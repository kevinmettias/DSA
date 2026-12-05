using DSAExperimentation.Learning.Concepts;
using DSAExperimentation.Learning.Model;

namespace DSAExperimentation.Learning.Relationships;

// The adversarial-search family's curation (ARCHITECTURE 21.4): the two refinements, each fixing
// what the game and its value are - a finite graph valued backward, and an impartial game valued by
// nimbers. The sources are the engines that state each specialization.
internal static class AdversarialSearchRelationships
{
    private const string RetrogradeSource =
        "DSAExperimentation/Algorithms/GameSearch/RetrogradeAnalysis.cs";

    private const string GrundySource =
        "DSAExperimentation/Algorithms/GameSearch/SpragueGrundy.cs";

    internal static IReadOnlyList<Relationship> All { get; } =
    [
        Relationship.Refines(typeof(RetrogradeAnalysis), typeof(AdversarialSearch), RetrogradeSource),
        Relationship.Refines(typeof(ImpartialGameValue), typeof(AdversarialSearch), GrundySource),
    ];
}
