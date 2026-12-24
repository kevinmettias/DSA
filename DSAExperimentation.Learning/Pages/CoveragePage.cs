using System.Text;

using DSAExperimentation.Experiments.Declarations;

using DSAExperimentation.Learning.Index;

namespace DSAExperimentation.Learning.Pages;

// The per-family coverage table (ARCHITECTURE 21.15; phase 5's P5.4): generated from the experiment
// declarations, one section per family over the review's seven levels - family, contract, dimension,
// frontier, composition, experimental and discovery - with each configuration's rung, role, status,
// metric and measurement evidence. A measured configuration names its run, whether the run is
// exploratory or established, and the metric it reports; a declaration claiming Measured without all
// three is refused before a page is written. A family that names configurations it has not built gets a
// second table giving each one's reason, and no other count on the page includes them.
internal static class CoveragePage
{
    private const string Folder = "Coverage";

    private const string ReadmeFileName = "README.md";

    private const string NoMeasurement = "-";

    internal const string LinkFromGeneratedRoot = "Coverage/README.md";

    internal static string RelativePath =>
        Path.Combine(
            LearningConstants.LearningFolder,
            LearningConstants.GeneratedFolder,
            Folder,
            ReadmeFileName);

    internal static string Render() => Render(DeclaredConfigurations.Families());

    internal static string Render(IReadOnlyList<DeclaredFamilyExport> families)
    {
        var text = new StringBuilder();

        text.Append("# Experiment coverage").Append(LearningConstants.LineFeed).Append(LearningConstants.LineFeed);
        GeneratedNote.Append(text, ConceptPages.RefreshCommand);
        text.Append("Per-family coverage over the review's seven levels - family, contract, dimension, frontier,")
            .Append(LearningConstants.LineFeed);
        text.Append("composition, experimental and discovery - generated from the declarations in")
            .Append(LearningConstants.LineFeed);
        text.Append("`DSAExperimentation.Experiments`. A measured configuration names its run and whether its")
            .Append(LearningConstants.LineFeed);
        text.Append("standing is exploratory or established under ARCHITECTURE 21.5.")
            .Append(LearningConstants.LineFeed).Append(LearningConstants.LineFeed);

        foreach (var family in families)
        {
            AppendFamily(text, family);
        }

        text.Append("The concept index: [the concept index](../README.md).")
            .Append(LearningConstants.LineFeed);

        return text.ToString();
    }

    private static void AppendFamily(StringBuilder text, DeclaredFamilyExport family)
    {
        foreach (var configuration in family.Configurations)
        {
            configuration.RequireMeasurementConsistent();
        }

        foreach (var unbuilt in family.Unbuilt)
        {
            unbuilt.RequireUnbuilt();
        }

        text.Append("## ").Append(family.Name).Append(LearningConstants.LineFeed).Append(LearningConstants.LineFeed);
        text.Append("| Level | Coverage |").Append(LearningConstants.LineFeed);
        text.Append("| --- | --- |").Append(LearningConstants.LineFeed);
        var templates = TemplatesOf(family);

        AppendRow(text, "Family", FamilyCoverage(family));
        AppendRow(text, "Contract", ContractCoverage(family));
        AppendRow(text, "Dimension", DimensionCoverage(family, templates));
        AppendRow(text, "Frontier", FrontierCoverage(family.Configurations, templates));
        AppendRow(text, "Composition", CompositionCoverage(family, templates));
        AppendRow(text, "Experimental", ExperimentalCoverage(family.Configurations));
        AppendRow(text, "Discovery", DiscoveryCoverage(family));
        text.Append(LearningConstants.LineFeed);

        AppendConfigurations(text, family);
        text.Append(LearningConstants.LineFeed);
        AppendUnbuilt(text, family.Unbuilt);
    }

    private static void AppendRow(StringBuilder text, string level, string coverage) =>
        text.Append("| ").Append(level).Append(" | ").Append(coverage).Append(" |").Append(LearningConstants.LineFeed);

