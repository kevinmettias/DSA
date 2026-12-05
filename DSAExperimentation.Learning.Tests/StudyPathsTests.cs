using DSAExperimentation.Learning.Model;
using DSAExperimentation.Learning.Pages;

namespace DSAExperimentation.Learning.Tests;

// A family's concept-first study path (ARCHITECTURE 21.7, P1.6): its concepts in the definition's
// StudyOrder, each with the variations ConceptSet declares and its problems grouped under them. The
// order comes from the definition alone, so this checks the path against the definition rather than
// trusting a second list.
public sealed partial class StudyPathsTests
{
    [Fact]
    public void EachPathPage_ListsItsConceptsInTheDefinitionsStudyOrder()
    {
        foreach (var definition in FamilySet.All())
        {
            var expected = definition.StudyOrder
                .Select(type => $"[{ConceptSet.InstanceOf(type).Title}](../Concepts/{type.Name}.md)")
                .Append("Practice");
            var actual = Headings(ContentOf(definition), "## ");

            Assert.Equal(expected, actual);
        }
    }

    [Fact]
    public void EachPathPage_ListsEveryVariationOfEveryConcept()
    {
        foreach (var definition in FamilySet.All())
        {
            var expected = definition.StudyOrder
                .SelectMany(ConceptSet.VariationsOf)
                .Select(variation => variation.Title);
            var actual = Headings(ContentOf(definition), "### ");

            Assert.Equal(expected, actual);
        }
    }

    [Fact]
    public void APathPage_GroupsEachConceptsProblemsUnderItsVariation()
    {
        var lines = ContentOf(BoundaryDefinition()).Split('\n');
        var heading = Array.IndexOf(lines, "### Composed feasibility");

        Assert.True(heading >= 0, "The composed-feasibility variation has no heading.");
        Assert.Contains(
            "- [Split Array Largest Sum](https://leetcode.com/problems/split-array-largest-sum/) · [study page](../Problems/split-array-largest-sum.md)",
            lines[(heading + 1)..]);
    }

    [Fact]
    public void EachPathPage_ReachesItsFamilysBlindListAndKey()
    {
        foreach (var definition in FamilySet.All())
        {
            var content = ContentOf(definition);
            var blind = Path.GetFileName(StudyPages.BlindPagePath(definition.Family));
            var key = Path.GetFileName(StudyPages.BlindKeyPath(definition.Family));

            Assert.Contains($"[the blind list]({blind})", content);
            Assert.Contains($"[the key]({key})", content);
        }
    }

    [Fact]
    public void APathPage_CarriesItsAuthoredFamilyDefinition()
    {
        var content = ContentOf(BoundaryDefinition());

        Assert.Contains("boundary-maintenance family is the search for the least candidate", content);
    }

    private static FamilyDefinition BoundaryDefinition() =>
        FamilySet.All().Single(definition => definition.Family == ConceptFamily.BoundaryMaintenance);

    private static string ContentOf(FamilyDefinition definition) =>
        StudyPageSet.At(StudyPages.PathPagePath(definition.Family)).Content;

    private static IReadOnlyList<string> Headings(string content, string marker) =>
        [.. content.Split('\n')
            .Where(line => line.StartsWith(marker, StringComparison.Ordinal))
            .Select(line => line[marker.Length..])];
}
