using System.Globalization;
using System.Text;

using DSAExperimentation.Experiments.Declarations;

using DSAExperimentation.Learning.Evidence;
using DSAExperimentation.Learning.Index;
using DSAExperimentation.Learning.Model;

namespace DSAExperimentation.Learning.Pages;

// The unified measurement-evidence view (ARCHITECTURE 21.4, 21.5): the declared experiment
// configurations with their measurement attributes, the baseline table's measured rows and
// conditions, and the architecture evidence's generated-code and run observations joined per
// evidence class. A specialization record links here so a learner can see its exact benchmark
// arms, workload dimensions and measurement conditions without searching separate documents.
internal static class EvidencePage
{
    private const string Folder = "Evidence";

    private const string ReadmeFileName = "README.md";

    private const string ArchitectureEvidenceLink = "../../../ARCHITECTURE-EVIDENCE.md";

    internal const string LinkFromGeneratedRoot = "Evidence/README.md";

    internal static string RelativePath =>
        Path.Combine(
            LearningConstants.LearningFolder,
            LearningConstants.GeneratedFolder,
            Folder,
            ReadmeFileName);

    internal static string AnchorOf(EvidenceClassReport report) => EvidenceModel.AnchorOf(report);

    internal static string LinkFromConcepts(EvidenceClassReport report) =>
        $"../Evidence/README.md#{AnchorOf(report)}";

    internal static string Render() => Render(BaselineMeasurements.Read(GeneratedIndex.BaselinePathIn(Repository.Root())));

    internal static string Render(BaselineMeasurements baseline)
    {
        var reports = EvidenceModel.Reports(baseline);
        var text = new StringBuilder();

        text.Append("# Measurement evidence").Append(LearningConstants.LineFeed).Append(LearningConstants.LineFeed);
        GeneratedNote.Append(text, ConceptPages.RefreshCommand);
        text.Append("One navigable record of measurement evidence: declared experiment configurations and their")
            .Append(LearningConstants.LineFeed);
        text.Append("measurement attributes, the baseline table's measured rows and conditions, and the")
            .Append(LearningConstants.LineFeed);
        text.Append("architecture evidence's generated-code and run observations, joined per evidence class.")
            .Append(LearningConstants.LineFeed).Append(LearningConstants.LineFeed);

        AppendConditions(text, baseline);

        text.Append("## Specialization evidence").Append(LearningConstants.LineFeed).Append(LearningConstants.LineFeed);
        text.Append("Each evidence class a specialization record names, with its declared experiment")
            .Append(LearningConstants.LineFeed);
        text.Append("configurations, benchmark arms, workload dimensions, measured rows and architecture")
            .Append(LearningConstants.LineFeed);
        text.Append("evidence sections. An evidence class with no measured row still names its declared")
            .Append(LearningConstants.LineFeed);
        text.Append("experiment and its conditions so the gap is navigable.")
            .Append(LearningConstants.LineFeed).Append(LearningConstants.LineFeed);

        foreach (var report in reports.Where(report => report.Records.Count > 0))
        {
            AppendReport(text, report);
        }

        var unmeasured = reports
            .Where(report => report.Records.Count > 0 && report.BaselineRows.Count == 0)
            .ToList();

        if (unmeasured.Count > 0)
        {
            text.Append("## Unmeasured specialization evidence").Append(LearningConstants.LineFeed).Append(LearningConstants.LineFeed);
            text.Append("Evidence classes named by specialization records with no row in baseline.tsv (captured ")
                .Append(baseline.Captured.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture))
                .Append("): ")
                .Append(string.Join(", ", unmeasured.Select(report => $"[{report.ShortName}](#{AnchorOf(report)})")))
                .Append('.')
                .Append(LearningConstants.LineFeed).Append(LearningConstants.LineFeed);
        }

        var baselineOnly = reports.Where(report => report.Records.Count == 0).ToList();

