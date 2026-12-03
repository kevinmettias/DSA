using DSAExperimentation.Learning.Model;
using DSAExperimentation.Learning.Tests.Concepts;

namespace DSAExperimentation.Learning.Tests;

// The authored-Markdown rule (ARCHITECTURE 21.4): a concept's prose lives in <Name>.md beside its
// class. The probe concept's file is what the proof deletes; the learning project's own concepts are
// checked too, and P1.3 is what adds them.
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
}
