using DSAExperimentation.Experiments.Declarations;
using DSAExperimentation.Learning.Concepts;
using DSAExperimentation.Learning.Evidence;
using DSAExperimentation.Learning.Index;
using DSAExperimentation.Learning.Model;
using System.Text.RegularExpressions;

using DSAExperimentation.Learning.Pages;

namespace DSAExperimentation.Learning.Tests;

// The unified measurement-evidence view (ARCHITECTURE 21.5): declared experiment configurations,
// baseline.tsv rows and conditions, and architecture evidence sections joined per evidence class.
public sealed class EvidencePageTests
{
    private static readonly Lazy<BaselineMeasurements> Baseline =
        new(() => BaselineMeasurements.Read(GeneratedIndex.BaselinePathIn(TestRepository.Root())));

    [Fact]
    public void Reports_JoinDeclaredExperimentsArmsWorkloadsAndMissingMeasurements()
    {
        var report = EvidenceModel.Reports(Baseline.Value)
            .Single(candidate => candidate.ShortName == "BinaryTreeFoldFormBenchmarks");

        Assert.Contains(report.Records, record => record.From.Type.Name == "TreeFold" && record.To.Type.Name == "BinaryTreeFold");
        Assert.Equal("BinaryTreeFoldFormConfigurations", Assert.Single(report.Families).Name);
        Assert.Contains(report.Configurations, configuration => configuration.Name == "BinaryFoldOverSlots");
        Assert.NotNull(report.Benchmark);
        Assert.Contains(report.Benchmark.Arms, arm => arm.Name == "BinaryFoldOverSlots");
        Assert.Contains(report.Benchmark.Parameters, parameter => parameter.Name == "NodeCount" && parameter.Values.Contains("1000"));
        Assert.Empty(report.BaselineRows);
    }

    [Fact]
    public void Reports_JoinMeasuredRowsAndArchitectureEvidenceForMeasuredClasses()
    {
        var report = EvidenceModel.Reports(Baseline.Value)
            .Single(candidate => candidate.ShortName == "FoldTierBenchmarks");

        Assert.NotEmpty(report.BaselineRows);
        Assert.Contains(report.BaselineRows, row => row.Parameters == "NodeCount: 10000");
        Assert.NotEmpty(report.ArchitectureSections);
        Assert.Contains(report.ArchitectureSections, section => section.Text.Contains("FoldTierBenchmarks.Evaluate", StringComparison.Ordinal));
    }

    [Fact]
    public void Reports_IncludeDeclaredMatrixBenchmarksWithTheirArchitectureEvidence()
    {
        var report = EvidenceModel.Reports(Baseline.Value)
            .Single(candidate => candidate.ShortName == "BinaryTreeRepresentationBenchmarks");

        Assert.Empty(report.Records);
        Assert.Equal("BinaryTreeRepresentationConfigurations", Assert.Single(report.Families).Name);
        Assert.Contains(report.Configurations, configuration => configuration.Name == "GraphTierOverGraphForm");
        Assert.Empty(report.BaselineRows);
        Assert.Contains(report.ArchitectureSections, section => section.Heading.StartsWith("21.23", StringComparison.Ordinal));
    }

    [Fact]
    public void Render_ShowsConditionsAndNavigatesFromSpecializationToExperimentConditions()
    {
        var content = EvidencePage.Render();

        Assert.Contains("## Baseline table conditions", content, StringComparison.Ordinal);
        Assert.Contains("- host: `Unknown processor | .NET 10.0.11", content, StringComparison.Ordinal);
        Assert.Contains("### BinaryTreeFoldFormBenchmarks", content, StringComparison.Ordinal);
        Assert.Contains("[Tree fold](../Concepts/TreeFold.md) to [Binary-tree fold](../Concepts/BinaryTreeFold.md)", content, StringComparison.Ordinal);
        Assert.Contains("`BinaryFoldOverSlots`", content, StringComparison.Ordinal);
        Assert.Contains("`NodeCount` (Int32): 500, 1000", content, StringComparison.Ordinal);
        Assert.Contains("Measured rows: no rows in baseline.tsv.", content, StringComparison.Ordinal);
    }