        if (baselineOnly.Count > 0)
        {
            text.Append("## Experiment evidence without specialization records").Append(LearningConstants.LineFeed).Append(LearningConstants.LineFeed);
            text.Append("Benchmark classes declared by experiment families or measured in baseline.tsv that no")
                .Append(LearningConstants.LineFeed);
            text.Append("specialization record names; their declared arms and architecture observations remain")
                .Append(LearningConstants.LineFeed);
            text.Append("navigable here.")
                .Append(LearningConstants.LineFeed).Append(LearningConstants.LineFeed);

            foreach (var report in baselineOnly)
            {
                AppendReport(text, report);
            }
        }

        AppendMeasuredConfigurations(text);

        text.Append("The concept index: [the concept index](../README.md).")
            .Append(LearningConstants.LineFeed);

        return text.ToString();
    }

    private static void AppendConditions(StringBuilder text, BaselineMeasurements baseline)
    {
        text.Append("## Baseline table conditions").Append(LearningConstants.LineFeed).Append(LearningConstants.LineFeed);
        text.Append("- source: `DSAExperimentation.Benchmarks/baseline.tsv` (captured ")
            .Append(baseline.Captured.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture)).Append(')')
            .Append(LearningConstants.LineFeed);

        foreach (var key in new[] { "host", "job", "filter", "record", "compare", "columns" })
        {
            if (baseline.Conditions.TryGetValue(key, out var value))
            {
                text.Append("- ").Append(key).Append(": `").Append(value).Append('`')
                    .Append(LearningConstants.LineFeed);
            }
        }

        text.Append(LearningConstants.LineFeed);
    }

    private static void AppendReport(StringBuilder text, EvidenceClassReport report)
    {
        text.Append("### ").Append(report.ShortName).Append(LearningConstants.LineFeed).Append(LearningConstants.LineFeed);
        text.Append("Evidence class: `").Append(report.EvidenceClass).Append('`')
            .Append(LearningConstants.LineFeed).Append(LearningConstants.LineFeed);

        if (report.Records.Count > 0)
        {
            text.Append("Specialization records:").Append(LearningConstants.LineFeed);

            foreach (var record in report.Records.OrderBy(record => record.From.Type.Name, StringComparer.Ordinal)
                .ThenBy(record => record.To.Type.Name, StringComparer.Ordinal))
            {
                text.Append("- [").Append(TitleOf(record.From.Type)).Append("](")
                    .Append(ConceptPages.LinkFromGenerated(record.From.Type)).Append(") to [")
                    .Append(TitleOf(record.To.Type)).Append("](")
                    .Append(ConceptPages.LinkFromGenerated(record.To.Type)).Append(") — ")
                    .Append(SpecializationKindText.Of(record.Kind))
                    .Append(LearningConstants.LineFeed);
            }

            text.Append(LearningConstants.LineFeed);
        }

        if (report.Families.Count > 0)
        {
            text.Append("Declared experiment families:").Append(LearningConstants.LineFeed);

            foreach (var family in report.Families)
            {
                text.Append("- `").Append(family.Declaration).Append("` — benchmark `")
                    .Append(family.Benchmark ?? "none").Append('`');
                if (family.SecondBenchmark is { } second)
                {
                    text.Append(", second benchmark `").Append(second).Append('`');
                }

                text.Append(LearningConstants.LineFeed);

                foreach (var configuration in family.Configurations)
                {
                    text.Append("  - `").Append(configuration.Name).Append("`: ").Append(configuration.Role)
                        .Append(", ").Append(configuration.Rung)
                        .Append(", ").Append(configuration.Status);
                    if (configuration.Status == ConfigurationStatus.Measured)
                    {
                        text.Append("; measured ").Append(configuration.MeasuredRun)
                            .Append(" (").Append(configuration.MeasuredStanding).Append("; ")
                            .Append(configuration.MeasuredMetrics).Append(')');
                    }

                    if (configuration.Baseline)
                    {
                        text.Append("; baseline");
                    }

                    if (!configuration.Benchmarked)
                    {
                        text.Append("; not benchmarked");
                    }

                    text.Append(LearningConstants.LineFeed);
                }
            }

            text.Append(LearningConstants.LineFeed);
        }
        else
        {
            text.Append("Declared experiment families: none names this benchmark class.")
                .Append(LearningConstants.LineFeed).Append(LearningConstants.LineFeed);
        }

        if (report.Benchmark is { } benchmark)
        {
            text.Append("Benchmark arms: ")
                .Append(benchmark.Arms.Count == 0
                    ? "none reflected"
                    : string.Join(", ", benchmark.Arms.Select(arm => $"`{arm.Name}`{(arm.Baseline ? " (baseline)" : string.Empty)}")))
                .Append('.')
                .Append(LearningConstants.LineFeed);

            if (benchmark.Parameters.Count > 0)
            {
                text.Append("Workload dimensions: ")
                    .Append(string.Join("; ", benchmark.Parameters.Select(parameter =>
                        $"`{parameter.Name}` ({parameter.Type}): {string.Join(", ", parameter.Values)}")))
                    .Append('.')
                    .Append(LearningConstants.LineFeed);
            }
        }
        else
        {
            text.Append("Benchmark arms: no reflected benchmark class metadata.")
                .Append(LearningConstants.LineFeed);
        }

        if (report.BaselineRows.Count == 0)
        {
            text.Append("Measured rows: no rows in baseline.tsv.").Append(LearningConstants.LineFeed);
        }
        else
        {
            text.Append("Measured rows:").Append(LearningConstants.LineFeed);

            foreach (var row in report.BaselineRows)
            {
                text.Append("- `").Append(row.Arm).Append('`');
                if (row.Parameters.Length > 0)
                {
                    text.Append(" (").Append(row.Parameters).Append(')');
                }

                text.Append(" — mean ")
                    .Append(row.MeanNanoseconds.ToString("0.###", CultureInfo.InvariantCulture))
                    .Append(" ns, allocated ")
                    .Append(row.AllocatedBytes.ToString(CultureInfo.InvariantCulture))
                    .Append(" bytes")
                    .Append(LearningConstants.LineFeed);
            }
        }

        if (report.ArchitectureSections.Count == 0)
        {
            text.Append("Architecture evidence: no section names this class.")
                .Append(LearningConstants.LineFeed);
        }
        else
        {
            text.Append("Architecture evidence:").Append(LearningConstants.LineFeed);

            foreach (var section in report.ArchitectureSections)
            {
                text.Append("- [").Append(section.Heading).Append("](")
                    .Append(ArchitectureEvidenceLink).Append('#').Append(section.Anchor).Append(')')
                    .Append(LearningConstants.LineFeed);
            }
        }

        text.Append(LearningConstants.LineFeed);
    }

    private static void AppendMeasuredConfigurations(StringBuilder text)
    {
        var measured = DeclaredConfigurations.Families()
            .SelectMany(family => family.Configurations
                .Where(configuration => configuration.Status == ConfigurationStatus.Measured)
                .Select(configuration => (Family: family, Configuration: configuration)))
            .OrderBy(entry => entry.Configuration.Identity, StringComparer.Ordinal)
            .ToList();

        text.Append("## Declared measured configurations").Append(LearningConstants.LineFeed).Append(LearningConstants.LineFeed);

        if (measured.Count == 0)
        {
            text.Append("None declared Measured.").Append(LearningConstants.LineFeed).Append(LearningConstants.LineFeed);
            return;
        }

        foreach (var (family, configuration) in measured)
        {
            text.Append("- `").Append(configuration.Identity).Append("` — ")
                .Append(configuration.MeasuredRun).Append(" (")
                .Append(configuration.MeasuredStanding).Append("; ")
                .Append(configuration.MeasuredMetrics).Append("); benchmark `")
                .Append(family.Benchmark ?? family.SecondBenchmark ?? "none")
                .Append('`')
                .Append(LearningConstants.LineFeed);
        }

        text.Append(LearningConstants.LineFeed);
    }

    private static string TitleOf(Type conceptType) => ConceptSet.InstanceOf(conceptType).Title;
}
