using DSAExperimentation.Experiments.Declarations;

using DSAExperimentation.Learning.Model;

namespace DSAExperimentation.Learning.Index;

// Phase 5's declarations as the Learning project reads them (P5.4): each family's contract, law suite and
// benchmark, each configuration's closed type, rung, role, status and measurement evidence, and each
// configuration the family names but has not built, with its reason. The declaration assembly is the
// authority; this projection adds nothing, and a configuration claiming Measured must name its run and
// standing before either the index or the coverage page accepts it.
internal sealed record DeclaredFamilyExport(
    string Declaration,
    string Name,
    string Contract,
    string? LawSuite,
    string? Benchmark,
    string? SecondBenchmark,
    string? Incomparable,
    IReadOnlyList<DeclaredConfigurationExport> Configurations,
    IReadOnlyList<UnbuiltConfigurationExport> Unbuilt);

internal sealed record UnbuiltConfigurationExport(
    string Name,
    string Identity,
    Rung Rung,
    ConfigurationRole Role,
    ConfigurationStatus Status,
    string Reason)
{
    /// <summary>Refuses a status only a built configuration has, and a missing reason.</summary>
    public void RequireUnbuilt()
    {
        if (Status is not (ConfigurationStatus.Possible or ConfigurationStatus.Compatible or ConfigurationStatus.Excluded))
        {
            throw new InvalidOperationException($"{Identity} is declared unbuilt with the status {Status}, which only a built configuration has.");
        }

        if (string.IsNullOrWhiteSpace(Reason))
        {
            throw new InvalidOperationException($"{Identity} is declared unbuilt without a reason.");
        }
    }
}

internal sealed record DeclaredConfigurationExport(
    string Family,
    string Declaration,
    string Name,
    string Identity,
    string ClosedType,
    Rung Rung,
    ConfigurationRole Role,
    ConfigurationStatus Status,
    string? MeasuredRun,
    MeasurementStanding? MeasuredStanding,
    MeasurementMetric MeasuredMetrics,
    bool Benchmarked,
    bool Baseline,
    bool Comparable,
    string? Reason)
{
    /// <summary>Refuses measurement evidence that disagrees with the declared status.</summary>
    public void RequireMeasurementConsistent()
    {
        var measured = Status == ConfigurationStatus.Measured;
        var namesEvidence = !string.IsNullOrWhiteSpace(MeasuredRun) && MeasuredStanding is not null;
        var namesMetrics = MeasuredMetrics != MeasurementMetric.None;
        var anyEvidence = MeasuredRun is not null || MeasuredStanding is not null || namesMetrics;

        if (measured && (!namesEvidence || !namesMetrics))
        {
            throw new InvalidOperationException($"{Identity} is declared Measured without naming its run, standing and metric.");
        }

        if (!measured && anyEvidence)
        {
            throw new InvalidOperationException($"{Identity} names measurement evidence but is not declared Measured.");
        }
    }
}

internal static class DeclaredConfigurations
{
    internal const string StatusKind = "configuration status";
    internal const string RungKind = "configuration rung";
    internal const string RoleKind = "configuration role";
    internal const string MeasuredRunKind = "configuration measured run";
    internal const string MeasurementStandingKind = "configuration measurement standing";
    internal const string MeasuredMetricsKind = "configuration measured metrics";
    internal const string UnbuiltReasonKind = "configuration unbuilt reason";
    internal const string TemplateKind = "configuration template";
    internal const string TemplateRungKind = "configuration template rung";
    internal const string DimensionKind = "configuration dimension";

    private const string SourcePrefix = "experiment declaration: ";

    // Every declared family, projected from the declaration assembly in its declaration order.
    internal static IReadOnlyList<DeclaredFamilyExport> Families() =>
        [.. FamilyDeclarations.All.Select(ExportOf)];

