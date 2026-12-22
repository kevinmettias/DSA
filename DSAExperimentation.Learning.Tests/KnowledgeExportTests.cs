using System.Text.Json;

using DSAExperimentation.Learning;
using DSAExperimentation.Learning.Export;
using DSAExperimentation.Learning.Index;
using DSAExperimentation.Learning.Model;

namespace DSAExperimentation.Learning.Tests;

// The connected knowledge model (ARCHITECTURE 21.4, 21.8): one machine-readable document joining the
// concept nodes and every relationship, specialization record and configuration fact an external
// consumer needs. The committed document is regenerated and compared, as the relationship index is,
// and its contents are checked against the model they came from.
public sealed class KnowledgeExportTests
{
    [Fact]
    public void KnowledgeModel_MatchesTheCode()
    {
        var expected = Normalized(KnowledgeExport.Render());
        var path = KnowledgeExport.PathIn(TestRepository.Root());
        var committed = File.Exists(path) ? Normalized(File.ReadAllText(path)) : string.Empty;

        Assert.True(
            committed == expected,
            $"The committed knowledge model is stale. Refresh it with `{KnowledgeExport.RefreshCommand}`.");
    }

    [Fact]
    public void KnowledgeModel_ListsEveryConceptAndRelationship()
    {
        using var document = JsonDocument.Parse(KnowledgeExport.Render());
        var root = document.RootElement;
        var concepts = root.GetProperty("concepts");
        var relationships = root.GetProperty("relationships");

        var conceptIds = concepts.EnumerateArray().Select(concept => concept.GetProperty("id").GetString()).ToHashSet();
        Assert.Contains(typeof(Concept).Assembly.GetTypes().First(type => ConceptSet.IsConcept(type)).FullName, conceptIds);

        var binaryTreeFold = concepts.EnumerateArray().Single(concept =>
            concept.GetProperty("id").GetString() == "DSAExperimentation.Learning.Concepts.BinaryTreeFold");
        Assert.False(string.IsNullOrWhiteSpace(binaryTreeFold.GetProperty("title").GetString()));
        Assert.NotEmpty(binaryTreeFold.GetProperty("families").EnumerateArray());

        Assert.Equal(GeneratedIndex.Rows().Count, relationships.GetArrayLength());
    }

    [Fact]
    public void KnowledgeModel_IncludesSpecializationRecordsWithImplementations()
    {
        using var document = JsonDocument.Parse(KnowledgeExport.Render());
        var specializations = document.RootElement.GetProperty("specializations").EnumerateArray().ToList();

        Assert.NotEmpty(specializations);
        Assert.All(specializations, specialization =>
        {
            Assert.False(string.IsNullOrWhiteSpace(specialization.GetProperty("from").GetString()));
            Assert.False(string.IsNullOrWhiteSpace(specialization.GetProperty("to").GetString()));
            Assert.False(string.IsNullOrWhiteSpace(specialization.GetProperty("kind").GetString()));
            Assert.False(string.IsNullOrWhiteSpace(specialization.GetProperty("evidence").GetString()));
            Assert.NotEmpty(specialization.GetProperty("fromImplementations").EnumerateArray());
            Assert.NotEmpty(specialization.GetProperty("toImplementations").EnumerateArray());
        });
    }

    [Fact]
    public void KnowledgeModel_ExportsInvariantAssurances()
    {
        using var document = JsonDocument.Parse(KnowledgeExport.Render());
        var assurances = document.RootElement.GetProperty("invariantAssurances").EnumerateArray().ToList();

        Assert.Equal(InvariantAssuranceCatalog.All.Count, assurances.Count);
        Assert.All(assurances, assurance =>
        {
            Assert.False(string.IsNullOrWhiteSpace(assurance.GetProperty("witness").GetString()));
            Assert.False(string.IsNullOrWhiteSpace(assurance.GetProperty("contract").GetString()));
            Assert.False(string.IsNullOrWhiteSpace(assurance.GetProperty("realization").GetString()));
            Assert.False(string.IsNullOrWhiteSpace(assurance.GetProperty("basis").GetString()));
            Assert.True(Enum.TryParse<InvariantRealization>(assurance.GetProperty("realization").GetString(), out _));
        });
        Assert.Contains(
            assurances,
            assurance => assurance.GetProperty("witness").GetString() == "BinaryTreeTopology"
                && assurance.GetProperty("realization").GetString() == nameof(InvariantRealization.Trusted));
    }

    private static string Normalized(string text) => text.Replace("\r\n", "\n", StringComparison.Ordinal);
}