    [Fact]
    public void BinaryTreeFoldPage_LinksToItsExperimentArmsWorkloadAndConditions()
    {
        var page = ConceptPages.Render()
            .Single(candidate => candidate.RelativePath == ConceptPages.RelativePathOf(typeof(BinaryTreeFold)));
        var content = page.Content;

        Assert.Contains("[BinaryTreeFoldFormBenchmarks](../Evidence/README.md#binarytreefoldformbenchmarks)", content, StringComparison.Ordinal);
        Assert.Contains("benchmarked configurations: `HandWrittenRecursion`", content, StringComparison.Ordinal);
        Assert.Contains("benchmark arms: `HandWrittenRecursion`", content, StringComparison.Ordinal);
        Assert.Contains("workload dimensions: `Shape`: Balanced, Skewed; `NodeCount`: 500, 1000", content, StringComparison.Ordinal);
        Assert.Contains("measured rows: none in baseline.tsv", content, StringComparison.Ordinal);
    }

    [Fact]
    public void EverySpecializationEvidenceClass_HasAReportAnchorAndExplicitMeasurementState()
    {
        var baseline = Baseline.Value;
        var reports = EvidenceModel.Reports(baseline);
        var rendered = EvidencePage.Render();
        var findings = new List<string>();

        foreach (var report in reports.Where(report => report.Records.Count > 0))
        {
            var anchor = EvidencePage.AnchorOf(report);
            if (string.IsNullOrWhiteSpace(anchor))
            {
                findings.Add($"{report.ShortName} has no evidence anchor.");
            }

            var heading = $"### {report.ShortName}";
            var start = rendered.IndexOf(heading, StringComparison.Ordinal);

            if (start < 0)
            {
                findings.Add($"{report.ShortName} has no rendered evidence section.");
                continue;
            }

            var nextSection = rendered.IndexOf("\n##", start + heading.Length, StringComparison.Ordinal);
            var section = nextSection < 0 ? rendered[start..] : rendered[start..nextSection];

            if (report.BaselineRows.Count == 0)
            {
                if (!section.Contains("Measured rows: no rows in baseline.tsv.", StringComparison.Ordinal))
                {
                    findings.Add($"{report.ShortName} has no measurements and no explicit unmeasured row statement.");
                }
            }
            else
            {
                foreach (var row in report.BaselineRows)
                {
                    if (!section.Contains($"`{row.Arm}`", StringComparison.Ordinal))
                    {
                        findings.Add($"{report.ShortName} omits its baseline.tsv row `{row.Arm}`.");
                    }
                }
            }
        }

        var declaredConfigurations = rendered.IndexOf("## Declared measured configurations", StringComparison.Ordinal);
        var declaredBlock = declaredConfigurations < 0 ? string.Empty : rendered[declaredConfigurations..];

        foreach (var configuration in DeclaredConfigurations.Families()
            .SelectMany(family => family.Configurations)
            .Where(configuration => configuration.Status == ConfigurationStatus.Measured))
        {
            if (string.IsNullOrWhiteSpace(configuration.MeasuredRun)
                || configuration.MeasuredStanding is null
                || configuration.MeasuredMetrics == MeasurementMetric.None)
            {
                findings.Add($"{configuration.Identity} claims Measured without naming its run, standing and metrics.");
                continue;
            }

            var line = $"- `{configuration.Identity}` — {configuration.MeasuredRun} "
                + $"({configuration.MeasuredStanding}; {configuration.MeasuredMetrics});";
            if (!declaredBlock.Contains(line, StringComparison.Ordinal))
            {
                findings.Add($"{configuration.Identity} claims Measured but is not rendered with its run, standing and metrics.");
            }
        }

        Assert.True(findings.Count == 0, string.Join(Environment.NewLine, findings));
    }