    // One row per configuration for each of status, rung and role, plus the run and standing of a
    // configuration that claims Measured, and the reason of one not built. A measured claim without its run
    // and standing is refused by the projection, and so is an unbuilt one without its reason.
    internal static IReadOnlyList<IndexRow> Rows(IEnumerable<DeclaredFamilyExport> families)
    {
        var rows = new List<IndexRow>();

        foreach (var family in families)
        {
            var source = SourcePrefix + family.Declaration;

            foreach (var configuration in family.Configurations)
            {
                configuration.RequireMeasurementConsistent();
                rows.Add(Fact(configuration, StatusKind, configuration.Status.ToString(), source));
                rows.Add(Fact(configuration, RungKind, configuration.Rung.ToString(), source));
                rows.Add(Fact(configuration, RoleKind, configuration.Role.ToString(), source));

                if (configuration.Status == ConfigurationStatus.Measured)
                {
                    rows.Add(Fact(configuration, MeasuredRunKind, configuration.MeasuredRun!, source));
                    rows.Add(Fact(configuration, MeasurementStandingKind, configuration.MeasuredStanding!.Value.ToString(), source));
                    rows.Add(Fact(configuration, MeasuredMetricsKind, configuration.MeasuredMetrics.ToString(), source));
                }

                if (StrategyDimensionDeclarations.Configurations.FirstOrDefault(entry =>
                        entry.Family.FullName == configuration.Family && entry.Configuration == configuration.Name) is { } modeled)
                {
                    var template = StrategyDimensionDeclarations.TemplatesOf(modeled.Family).Single(candidate => candidate.Name == modeled.Template);
                    rows.Add(Fact(configuration, TemplateKind, template.Name, source));
                    rows.Add(Fact(configuration, TemplateRungKind, template.Rung.ToString(), source));

                    foreach (var selection in modeled.Selections)
                    {
                        rows.Add(Fact(configuration, DimensionKind, $"{selection.Dimension}={selection.Realization}", source));
                    }
                }
            }

            foreach (var unbuilt in family.Unbuilt)
            {
                unbuilt.RequireUnbuilt();
                rows.Add(Fact(unbuilt.Identity, StatusKind, unbuilt.Status.ToString(), source));
                rows.Add(Fact(unbuilt.Identity, RungKind, unbuilt.Rung.ToString(), source));
                rows.Add(Fact(unbuilt.Identity, RoleKind, unbuilt.Role.ToString(), source));
                rows.Add(Fact(unbuilt.Identity, UnbuiltReasonKind, unbuilt.Reason, source));
            }
        }

        return rows;
    }

    private static IndexRow Fact(
        DeclaredConfigurationExport configuration,
        string kind,
        string value,
        string source) =>
        Fact(configuration.Identity, kind, value, source);

    private static IndexRow Fact(string identity, string kind, string value, string source) =>
        new(new IndexEnds(identity, value), kind, EvidenceClass.Declared, source);

    private static DeclaredFamilyExport ExportOf(DeclaredFamily family)
    {
        var declaration = TypeIdentity.Of(family.Declaration);

        return new DeclaredFamilyExport(
            declaration,
            family.Declaration.Name,
            DisplayNameOf(family.Facts.Contract),
            family.Facts.LawSuite,
            family.Facts.Benchmark,
            family.Facts.SecondBenchmark,
            family.Facts.Incomparable,
            [
                .. family.Configurations.Select(configuration => new DeclaredConfigurationExport(
                    declaration,
                    family.Declaration.Name,
                    configuration.Name,
                    $"{declaration}.{configuration.Name}",
                    DisplayNameOf(configuration.ClosedType),
                    configuration.Facts.Rung,
                    configuration.Facts.Role,
                    configuration.Facts.Status,
                    configuration.Facts.MeasuredRun,
                    configuration.Facts.MeasuredStanding == MeasurementStanding.None ? null : configuration.Facts.MeasuredStanding,
                    configuration.Facts.MeasuredMetrics,
                    configuration.Facts.Benchmarked,
                    configuration.Facts.Baseline,
                    configuration.Facts.Comparable,
                    configuration.Facts.Reason)),
            ],
            [
                .. family.Unbuilt.Select(unbuilt => new UnbuiltConfigurationExport(
                    unbuilt.Name, $"{declaration}.{unbuilt.Name}", unbuilt.Rung, unbuilt.Role, unbuilt.Status, unbuilt.Reason)),
            ]);
    }

    // A readable C# type name for the human-facing coverage page, with generic arguments written as
    // <...> rather than metadata's bracketed assembly-qualified form.
    private static string DisplayNameOf(Type type)
    {
        if (type.IsGenericParameter)
        {
            return type.Name;
        }

        var prefix = type.DeclaringType is { } declaring
            ? DisplayNameOf(declaring) + "."
            : type.Namespace is { Length: > 0 } space
                ? space + "."
                : string.Empty;
        var name = type.Name;

        if (!type.IsGenericType)
        {
            return prefix + name;
        }

        var tick = name.IndexOf('`');

        if (tick >= 0)
        {
            name = name[..tick];
        }

        var arguments = string.Join(", ", type.GetGenericArguments().Select(DisplayNameOf));

        return $"{prefix}{name}<{arguments}>";
    }
}
