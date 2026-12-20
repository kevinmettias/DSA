using DSAExperimentation.Learning.Model;
using DSAExperimentation.Learning.Tests.Concepts;

namespace DSAExperimentation.Learning.Tests;

// The authored-Markdown rule (ARCHITECTURE 21.4): a concept's prose lives in <Name>.md beside its
// class. The probe concept's file is what the proof deletes; the learning project's own concepts,
// which P1.3 and P1.4-W2 added, are checked too.
public sealed partial class ConceptDocumentsTests
{
    private static string ProbeConceptsFolder() => Path.Combine(TestRepository.FolderOf("DSAExperimentation.Learning.Tests"), "Concepts");

    [Fact]
    public void PathOf_IsTheTypeNameWithTheMarkdownExtension()
    {
        var expected = Path.Combine("concepts", "ProbeConcept.md");
        var actual = ConceptDocuments.PathOf(typeof(ProbeConcept), "concepts");

        Assert.Equal(expected, actual);
    }

    [Fact]
    public void WithoutDocument_AConceptWithNoMarkdownBesideIt_IsReported()
    {
        var absent = Path.Combine(ProbeConceptsFolder(), "absent");
        var missing = ConceptDocuments.WithoutDocument([typeof(ProbeConcept)], absent);

        Assert.Equal([typeof(ProbeConcept)], missing);
    }

    [Fact]
    public void WithoutDocument_AConceptWithItsMarkdown_IsNotReported()
    {
        var missing = ConceptDocuments.WithoutDocument([typeof(ProbeConcept)], ProbeConceptsFolder());

        Assert.Empty(missing);
    }

    [Fact]
    public void EveryConceptUnderTest_HasAuthoredMarkdownBesideIt()
    {
        var missing = ConceptDocuments.WithoutDocument(ConceptSet.TypesIn(typeof(ProbeConcept).Assembly), ProbeConceptsFolder());
        var report = string.Join(Environment.NewLine, missing.Select(type => $"{type.FullName} has no Markdown beside it."));

        Assert.True(missing.Count == 0, report);
    }

    [Fact]
    public void SpecializationHeading_IsThePrefixTheFromAndToTitles()
    {
        var heading = ConceptDocuments.SpecializationHeading(
            ConceptSet.InstanceOf(typeof(ProbeConcept)),
            ConceptSet.InstanceOf(typeof(SpecializedProbeConcept)));

        Assert.Equal("Specialization: Probe concept to Specialized probe concept", heading);
    }

    [Fact]
    public void SpecializationHeadingsIn_ReadsOnlyHeadingsThatSpecialize() =>
        Assert.Equal(
            ["Specialization: one to another"],
            ConceptDocuments.SpecializationHeadingsIn(
                "# Title\n\n## Specialization: one to another\n\n### The guarantee added\n\nSpecialization: prose is not a heading\n"));

    [Fact]
    public void SpecializationFindings_TheProbeRecordsHeadingPairsWithItsDocument()
    {
        var findings = ConceptDocuments.SpecializationFindings(ProbeConcepts, ProbeConceptsFolder());

        Assert.Empty(findings);
    }

    [Fact]
    public void SpecializationFindings_AHeadingDeletedFromTheToConceptsDocument_IsReported()
    {
        var folder = Directory.CreateTempSubdirectory("dsa-specialization-").FullName;

        try
        {
            CopyProbeDocuments(folder);
            RemoveProbeHeading(folder);
            var findings = ConceptDocuments.SpecializationFindings(ProbeConcepts, folder);

            Assert.Contains(findings, finding => finding.Contains(nameof(SpecializedProbeConcept), StringComparison.Ordinal));
        }
        finally
        {
            Directory.Delete(folder, recursive: true);
        }
    }

    [Fact]
    public void SpecializationFindings_AnOrphanHeadingInADocument_IsReported()
    {
        var folder = Directory.CreateTempSubdirectory("dsa-specialization-").FullName;

        try
        {
            CopyProbeDocuments(folder);
            AppendLine(folder, typeof(SpecializedProbeConcept), "## Specialization: Probe concept to an unrecorded concept");
            var findings = ConceptDocuments.SpecializationFindings(ProbeConcepts, folder);

            Assert.Contains(findings, finding => finding.Contains("an unrecorded concept", StringComparison.Ordinal));
        }
        finally
        {
            Directory.Delete(folder, recursive: true);
        }
    }

    private static Type[] ProbeConcepts => [typeof(ProbeConcept), typeof(SpecializedProbeConcept)];

