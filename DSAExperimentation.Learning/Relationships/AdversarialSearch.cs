using DSAExperimentation.Learning.Concepts;
using DSAExperimentation.Learning.Model;

namespace DSAExperimentation.Learning.Relationships;

// The adversarial-search family's curation (ARCHITECTURE 21.4): the two refinements, each fixing
// what the game and its value are - a finite graph valued backward, and an impartial game valued by
// nimbers - and the composition the forward search rests on: Negamax runs its recursion through the
// memoized recurrence, so the family's general concept composes state-space optimization's.
internal static class AdversarialSearchRelationships
{
    private const string RetrogradeSource =
        "DSAExperimentation/Algorithms/Search/GameSearch/RetrogradeAnalysis.cs";

    private const string GrundySource =
        "DSAExperimentation/Algorithms/Search/GameSearch/SpragueGrundy.cs";

    private const string NegamaxSource =
        "DSAExperimentation/Algorithms/Search/GameSearch/Negamax.cs";

    internal static IReadOnlyList<Relationship> All { get; } =
    [
        Relationship.Refines(typeof(RetrogradeAnalysis), typeof(AdversarialSearch), RetrogradeSource),
        Relationship.Refines(typeof(ImpartialGameValue), typeof(AdversarialSearch), GrundySource),
        Relationship.Composes(typeof(AdversarialSearch), typeof(MemoizedRecurrence), NegamaxSource),
    ];
}
