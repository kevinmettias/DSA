namespace DSAExperimentation.Learning.Model;

// One strategy of a problem and the concepts it applies, read from the curated reductions from the
// strategy's end (ARCHITECTURE 21.4): the problem index's direction, where a problem's page lists the
// structures under it instead of a concept's page listing the problems that use it. The strategy's
// roles, verdicts, required concepts and domain are the same model the concept pages carry.
internal sealed record ProblemConcept(Type Type, string Title, string Variation);

internal sealed record ProblemReduction(
    string Method,
    StrategyApplication Strategy,
    IReadOnlyList<ProblemConcept> Concepts);

// The problem-centric half of the bidirectional index (ARCHITECTURE 21.4): for one solution type,
// every strategy it declares and every curated reduction that strategy names, discovered from the
// relationships rather than listed by hand.
internal static class ProblemReductions
{
    internal static IReadOnlyList<ProblemReduction> Of(Type solutionType) =>
        [.. StrategySet.NamesIn(solutionType)
            .OrderBy(method => method, StringComparer.Ordinal)
            .Select(method => new ProblemReduction(
                method,
                ConceptApplications.StrategyOf(solutionType, method),
                ReductionsOf(solutionType, method)))];

    private static IReadOnlyList<ProblemConcept> ReductionsOf(Type solutionType, string method)
    {
        var reductions = new List<ProblemConcept>();

        foreach (var relationship in CuratedRelationships.All)
        {
            var reducesThisStrategyToAConcept = relationship.Kind == RelationshipKind.ReducesTo
                && relationship.From.Kind == RelationshipEndKind.Strategy
                && relationship.From.Type == solutionType
                && relationship.From.Member == method
                && relationship.To.Kind == RelationshipEndKind.Concept;

            if (reducesThisStrategyToAConcept && relationship.Variation is { } variation)
            {
                reductions.Add(new ProblemConcept(
                    relationship.To.Type,
                    ConceptSet.InstanceOf(relationship.To.Type).Title,
                    variation.Title));
            }
        }

        return
        [
            .. reductions
                .Distinct()
                .OrderBy(reduction => reduction.Title, StringComparer.Ordinal)
                .ThenBy(reduction => reduction.Variation, StringComparer.Ordinal),
        ];
    }
}
