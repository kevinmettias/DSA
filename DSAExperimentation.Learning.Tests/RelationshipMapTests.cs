using DSAExperimentation.Learning.Model;
using DSAExperimentation.Learning.Pages;

namespace DSAExperimentation.Learning.Tests;

// The concept graph page (ARCHITECTURE 21.4, read as 21.7's comparative study): one entry for every
// curated relationship whose two ends are concepts, both ends linked and the source named, and no
// entry for a relationship that ends at a library type, a Domain model or a strategy. The committed
// file's freshness is the concept pages’ freshness, which regenerates this page with them.
public sealed partial class RelationshipMapTests
{
    [Fact]
    public void TheMap_LinksBothEndsOfEveryConceptToConceptRelationship()
    {
        var lines = RelationshipMap.Render().Split('\n');

        foreach (var relationship in ConceptPairs())
        {
            var from = $"../Concepts/{relationship.From.Type.Name}.md";
            var to = $"../Concepts/{relationship.To.Type.Name}.md";
            var source = $"`{relationship.Source}`";

            Assert.Contains(
                lines,
                line => line.StartsWith("- ", StringComparison.Ordinal)
                    && line.Contains(from, StringComparison.Ordinal)
                    && line.Contains(to, StringComparison.Ordinal)
                    && line.Contains(source, StringComparison.Ordinal));
        }
    }

    [Fact]
    public void TheMap_HoldsOneEntryPerConceptPair_AndNothingElse()
    {
        var entries = RelationshipMap.Render().Split('\n')
            .Count(line => line.StartsWith("- ", StringComparison.Ordinal));

        Assert.Equal(ConceptPairs().Count, entries);
    }

    [Fact]
    public void TheMap_StatesEachKindThatHasAnEdge()
    {
        var content = RelationshipMap.Render();

        Assert.Contains("## Refines", content, StringComparison.Ordinal);
        Assert.Contains("## Composes", content, StringComparison.Ordinal);
        Assert.Contains("## Requires", content, StringComparison.Ordinal);
        Assert.Contains("## Alternatives", content, StringComparison.Ordinal);
        Assert.Contains("## Representations", content, StringComparison.Ordinal);
        Assert.Contains("## Reductions", content, StringComparison.Ordinal);
        Assert.DoesNotContain("## Equivalences", content, StringComparison.Ordinal);
    }

    private static IReadOnlyList<Relationship> ConceptPairs() =>
        [.. CuratedRelationships.All.Where(relationship =>
            relationship.From.Kind == RelationshipEndKind.Concept && relationship.To.Kind == RelationshipEndKind.Concept)];
}