    private static string FamilyCoverage(DeclaredFamilyExport family) =>
        $"{family.Configurations.Count} configurations: {string.Join(", ", family.Configurations.Select(configuration => configuration.Name))}";

    private static string ContractCoverage(DeclaredFamilyExport family)
    {
        var suite = family.LawSuite is { } lawSuite ? $"`{lawSuite}`" : "none";

        return $"`{family.Contract}` - law suite {suite}";
    }

    private static IReadOnlyList<ImplementationTemplate> TemplatesOf(DeclaredFamilyExport family) =>
        [.. StrategyDimensionDeclarations.Templates.Where(template => template.Family.FullName == family.Declaration)];

    private static string DimensionCoverage(DeclaredFamilyExport family, IReadOnlyList<ImplementationTemplate> templates)
    {
        if (templates.Count == 0)
        {
            return "strategy dimensions not yet modeled";
        }

        var dimensions = templates
            .SelectMany(template => template.Dimensions)
            .GroupBy(dimension => dimension.Dimension)
            .OrderBy(group => group.Key)
            .Select(group => $"{group.Key} ({string.Join(", ", group.GroupBy(dimension => dimension.State).OrderBy(state => state.Key).Select(state => $"{state.Key} {state.Count()}"))})");
        var selections = family.Configurations.Sum(configuration => ConfigurationOf(family, configuration.Name)?.Selections.Count ?? 0);

        return $"templates {templates.Count}: {string.Join("; ", dimensions)}; selections {selections}";
    }

    private static string FrontierCoverage(
        IReadOnlyList<DeclaredConfigurationExport> configurations,
        IReadOnlyList<ImplementationTemplate> templates)
    {
        var rungs = Counts(
            configurations.Select(configuration => configuration.Rung).OrderBy(rung => (int)rung),
            rung => $"{(int)rung} {rung}");

        if (templates.Count == 0)
        {
            return "rungs: " + rungs;
        }

        var templateRungs = Counts(
            templates.Select(template => template.Rung).OrderBy(rung => (int)rung),
            rung => $"{(int)rung} {rung}");

        return $"configuration rungs: {rungs}; template rungs: {templateRungs}";
    }

    private static string CompositionCoverage(DeclaredFamilyExport family, IReadOnlyList<ImplementationTemplate> templates)
    {
        if (templates.Count == 0)
        {
            return "not yet modeled";
        }

        var open = templates
            .Where(template => template.Dimensions.Any(dimension => dimension.State == ImplementationDimensionState.Open))
            .Select(template => template.Name)
            .ToList();
        var selections = family.Configurations.Count(configuration => (ConfigurationOf(family, configuration.Name)?.Selections.Count ?? 0) > 0);

        return open.Count == 0
            ? $"composed templates: none; configurations with selected realizations: {selections}"
            : $"composed templates: {open.Count} ({string.Join(", ", open)}); configurations with selected realizations: {selections}";
    }

    private static ConfigurationDimensions? ConfigurationOf(DeclaredFamilyExport family, string configuration) =>
        StrategyDimensionDeclarations.Configurations.FirstOrDefault(entry =>
            entry.Family.FullName == family.Declaration && entry.Configuration == configuration);

    private static string ExperimentalCoverage(IReadOnlyList<DeclaredConfigurationExport> configurations)
    {
        var statuses = Counts(
            configurations.Select(configuration => configuration.Status).OrderBy(status => status),
            status => status.ToString());
        var benchmarked = configurations.Count(configuration => configuration.Benchmarked);
        var baseline = configurations.FirstOrDefault(configuration => configuration.Baseline)?.Name;
        var incomparable = configurations.Count(configuration => !configuration.Comparable);
        var measured = configurations
            .Where(configuration => configuration.Status == ConfigurationStatus.Measured)
            .Select(configuration => $"{configuration.Name} ({configuration.MeasuredRun}, {configuration.MeasuredStanding}; {configuration.MeasuredMetrics})")
            .ToList();

        return $"{statuses}; benchmarked {benchmarked} of {configurations.Count}; baseline {(baseline is null ? "none" : $"`{baseline}`")}; incomparable {incomparable}; measured {(measured.Count == 0 ? "none" : string.Join(", ", measured))}";
    }

