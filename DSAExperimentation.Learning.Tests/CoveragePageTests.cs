using DSAExperimentation.Experiments.Declarations;
using DSAExperimentation.Learning.Index;
using DSAExperimentation.Learning.Pages;

namespace DSAExperimentation.Learning.Tests;

// The generated per-family coverage table (phase 5's P5.4; ARCHITECTURE 21.15): one section per declared
// family over the review's seven levels, the configurations' rung, role and status agreeing with the
// declarations, and a measured claim naming the run that measured it and whether that run is exploratory or
// established under ARCHITECTURE 21.5.
public sealed partial class CoveragePageTests
{
    private const string MeasurementRun = "run 30";
    private const string MeasurementStandingText = "Established";

    [Fact]
    public void Render_CoversEveryDeclaredFamilyOverEveryLevelAndConfiguration()
    {
        var content = CoveragePage.Render();

        foreach (var family in DeclaredConfigurations.Families())
        {
            var section = SectionOf(content, family.Name);

            Assert.NotNull(section);
            Assert.Contains($"| Family | {family.Configurations.Count} configurations:", section, StringComparison.Ordinal);

            foreach (var level in new[] { "Family", "Contract", "Dimension", "Frontier", "Composition", "Experimental", "Discovery" })
            {
                Assert.Contains($"| {level} |", section, StringComparison.Ordinal);
            }

            foreach (var configuration in family.Configurations)
            {
                Assert.Contains(
                    $"| {configuration.Name} | `{configuration.ClosedType}` | {configuration.Role} | {configuration.Rung} | {configuration.Status} |",
                    section,
                    StringComparison.Ordinal);
                Assert.Contains("| Metric | Measurement |", section, StringComparison.Ordinal);
            }
        }
    }

    private const string MeasurementMetricText = "ExecutionTime, AllocatedBytes";

    private const MeasurementMetric MeasurementMetrics =
        MeasurementMetric.ExecutionTime | MeasurementMetric.AllocatedBytes;

    [Fact]
    public void Render_AcceptsAMeasuredConfiguration_OnlyWhenItNamesItsRunStandingAndMetric()
    {
        var family = FamilyWith(Measured("run 30", MeasurementStanding.Established, MeasurementMetrics));
        var content = CoveragePage.Render([family]);

        Assert.Contains($"| Measured | `{MeasuredConfiguration().ClosedType}` | General | Closed | Measured | {MeasurementMetricText} | {MeasurementRun} ({MeasurementStandingText}) |", content, StringComparison.Ordinal);
        Assert.Contains($"measured Measured ({MeasurementRun}, {MeasurementStandingText}; {MeasurementMetricText})", content, StringComparison.Ordinal);
    }

    [Fact]
    public void Render_RefusesAMeasuredConfigurationWithoutItsRunStandingAndMetric()
    {
        var family = FamilyWith(Measured(null, null, MeasurementMetric.None));

        Assert.Throws<InvalidOperationException>(() => CoveragePage.Render([family]));
        Assert.Throws<InvalidOperationException>(() => DeclaredConfigurations.Rows([family]));
    }

    [Fact]
    public void Render_RefusesAMeasuredConfigurationWithoutItsMetric()
    {
        var family = FamilyWith(Measured(MeasurementRun, MeasurementStanding.Established, MeasurementMetric.None));

        Assert.Throws<InvalidOperationException>(() => CoveragePage.Render([family]));
        Assert.Throws<InvalidOperationException>(() => DeclaredConfigurations.Rows([family]));
    }

    [Fact]
    public void Rows_ExportTheRunStandingAndMetricOfAMeasuredConfiguration()
    {
        var rows = DeclaredConfigurations.Rows([FamilyWith(Measured(MeasurementRun, MeasurementStanding.Established, MeasurementMetrics))]);

        Assert.Contains(
            rows,
            row => row.FactKind == DeclaredConfigurations.MeasuredRunKind && row.To == MeasurementRun);
        Assert.Contains(
            rows,
            row => row.FactKind == DeclaredConfigurations.MeasurementStandingKind && row.To == MeasurementStandingText);
        Assert.Contains(
            rows,
            row => row.FactKind == DeclaredConfigurations.MeasuredMetricsKind && row.To == MeasurementMetricText);
    }

    private static DeclaredConfigurationExport Measured(string? run, MeasurementStanding? standing, MeasurementMetric metrics) =>
        new(
            "Example.FamilyConfigurations",
            "FamilyConfigurations",
            "Measured",
            "Example.FamilyConfigurations.Measured",
            "Example.Type",
            Rung.Closed,
            ConfigurationRole.General,
            ConfigurationStatus.Measured,
            run,
            standing,
            metrics,
            true,
            true,
            true,
            null);

    private static DeclaredConfigurationExport MeasuredConfiguration() =>
        Measured(MeasurementRun, MeasurementStanding.Established, MeasurementMetrics);

    private static DeclaredFamilyExport FamilyWith(DeclaredConfigurationExport configuration) =>
        new(
            "Example.FamilyConfigurations",
            "FamilyConfigurations",
            "Example.IContract",
            "FamilyLawTests",
            "FamilyBenchmarks",
            null,
            null,
            [configuration]);

    private static string? SectionOf(string content, string familyName)
    {
        var start = content.IndexOf($"## {familyName}\n", StringComparison.Ordinal);

        if (start < 0)
        {
            return null;
        }

        var rest = content[(start + familyName.Length + 4)..];
        var next = rest.IndexOf("\n## ", StringComparison.Ordinal);

        return next < 0 ? rest : rest[..next];
    }
}