    [Fact]
    public void EveryConceptWithASpecializationRecord_LinksToThatRecordsEvidenceClass()
    {
        var records = ConceptSet.TypesIn(typeof(Concept).Assembly)
            .SelectMany(ConceptSet.SpecializationRecordsOf)
            .ToList();
        var pages = ConceptPages.Render()
            .ToDictionary(page => page.RelativePath, page => page.Content, StringComparer.Ordinal);
        var findings = new List<string>();

        foreach (var concept in ConceptSet.TypesIn(typeof(Concept).Assembly))
        {
            var pagePath = ConceptPages.RelativePathOf(concept);
            if (!pages.TryGetValue(pagePath, out var content))
            {
                findings.Add($"{concept.Name} has no rendered concept page.");
                continue;
            }

            foreach (var evidence in records
                .Where(record => record.From.Type == concept || record.To.Type == concept)
                .Select(record => record.Evidence)
                .Distinct())
            {
                var link = $"[{evidence.Name}](../Evidence/README.md#{EvidenceModel.AnchorOf(evidence.Name)})";
                if (!content.Contains(link, StringComparison.Ordinal))
                {
                    findings.Add($"{concept.Name} omits the evidence link {link}.");
                }
            }
        }

        Assert.True(findings.Count == 0, string.Join(Environment.NewLine, findings));
    }

    [Fact]
    public void EveryEvidenceAnchor_IsUniqueAndResolvesFromGeneratedEvidenceLinks()
    {
        var reports = EvidenceModel.Reports(Baseline.Value);
        var anchors = new HashSet<string>(StringComparer.Ordinal);
        var findings = new List<string>();

        foreach (var report in reports)
        {
            var anchor = EvidencePage.AnchorOf(report);
            if (string.IsNullOrWhiteSpace(anchor))
            {
                findings.Add($"{report.ShortName} has an empty evidence anchor.");
                continue;
            }

            if (!anchors.Add(anchor))
            {
                findings.Add($"{report.ShortName} duplicates evidence anchor `{anchor}`.");
            }
        }

        var evidenceLink = new Regex(@"\]\(\.\./Evidence/README\.md#(?<anchor>[^)\s]+)\)", RegexOptions.Compiled);
        foreach (var page in ConceptPages.Render())
        {
            foreach (Match match in evidenceLink.Matches(page.Content))
            {
                var anchor = match.Groups["anchor"].Value;
                if (!anchors.Contains(anchor))
                {
                    findings.Add($"{page.RelativePath} links missing evidence anchor `{anchor}`.");
                }
            }
        }

        var rendered = EvidencePage.Render();
        var internalLink = new Regex(@"\]\(#(?<anchor>[^)\s]+)\)", RegexOptions.Compiled);
        foreach (Match match in internalLink.Matches(rendered))
        {
            var anchor = match.Groups["anchor"].Value;
            if (!anchors.Contains(anchor))
            {
                findings.Add($"Evidence page links missing internal anchor `{anchor}`.");
            }
        }

        var architectureAnchors = new HashSet<string>(StringComparer.Ordinal);
        foreach (var section in EvidenceModel.ArchitectureSections)
        {
            if (string.IsNullOrWhiteSpace(section.Anchor))
            {
                findings.Add($"Architecture evidence section `{section.Heading}` has an empty anchor.");
                continue;
            }

            if (!architectureAnchors.Add(section.Anchor))
            {
                findings.Add($"Architecture evidence section `{section.Heading}` duplicates anchor `{section.Anchor}`.");
            }
        }

        var architectureLink = new Regex(@"\]\(\.\./\.\./\.\./ARCHITECTURE-EVIDENCE\.md#(?<anchor>[^)\s]+)\)", RegexOptions.Compiled);
        foreach (Match match in architectureLink.Matches(rendered))
        {
            var anchor = match.Groups["anchor"].Value;
            if (!architectureAnchors.Contains(anchor))
            {
                findings.Add($"Evidence page links missing architecture evidence anchor `{anchor}`.");
            }
        }

        Assert.True(findings.Count == 0, string.Join(Environment.NewLine, findings));
    }

    [Fact]
    public void RenderedEvidence_MatchesTheCode()
    {
        var expected = EvidencePage.Render(Baseline.Value);

        Assert.Equal(expected, EvidencePage.Render());
    }
}
