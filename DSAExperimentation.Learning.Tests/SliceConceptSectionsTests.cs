using DSAExperimentation.Learning.Model;

namespace DSAExperimentation.Learning.Tests;

// P1.5-W2: the five slice concepts (P1.3) carry all twelve authored sections of ARCHITECTURE 21.4 in
// their Markdown, so no page of a slice concept renders "not written yet". The slice's concepts are
// derived from the curated relationships - the concepts the slice problems' strategies reduce to,
// together with the concepts those refine - never listed here, so a family added later is held to the
// same rule.
public sealed partial class SliceConceptSectionsTests
{
    [Fact]
    public void SliceConcepts_AreTheReductionTargetsAndWhatTheyRefine() =>
        Assert.Equal(
            [
                "Adversarial search",
                "Answer search over an integer range",
                "Backtracking search",
                "Binary-tree fold",
                "Binary search",
                "Bounded integer arithmetic",
                "Candidate dominance",
                "Character-sequence scanning",
                "Comparison sorting",
                "DAG fold",
                "Exact cover search",
                "Frontier exploration",
                "Geometric computation",
                "Graph fold",
                "Grid traversal",
                "Hash-backed lookup",
                "Impartial game value",
                "Linear sequence scan",
                "Linked-list traversal",
                "Lower bound over a sorted array",
                "Memoized recurrence",
                "Monotone boundary search",
                "Strongly connected components",
                "Ordered set",
                "Pair cancellation",
                "Equivalence partition",
                "Running prefix accumulation",
                "Prefix difference",
                "Prefix key index",
                "Priority queue",
                "Randomized sampling",
                "Range aggregation",
                "Connected components",
                "Retrograde analysis",
                "Shortest-path relaxation",
                "Sliding-window maintenance",
                "Sorted greedy selection",
                "Sorted two-pointer convergence",
                "Stack collision resolution",
                "State-machine simulation",
                "Stateful data-structure operations",
                "Suffix-extremum greedy cutting",
                "Suffix text index",
                "Tree fold",
                "Tree path traversal",
                "Two-largest blocking-bound gain",
            ],
            SliceConcepts().Select(conceptType => ConceptSet.InstanceOf(conceptType).Title).ToList());

    [Fact]
    public void EverySliceConcept_CarriesAllTwelveAuthoredSections()
    {
        var findings = SliceConcepts().SelectMany(conceptType => MissingSectionsOf(conceptType)).ToList();
        var report = string.Join(Environment.NewLine, findings);

        Assert.True(findings.Count == 0, report);
    }

    private static IReadOnlyList<string> MissingSectionsOf(Type conceptType)
    {
        var document = File.ReadAllText(ConceptDocuments.PathOf(conceptType, LearningConceptsFolder()));

        return
        [
            .. ConceptSections.BodiesOf(document)
                .Where(section => section.Body is null)
                .Select(section => $"{conceptType.Name} lacks the '{section.Title}' section."),
        ];
    }

    // The reduction targets are the concepts a slice problem's strategy reduces to; the refinements
    // then pull in the more general concepts those targets specialize, which are the slice's other
    // tiers. Both edges are read from the curated relationships, so the set is a view of the code.
    private static IReadOnlyList<Type> SliceConcepts()
    {
        var concepts = CuratedRelationships.All
            .Where(relationship => relationship.Kind == RelationshipKind.ReducesTo
                && relationship.From.Kind == RelationshipEndKind.Strategy
                && relationship.To.Kind == RelationshipEndKind.Concept)
            .Select(relationship => relationship.To.Type)
            .ToHashSet();
        var refinements = CuratedRelationships.All
            .Where(relationship => relationship.Kind == RelationshipKind.Refines
                && relationship.From.Kind == RelationshipEndKind.Concept
                && relationship.To.Kind == RelationshipEndKind.Concept)
            .Select(relationship => (From: relationship.From.Type, To: relationship.To.Type))
            .ToList();
        var grew = true;

        while (grew)
        {
            grew = false;

            foreach (var (from, to) in refinements)
            {
                grew |= concepts.Contains(from) && concepts.Add(to);
                grew |= concepts.Contains(to) && concepts.Add(from);
            }
        }

        return [.. concepts.OrderBy(conceptType => conceptType.FullName, StringComparer.Ordinal)];
    }

    private static string LearningConceptsFolder() =>
        Path.Combine(TestRepository.FolderOf("DSAExperimentation.Learning"), "Concepts");
}
