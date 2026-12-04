using DSAExperimentation.Learning.Model;

namespace DSAExperimentation.Learning.Tests;

// Where a family definition's record and prose live (ARCHITECTURE 21.7, P1.6): both are named with
// the family's kebab-case element beside the record under Families. The learning project's own
// definitions are held to it; the missing-file cases are proved over an empty folder.
public sealed partial class FamilyDocumentsTests
{
    [Fact]
    public void PathOf_NamesTheKebabCaseMarkdown() =>
        Assert.Equal(
            Path.Combine("families", "boundary-maintenance.md"),
            FamilyDocuments.PathOf(ConceptFamily.BoundaryMaintenance, "families"));

    [Fact]
    public void SourcePathOf_NamesTheKebabCaseSource() =>
        Assert.Equal(
            Path.Combine("families", "boundary-maintenance.cs"),
            FamilyDocuments.SourcePathOf(ConceptFamily.BoundaryMaintenance, "families"));

    [Fact]
    public void WithoutDocument_ADefinitionWithNoMarkdown_IsReported()
    {
        var empty = Directory.CreateTempSubdirectory("dsa-families-").FullName;

        try
        {
            var missing = FamilyDocuments.WithoutDocument(FamilySet.All(), empty);

            Assert.Equal(FamilySet.All().Count, missing.Count);
        }
        finally
        {
            Directory.Delete(empty, recursive: true);
        }
    }

    [Fact]
    public void WithoutSource_ADefinitionWithNoSource_IsReported()
    {
        var empty = Directory.CreateTempSubdirectory("dsa-families-").FullName;

        try
        {
            var missing = FamilyDocuments.WithoutSource(FamilySet.All(), empty);

            Assert.Equal(FamilySet.All().Count, missing.Count);
        }
        finally
        {
            Directory.Delete(empty, recursive: true);
        }
    }

    [Fact]
    public void EveryDefinition_HasItsSourceAndAuthoredMarkdownBesideIt()
    {
        var familiesDirectory = FamiliesFolder();

        Assert.Empty(FamilyDocuments.WithoutSource(FamilySet.All(), familiesDirectory));
        Assert.Empty(FamilyDocuments.WithoutDocument(FamilySet.All(), familiesDirectory));
    }

    [Fact]
    public void DocumentOf_ReadsTheAuthoredProse() =>
        Assert.All(
            FamilySet.All(),
            definition => Assert.False(
                string.IsNullOrWhiteSpace(FamilyDocuments.DocumentOf(definition, FamiliesFolder())),
                $"{definition.Family} has no authored prose."));

    private static string FamiliesFolder() =>
        Path.Combine(TestRepository.FolderOf("DSAExperimentation.Learning"), FamilyDocuments.FolderName);
}
