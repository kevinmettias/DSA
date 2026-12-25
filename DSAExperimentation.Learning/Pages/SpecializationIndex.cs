using System.Text;

using DSAExperimentation.Learning.Model;

namespace DSAExperimentation.Learning.Pages;

// The specialization-study view (ARCHITECTURE 21.4 and 21.7's third mode): every specialization record
// the concepts declare, each as the general concept, the concept it specializes to and the evidence
// the record rests on, both ends linked to their pages. The eight aspects a record carries are prose
// in the specialized concept's document, under the heading the record's ends pair, so this page
// states the set of records and leaves their explanation where the mode says it lives.
internal static class SpecializationIndex
{
    private const string SpecializationsFolder = "Specializations";

    private const string ReadmeFileName = "README.md";

    internal const string LinkFromGeneratedRoot = "Specializations/README.md";

    internal static string RelativePath =>
        Path.Combine(
            LearningConstants.LearningFolder,
            LearningConstants.GeneratedFolder,
            SpecializationsFolder,
            ReadmeFileName);

    internal static string Render()
    {
        var text = new StringBuilder();

        text.Append("# Specialization records").Append(LearningConstants.LineFeed).Append(LearningConstants.LineFeed);
        GeneratedNote.Append(text, ConceptPages.RefreshCommand);
        text.Append("Every specialization record the concepts declare: the general concept, the concept it")
            .Append(LearningConstants.LineFeed);
        text.Append("leads to, the kind of relationship between them, and the evidence the record rests on.")
            .Append(LearningConstants.LineFeed);
        text.Append("The record's eleven aspects are prose under its heading on the specialized concept's page.")
            .Append(LearningConstants.LineFeed).Append(LearningConstants.LineFeed);

        foreach (var record in Records())
        {
            AppendRecord(text, record);
        }

        text.Append(LearningConstants.LineFeed).Append("The representation-by-algorithm matrices: [the specialization matrices](Matrices.md).")
            .Append(LearningConstants.LineFeed);
        text.Append("Measurement conditions, declared experiments and architecture observations: [measurement evidence](../Evidence/README.md).")
            .Append(LearningConstants.LineFeed);
        text.Append(LearningConstants.LineFeed).Append("The concept index: [the concept index](../README.md).")
            .Append(LearningConstants.LineFeed);

        return text.ToString();
    }

    internal static IReadOnlyList<SpecializationRecord> Records() =>
        [.. ConceptSet.TypesIn(typeof(Concept).Assembly)
            .SelectMany(ConceptSet.SpecializationRecordsOf)
            .OrderBy(record => TitleOf(record.From.Type), StringComparer.Ordinal)
            .ThenBy(record => TitleOf(record.To.Type), StringComparer.Ordinal)];

    // One line per record: the two concepts linked, the implementations each side names, and the
    // evidence the record rests on, so the index states what the specialization actually pairs.
    private static void AppendRecord(StringBuilder text, SpecializationRecord record) =>
        text.Append("- [").Append(TitleOf(record.From.Type)).Append("](")
            .Append(ConceptPages.LinkFromGenerated(record.From.Type)).Append(") to [")
            .Append(TitleOf(record.To.Type)).Append("](")
            .Append(ConceptPages.LinkFromGenerated(record.To.Type)).Append(") — ")
            .Append(SpecializationKindText.Of(record.Kind)).Append(" — ")
            .Append(IdentitiesOf(record.FromImplementations)).Append(" to ")
            .Append(IdentitiesOf(record.ToImplementations)).Append("; evidence: `")
            .Append(record.Evidence.FullName).Append('`').Append(LearningConstants.LineFeed);

    private static string IdentitiesOf(IReadOnlyList<RelationshipEnd> implementations) =>
        string.Join(", ", implementations.Select(end => $"`{end.Identity}`"));

    private static string TitleOf(Type conceptType) => ConceptSet.InstanceOf(conceptType).Title;
}
