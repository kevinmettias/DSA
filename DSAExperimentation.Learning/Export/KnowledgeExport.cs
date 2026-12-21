using System.Text;
using System.Text.Json;

using DSAExperimentation.Learning.Index;
using DSAExperimentation.Learning.Model;

namespace DSAExperimentation.Learning.Export;

// The connected knowledge model (ARCHITECTURE 21.4, 21.8): the same facts the relationship index and
// concept pages state, in one machine-readable document for XVPE Study Lab and KWS. Concepts are the
// nodes, every index row is a typed edge between stable identities, and every specialization record
// carries its kind, ends and implementations, so an external learning or exploration interface can
// traverse the model without parsing the rendered Markdown pages. The fresh document is deterministic
// and compared with the committed file, as the relationship index is.
internal static class KnowledgeExport
{
    internal const string RelativePath = "DSAExperimentation.Learning/Generated/knowledge-model.json";

    internal const string RefreshCommand = "dotnet run --project DSAExperimentation.Learning -- export";

    private const string FileName = "knowledge-model.json";

    private static readonly JsonSerializerOptions Options = new()
    {
        PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
        WriteIndented = true,
    };

    internal static string PathIn(string repositoryRoot) =>
        Path.Combine(repositoryRoot, LearningConstants.LearningFolder, LearningConstants.GeneratedFolder, FileName);

    internal static string Render()
    {
        var conceptTypes = ConceptSet.TypesIn(typeof(Concept).Assembly);
        var records = conceptTypes.SelectMany(ConceptSet.SpecializationRecordsOf).ToList();
        var model = new KnowledgeModel(
            SchemaVersion: 1,
            Concepts: [.. conceptTypes.Select(ConceptOf)],
            Relationships: [.. GeneratedIndex.Rows().Select(row => new ExportedRelationship(
                row.From,
                row.KindText,
                row.To,
                row.Evidence.ToString(),
                row.Source))],
            Specializations: [.. records
                .OrderBy(record => record.From.Identity, StringComparer.Ordinal)
                .ThenBy(record => record.To.Identity, StringComparer.Ordinal)
                .ThenBy(record => record.Kind)
                .ThenBy(record => record.Evidence.FullName, StringComparer.Ordinal)
                .Select(record => new ExportedSpecialization(
                    record.From.Identity,
                    record.To.Identity,
                    SpecializationKindText.Of(record.Kind),
                    record.Evidence.FullName ?? record.Evidence.Name,
                    [.. record.FromImplementations.Select(end => end.Identity)],
                    [.. record.ToImplementations.Select(end => end.Identity)]))],
            InvariantAssurances: [.. InvariantAssuranceCatalog.All.Select(record => new ExportedInvariantAssurance(
                record.Witness,
                record.Contract,
                record.Realization.ToString(),
                record.Basis))]);

        var json = JsonSerializer.Serialize(model, Options).Replace("\r\n", LearningConstants.LineFeed, StringComparison.Ordinal);
        return json + LearningConstants.LineFeed;
    }

    internal static void Write(string repositoryRoot)
    {
        var path = PathIn(repositoryRoot);
        var directory = Path.GetDirectoryName(path)
            ?? throw new InvalidOperationException($"The knowledge model path {path} names no directory.");

        Directory.CreateDirectory(directory);
        File.WriteAllText(path, Render(), new UTF8Encoding(encoderShouldEmitUTF8Identifier: false));
    }

    private static ExportedConcept ConceptOf(Type conceptType)
    {
        var concept = ConceptSet.InstanceOf(conceptType);

        return new ExportedConcept(
            conceptType.FullName ?? conceptType.Name,
            concept.Title,
            [.. concept.Families.Select(family => family.ToString())]);
    }

    private sealed record KnowledgeModel(
        int SchemaVersion,
        IReadOnlyList<ExportedConcept> Concepts,
        IReadOnlyList<ExportedRelationship> Relationships,
        IReadOnlyList<ExportedSpecialization> Specializations,
        IReadOnlyList<ExportedInvariantAssurance> InvariantAssurances);

    private sealed record ExportedConcept(
        string Id,
        string Title,
        IReadOnlyList<string> Families);

    private sealed record ExportedRelationship(
        string From,
        string Kind,
        string To,
        string Evidence,
        string Source);

    private sealed record ExportedSpecialization(
        string From,
        string To,
        string Kind,
        string Evidence,
        IReadOnlyList<string> FromImplementations,
        IReadOnlyList<string> ToImplementations);

    private sealed record ExportedInvariantAssurance(
        string Witness,
        string Contract,
        string Realization,
        string Basis);
}
