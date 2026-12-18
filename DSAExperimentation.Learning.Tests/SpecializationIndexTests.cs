using DSAExperimentation.Learning.Model;
using DSAExperimentation.Learning.Pages;

namespace DSAExperimentation.Learning.Tests;

// The specialization index (ARCHITECTURE 21.4, 21.7's specialization-study mode): one entry for every
// specialization record the concepts declare, the general concept and the specialized concept each
// linked to its page, and the evidence the record rests on named - no record listed by hand, and no
// record listed twice.
public sealed partial class SpecializationIndexTests
{
    [Fact]
    public void TheIndex_ListsEveryRecordOnceWithBothEndsLinked()
    {
        var content = SpecializationIndex.Render();
        var entries = content.Split('\n').Where(line => line.StartsWith("- ", StringComparison.Ordinal)).ToList();

        Assert.Equal(Records().Count, entries.Count);

        foreach (var record in Records())
        {
            Assert.Contains(
                entries,
                line => line.Contains($"../Concepts/{record.From.Type.Name}.md", StringComparison.Ordinal)
                    && line.Contains($"../Concepts/{record.To.Type.Name}.md", StringComparison.Ordinal)
                    && line.Contains(EvidenceName(record), StringComparison.Ordinal)
                    && line.Contains(SpecializationKindText.Of(record.Kind), StringComparison.Ordinal)
                    && line.Contains(record.FromImplementations[0].Identity, StringComparison.Ordinal)
                    && line.Contains(record.ToImplementations[0].Identity, StringComparison.Ordinal));
        }
    }

    [Fact]
    public void TheIndex_NamesTheEvidenceOfEveryRecord()
    {
        var content = SpecializationIndex.Render();

        foreach (var record in Records())
        {
            Assert.Contains($"evidence: `{EvidenceName(record)}`", content, StringComparison.Ordinal);
        }
    }

    private static string EvidenceName(SpecializationRecord record) =>
        record.Evidence.FullName ?? record.Evidence.Name;

    private static IReadOnlyList<SpecializationRecord> Records() =>
        [.. ConceptSet.TypesIn(typeof(Concept).Assembly).SelectMany(ConceptSet.SpecializationRecordsOf)];
}
