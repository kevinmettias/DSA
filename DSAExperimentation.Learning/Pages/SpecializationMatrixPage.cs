using System.Text;

using DSAExperimentation.Experiments.Declarations;

namespace DSAExperimentation.Learning.Pages;

// The specialization-matrix view (ARCHITECTURE 21.10): every declared matrix's representation
// tiers, the typed relationships between them, its algorithm tiers and each legal cell. A cell
// names the experiment configuration that realizes it, or says it is not yet configured so the
// next experiments are visible rather than inferred.
internal static class SpecializationMatrixPage
{
    private const string Folder = "Specializations";

    private const string FileName = "Matrices.md";

    internal const string LinkFromGeneratedRoot = "Specializations/Matrices.md";

    internal static string RelativePath =>
        Path.Combine(
            LearningConstants.LearningFolder,
            LearningConstants.GeneratedFolder,
            Folder,
            FileName);

    internal static string Render()
    {
        var text = new StringBuilder();

        text.Append("# Specialization matrices").Append(LearningConstants.LineFeed).Append(LearningConstants.LineFeed);
        GeneratedNote.Append(text, ConceptPages.RefreshCommand);
        text.Append("Representation and algorithm specialization are independent axes: each matrix names its")
            .Append(LearningConstants.LineFeed);
        text.Append("representation tiers, how each stands to another, its algorithm tiers and the legal")
            .Append(LearningConstants.LineFeed);
        text.Append("representation-algorithm cells. A cell names its experiment configuration, or says it is")
            .Append(LearningConstants.LineFeed);
        text.Append("not yet configured. ARCHITECTURE 21.10.")
            .Append(LearningConstants.LineFeed).Append(LearningConstants.LineFeed);

        foreach (var matrix in SpecializationMatrixDeclarations.Matrices)
        {
            AppendMatrix(text, matrix);
        }

        text.Append("The specialization records: [the specialization index](README.md).")
            .Append(LearningConstants.LineFeed);

        return text.ToString();
    }

    private static void AppendMatrix(StringBuilder text, SpecializationMatrix matrix)
    {
        text.Append("## ").Append(matrix.Title).Append(LearningConstants.LineFeed).Append(LearningConstants.LineFeed);
        text.Append("Representations:").Append(LearningConstants.LineFeed).Append(LearningConstants.LineFeed);

        foreach (var representation in matrix.Representations)
        {
            text.Append("- ").Append(representation.Name).Append(" — ")
                .Append(representation.Guarantee).Append(LearningConstants.LineFeed);
        }

        text.Append(LearningConstants.LineFeed).Append("Relationships:").Append(LearningConstants.LineFeed)
            .Append(LearningConstants.LineFeed);

        foreach (var relation in matrix.Relations)
        {
            text.Append("- ").Append(relation.From).Append(" to ").Append(relation.To).Append(" — ")
                .Append(RelationText(relation.Kind)).Append(": ").Append(relation.Reason)
                .Append(LearningConstants.LineFeed);

            foreach (var separation in relation.Separations)
            {
                text.Append("  - Shown by ").Append(separation.Instance).Append(": ").Append(relation.From)
                    .Append(" takes it and ").Append(relation.To).Append(" does not.").Append(LearningConstants.LineFeed);
            }
        }

        text.Append(LearningConstants.LineFeed).Append("Algorithms:").Append(LearningConstants.LineFeed)
            .Append(LearningConstants.LineFeed);

        foreach (var algorithm in matrix.Algorithms)
        {
            text.Append("- ").Append(algorithm.Name).Append(" — ").Append(algorithm.Operation)
                .Append(LearningConstants.LineFeed);
        }

        text.Append(LearningConstants.LineFeed).Append("| Representation |");
        foreach (var algorithm in matrix.Algorithms)
        {
            text.Append(' ').Append(algorithm.Name).Append(" |");
        }

        text.Append(LearningConstants.LineFeed).Append("| --- |");
        foreach (var _ in matrix.Algorithms)
        {
            text.Append(" --- |");
        }

        text.Append(LearningConstants.LineFeed);

        foreach (var representation in matrix.Representations)
        {
            text.Append("| ").Append(representation.Name).Append(" |");
            foreach (var algorithm in matrix.Algorithms)
            {
                var cell = matrix.Cells.FirstOrDefault(
                    candidate => string.Equals(candidate.Representation, representation.Name, StringComparison.Ordinal)
                        && string.Equals(candidate.Algorithm, algorithm.Name, StringComparison.Ordinal));
                text.Append(' ').Append(CellText(cell)).Append(" |");
            }

            text.Append(LearningConstants.LineFeed);
        }

        text.Append(LearningConstants.LineFeed);
    }

    private static string RelationText(SpecializationRelationKind kind) => kind switch
    {
        SpecializationRelationKind.Refinement => "refinement",
        SpecializationRelationKind.Restriction => "restriction",
        SpecializationRelationKind.Representation => "representation",
        SpecializationRelationKind.Composition => "composition",
        SpecializationRelationKind.Reduction => "reduction",
        SpecializationRelationKind.AlternativeImplementation => "alternative implementation",
        _ => throw new ArgumentOutOfRangeException(nameof(kind), kind, "Unknown specialization relation kind."),
    };

    private static string CellText(MatrixCell? cell) =>
        cell is null ? "—"
        : cell.Experiment is { } experiment
            ? $"`{experiment.Family.Name}.{experiment.Configuration}`"
            : "not yet configured";
}
