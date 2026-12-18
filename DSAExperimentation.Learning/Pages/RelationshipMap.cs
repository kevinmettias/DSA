using System.Text;

using DSAExperimentation.Learning.Model;

namespace DSAExperimentation.Learning.Pages;

// The concept graph as one page (ARCHITECTURE 21.4's relationship kinds, read as 21.7's comparative
// study): the concept pages state their edges one at a time, in their related sections; this states
// the whole graph once, every curated relationship whose two ends are concepts, grouped by the kind it
// says and linked at both ends. Library and Domain implementations and strategy reductions are left
// out - they end at a type or a method, not at a concept - and the relationship index holds them.
internal static class RelationshipMap
{
    private const string RelationshipsFolder = "Relationships";

    private const string ReadmeFileName = "README.md";

    internal const string LinkFromGeneratedRoot = "Relationships/README.md";

    // The link from a concept page, which sits under Concepts, to the graph beside that folder.
    internal const string LinkFromConcepts = $"../{LinkFromGeneratedRoot}";

    private const string UnstatesPhraseMessage = "A concept-to-concept relationship states the kind's phrase.";

    internal static string RelativePath =>
        Path.Combine(
            LearningConstants.LearningFolder,
            LearningConstants.GeneratedFolder,
            RelationshipsFolder,
            ReadmeFileName);

    internal static string Render()
    {
        var text = new StringBuilder();

        text.Append("# Concept relationships").Append(LearningConstants.LineFeed).Append(LearningConstants.LineFeed);
        GeneratedNote.Append(text, ConceptPages.RefreshCommand);
        text.Append("Every curated relationship whose two ends are concepts, grouped by the kind it states. Each")
            .Append(LearningConstants.LineFeed);
        text.Append("end links its page, and the source named beside an entry is where the claim is stated; a kind")
            .Append(LearningConstants.LineFeed);
        text.Append("with no edge is absent.").Append(LearningConstants.LineFeed);

        var edges = CuratedRelationships.All
            .Where(relationship => relationship.From.Kind == RelationshipEndKind.Concept
                && relationship.To.Kind == RelationshipEndKind.Concept)
            .OrderBy(relationship => relationship.Kind)
            .ThenBy(relationship => ConceptSet.InstanceOf(relationship.From.Type).Title, StringComparer.Ordinal)
            .ThenBy(relationship => ConceptSet.InstanceOf(relationship.To.Type).Title, StringComparer.Ordinal);

        foreach (var kind in Enum.GetValues<RelationshipKind>())
        {
            var group = edges.Where(edge => edge.Kind == kind).ToList();

            if (group.Count == 0)
            {
                continue;
            }

            text.Append(LearningConstants.LineFeed).Append("## ").Append(LabelOf(kind))
                .Append(LearningConstants.LineFeed).Append(LearningConstants.LineFeed);

            foreach (var edge in group)
            {
                AppendEdge(text, edge, kind);
            }
        }

        text.Append(LearningConstants.LineFeed).Append("The concept index: [the concept index](../README.md).")
            .Append(LearningConstants.LineFeed);

        return text.ToString();
    }

    private static string LabelOf(RelationshipKind kind) => kind switch
    {
        RelationshipKind.AlternativeTo => "Alternatives",
        RelationshipKind.EquivalentTo => "Equivalences",
        RelationshipKind.Represents => "Representations",
        RelationshipKind.ReducesTo => "Reductions",
        _ => kind.ToString(),
    };

    private static void AppendEdge(StringBuilder text, Relationship edge, RelationshipKind kind) =>
        text.Append("- [").Append(ConceptSet.InstanceOf(edge.From.Type).Title).Append("](")
            .Append(ConceptPages.LinkFromGenerated(edge.From.Type)).Append(") ")
            .Append(PhraseOf(kind)).Append(" [")
            .Append(ConceptSet.InstanceOf(edge.To.Type).Title).Append("](")
            .Append(ConceptPages.LinkFromGenerated(edge.To.Type)).Append(") — `")
            .Append(edge.Source).Append('`')
            .Append(edge.Variation is { } variation ? $" — variation: {variation.Title}" : string.Empty)
            .Append(LearningConstants.LineFeed);

    private static string PhraseOf(RelationshipKind kind) => kind switch
    {
        RelationshipKind.Refines => "refines",
        RelationshipKind.Composes => "composes",
        RelationshipKind.Represents => "represents",
        RelationshipKind.ReducesTo => "reduces to",
        RelationshipKind.Requires => "requires",
        RelationshipKind.AlternativeTo => "is an alternative to",
        RelationshipKind.EquivalentTo => "is equivalent to",
        _ => throw new InvalidOperationException(UnstatesPhraseMessage),
    };
}