    private static string DiscoveryCoverage(DeclaredFamilyExport family)
    {
        var benchmark = family.Benchmark is { } name ? $"`{name}`" : "none";

        if (family.SecondBenchmark is { } second)
        {
            benchmark += $", `{second}`";
        }

        return $"declared by `{family.Declaration}`; benchmark {benchmark}";
    }

    private static string Counts<T>(IEnumerable<T> values, Func<T, string> label)
        where T : notnull
    {
        var counts = values
            .GroupBy(value => value)
            .Select(group => $"{label(group.Key)} ({group.Count()})")
            .ToList();

        return counts.Count == 0 ? "none" : string.Join(", ", counts);
    }

    private static void AppendUnbuilt(StringBuilder text, IReadOnlyList<UnbuiltConfigurationExport> unbuilt)
    {
        if (unbuilt.Count == 0)
        {
            return;
        }

        text.Append("### Not built").Append(LearningConstants.LineFeed).Append(LearningConstants.LineFeed);
        text.Append("| Configuration | Role | Rung | Status | Reason |").Append(LearningConstants.LineFeed);
        text.Append("| --- | --- | --- | --- | --- |").Append(LearningConstants.LineFeed);

        foreach (var configuration in unbuilt)
        {
            text.Append("| ").Append(configuration.Name)
                .Append(" | ").Append(configuration.Role)
                .Append(" | ").Append(configuration.Rung)
                .Append(" | ").Append(configuration.Status)
                .Append(" | ").Append(configuration.Reason)
                .Append(" |").Append(LearningConstants.LineFeed);
        }

        text.Append(LearningConstants.LineFeed);
    }

    private static void AppendConfigurations(StringBuilder text, DeclaredFamilyExport family)
    {
        text.Append("### Configurations").Append(LearningConstants.LineFeed).Append(LearningConstants.LineFeed);
        text.Append("| Configuration | Closed type | Role | Rung | Status | Metric | Measurement | Template | Template rung | Dimensions |").Append(LearningConstants.LineFeed);
        text.Append("| --- | --- | --- | --- | --- | --- | --- | --- | --- | --- |").Append(LearningConstants.LineFeed);

        foreach (var configuration in family.Configurations)
        {
            var metric = configuration.Status == ConfigurationStatus.Measured
                ? configuration.MeasuredMetrics.ToString()
                : NoMeasurement;
            var measurement = configuration.Status == ConfigurationStatus.Measured
                ? $"{configuration.MeasuredRun} ({configuration.MeasuredStanding})"
                : NoMeasurement;
            var configured = ConfigurationOf(family, configuration.Name);
            var template = configured is null
                ? null
                : StrategyDimensionDeclarations.TemplatesOf(configured.Family).Single(candidate => candidate.Name == configured.Template);
            var templateName = template?.Name ?? NoMeasurement;
            var templateRung = template?.Rung.ToString() ?? NoMeasurement;
            var dimensions = configured is null
                ? NoMeasurement
                : string.Join(", ", configured.Selections.Select(selection => $"{selection.Dimension}={selection.Realization}"));

            text.Append("| ").Append(configuration.Name)
                .Append(" | `").Append(configuration.ClosedType)
                .Append("` | ").Append(configuration.Role)
                .Append(" | ").Append(configuration.Rung)
                .Append(" | ").Append(configuration.Status)
                .Append(" | ").Append(metric)
                .Append(" | ").Append(measurement)
                .Append(" | ").Append(templateName)
                .Append(" | ").Append(templateRung)
                .Append(" | ").Append(dimensions)
                .Append(" |").Append(LearningConstants.LineFeed);
        }
    }
}