    // The learning project's own concepts, whose records must pair with their documents and carry the
    // eight subsections the record's prose argues (ARCHITECTURE 21.4, P1.4-W2).
    [Fact]
    public void SpecializationFindings_TheLearningProjectsRecordsPairWithTheirDocuments()
    {
        var findings = ConceptDocuments.SpecializationFindings(
            ConceptSet.TypesIn(typeof(Concept).Assembly),
            LearningConceptsFolder());

        Assert.Empty(findings);
    }

    [Fact]
    public void EveryLearningSpecializationRecord_CarriesTheElevenAspectsAsSubsections()
    {
        var findings = AspectFindings();
        var report = string.Join(Environment.NewLine, findings);

        Assert.True(findings.Count == 0, report);
    }

    private static IReadOnlyList<string> AspectFindings()
    {
        string[] aspectHeadings =
        [
            "The guarantee added",
            "The state and operations removed",
            "The proof obligation",
            "What fails when the guarantee is false",
            "The complexity changed",
            "The specialization mechanism",
            "How each property is realized",
            "The abstractions eliminated",

            // ARCHITECTURE 21.10 (owner, 2026-12-08): a record names the layer it replaces.
            "The replaced contract",
            "The dimensions bound and left open",
            "The resource change",
        ];
        var folder = LearningConceptsFolder();

        return ConceptSet.TypesIn(typeof(Concept).Assembly)
            .SelectMany(ConceptSet.SpecializationRecordsOf)
            .SelectMany(record => MissingAspectsOf(record, folder, aspectHeadings))
            .ToList();
    }

    private static IReadOnlyList<string> MissingAspectsOf(
        SpecializationRecord record,
        string folder,
        IReadOnlyList<string> aspectHeadings)
    {
        var path = ConceptDocuments.PathOf(record.To.Type, folder);
        var document = File.ReadAllText(path);
        var heading = ConceptDocuments.SpecializationHeading(ConceptSet.InstanceOf(record.From.Type), ConceptSet.InstanceOf(record.To.Type));
        var section = SectionOf(document, heading);

        if (section is null)
        {
            return [$"{record.To.Identity} lacks the specialization section '{heading}'."];
        }

        return aspectHeadings
            .Where(aspect => !section.Any(line => string.Equals(line, $"### {aspect}", StringComparison.Ordinal)))
            .Select(aspect => $"{record.To.Identity} lacks the subsection '{aspect}' under '{heading}'.")
            .ToList();
    }

    // The lines of one specialization section: from its level-two heading to the next level-two
    // heading or the end of the document, trimmed so a section cannot borrow another record's aspects.
    private static IReadOnlyList<string>? SectionOf(string document, string heading)
    {
        var expected = $"## {heading}";
        var lines = document.Replace("\r\n", "\n", StringComparison.Ordinal).Split('\n');
        var start = Array.FindIndex(lines, line => string.Equals(line.Trim(), expected, StringComparison.Ordinal));
        if (start < 0)
        {
            return null;
        }

        var section = new List<string>();
        for (var index = start + 1; index < lines.Length && !lines[index].StartsWith("## ", StringComparison.Ordinal); index++)
        {
            section.Add(lines[index].Trim());
        }

        return section;
    }

    private static string LearningConceptsFolder() => Path.Combine(TestRepository.FolderOf("DSAExperimentation.Learning"), "Concepts");

    private static string ProbeHeading() =>
        ConceptDocuments.SpecializationHeading(
            ConceptSet.InstanceOf(typeof(ProbeConcept)),
            ConceptSet.InstanceOf(typeof(SpecializedProbeConcept)));

    private static void CopyProbeDocuments(string folder)
    {
        Directory.CreateDirectory(folder);

        foreach (var conceptType in ProbeConcepts)
        {
            var source = ConceptDocuments.PathOf(conceptType, ProbeConceptsFolder());
            var destination = ConceptDocuments.PathOf(conceptType, folder);

            File.Copy(source, destination, overwrite: true);
        }
    }

    private static void RemoveProbeHeading(string folder)
    {
        var path = ConceptDocuments.PathOf(typeof(SpecializedProbeConcept), folder);
        var heading = ProbeHeading();
        var kept = File.ReadAllLines(path).Where(line => !line.Contains(heading, StringComparison.Ordinal));

        File.WriteAllLines(path, kept);
    }

    private static void AppendLine(string folder, Type conceptType, string line)
    {
        var path = ConceptDocuments.PathOf(conceptType, folder);

        File.AppendAllText(path, $"{Environment.NewLine}{line}{Environment.NewLine}");
    }
}
