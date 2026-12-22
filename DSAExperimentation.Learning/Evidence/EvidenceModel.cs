using System.Globalization;
using System.Reflection;

using DSAExperimentation.Benchmarks;

using DSAExperimentation.Learning.Index;
using DSAExperimentation.Learning.Model;

namespace DSAExperimentation.Learning.Evidence;

// The unified evidence model (ARCHITECTURE 21.4, 21.5): the three measurement sources the repository
// keeps apart - declared experiment configurations with their MeasuredRun/Standing/Metrics, the
// baseline table's measured rows and conditions, and the architecture evidence's generated-code and
// run observations - are joined per evidence class so a concept page can point from a specialization
// record to its exact experiments and conditions, even when baseline.tsv has no measured row yet.
internal sealed record BenchmarkParameterEvidence(string Name, string Type, IReadOnlyList<string> Values);

internal sealed record BenchmarkArmEvidence(string Name, bool Baseline);

internal sealed record BenchmarkClassEvidence(
    string Name,
    string FullName,
    IReadOnlyList<BenchmarkArmEvidence> Arms,
    IReadOnlyList<BenchmarkParameterEvidence> Parameters);

internal sealed record ArchitectureEvidenceSection(string Heading, string Anchor, string Text);

internal sealed record EvidenceClassReport(
    string EvidenceClass,
    string ShortName,
    IReadOnlyList<SpecializationRecord> Records,
    IReadOnlyList<DeclaredFamilyExport> Families,
    IReadOnlyList<DeclaredConfigurationExport> Configurations,
    BenchmarkClassEvidence? Benchmark,
    IReadOnlyList<BaselineMeasurementRow> BaselineRows,
    IReadOnlyList<ArchitectureEvidenceSection> ArchitectureSections);

internal static partial class EvidenceModel
{
    private static readonly Lazy<IReadOnlyList<ArchitectureEvidenceSection>> ArchitectureSectionsCache =
        new(() => ArchitectureEvidence.Read(ArchitectureEvidencePathIn(Repository.Root())));

    private static readonly Lazy<IReadOnlyList<SpecializationRecord>> AllRecords =
        new(() => [.. ConceptSet.TypesIn(typeof(Concept).Assembly).SelectMany(ConceptSet.SpecializationRecordsOf)]);

    internal static string ArchitectureEvidencePathIn(string root) =>
        Path.Combine(root, "ARCHITECTURE-EVIDENCE.md");

    // Every evidence class named by a specialization record, plus every benchmark class measured in
    // baseline.tsv, each joined to its declarations, arms, workload dimensions, rows and sections.
    internal static IReadOnlyList<EvidenceClassReport> Reports(BaselineMeasurements measurements)
    {
        var families = DeclaredConfigurations.Families();
        var typesByFullName = new Dictionary<string, Type>(StringComparer.Ordinal);

        foreach (var record in AllRecords.Value)
        {
            typesByFullName[record.Evidence.FullName ?? record.Evidence.Name] = record.Evidence;
        }

        foreach (var className in measurements.Rows.Select(row => ClassOf(row.Arm)).Distinct(StringComparer.Ordinal))
        {
            if (typesByFullName.ContainsKey(className))
            {
                continue;
            }

            if (BenchmarkAssembly.GetType(className) is { } benchmarkType)
            {
                typesByFullName[className] = benchmarkType;
            }
        }

        foreach (var family in families)
        {
            foreach (var benchmarkName in new[] { family.Benchmark, family.SecondBenchmark }.Where(name => name is not null))
            {
                if (BenchmarkTypeNamed(benchmarkName!) is { } benchmarkType)
                {
                    typesByFullName[benchmarkType.FullName ?? benchmarkType.Name] = benchmarkType;
                }
            }
        }

        return
        [
            .. typesByFullName.Values
                .OrderBy(type => type.FullName, StringComparer.Ordinal)
                .Select(type => ReportOf(type, measurements, families)),
        ];
    }

    internal static EvidenceClassReport ReportOf(Type evidenceType, BaselineMeasurements measurements) =>
        ReportOf(evidenceType, measurements, DeclaredConfigurations.Families());

    private static EvidenceClassReport ReportOf(
        Type evidenceType,
        BaselineMeasurements measurements,
        IReadOnlyList<DeclaredFamilyExport> families)
    {
        var fullName = evidenceType.FullName ?? evidenceType.Name;
        var records = AllRecords.Value.Where(record => record.Evidence == evidenceType).ToList();
        var declaredFamilies = families
            .Where(family => string.Equals(family.Benchmark, evidenceType.Name, StringComparison.Ordinal)
                || string.Equals(family.SecondBenchmark, evidenceType.Name, StringComparison.Ordinal))
            .ToList();
        var configurations = declaredFamilies.SelectMany(family => family.Configurations).ToList();
        var rows = measurements.Rows
            .Where(row => row.Arm.StartsWith(fullName + ".", StringComparison.Ordinal))
            .ToList();
        var sections = ArchitectureSectionsCache.Value
            .Where(section => section.Text.Contains(evidenceType.Name, StringComparison.Ordinal))
            .ToList();

        return new EvidenceClassReport(
            fullName,
            evidenceType.Name,
            records,
            declaredFamilies,
            configurations,
            BenchmarkClassEvidenceOf(evidenceType),
            rows,
            sections);
    }

    internal static string AnchorOf(EvidenceClassReport report) => AnchorOf(report.ShortName);

    internal static string AnchorOf(string shortName) => Slug(shortName);

    internal static BenchmarkClassEvidence? BenchmarkClassEvidenceOf(Type type)
    {
        if (type.IsAbstract || !type.IsClass)
        {
            return null;
        }

        var arms = type
            .GetMethods(BindingFlags.Public | BindingFlags.Instance)
            .Where(method => HasAttribute(method, "BenchmarkDotNet.Attributes.BenchmarkAttribute"))
            .OrderBy(method => method.MetadataToken)
            .Select(method => new BenchmarkArmEvidence(method.Name, IsBaseline(method)))
            .ToList();
        var parameters = new List<BenchmarkParameterEvidence>();

        foreach (var property in type.GetProperties(BindingFlags.Public | BindingFlags.Instance))
        {
            if (ParamValues(property.GetCustomAttributesData()) is { } values)
            {
                parameters.Add(new BenchmarkParameterEvidence(property.Name, property.PropertyType.Name, values));
            }
        }

        foreach (var field in type.GetFields(BindingFlags.Public | BindingFlags.Instance))
        {
            if (ParamValues(field.GetCustomAttributesData()) is { } values)
            {
                parameters.Add(new BenchmarkParameterEvidence(field.Name, field.FieldType.Name, values));
            }
        }

        return new BenchmarkClassEvidence(type.Name, type.FullName ?? type.Name, arms, parameters);
    }

    private static bool HasAttribute(MemberInfo member, string attributeFullName) =>
        member.GetCustomAttributesData().Any(data => data.AttributeType.FullName == attributeFullName);

    private static bool IsBaseline(MethodInfo method) =>
        method.GetCustomAttributesData()
            .Where(data => data.AttributeType.FullName == "BenchmarkDotNet.Attributes.BenchmarkAttribute")
            .SelectMany(data => data.NamedArguments)
            .Any(named => named.MemberName == "Baseline" && named.TypedValue.Value is true);

    private static IReadOnlyList<string>? ParamValues(IEnumerable<CustomAttributeData> attributes)
    {
        foreach (var attribute in attributes.Where(data => data.AttributeType.FullName == "BenchmarkDotNet.Attributes.ParamsAttribute"))
        {
            if (attribute.ConstructorArguments.Count == 0)
            {
                return [];
            }

            var argument = attribute.ConstructorArguments[0];

            if (argument.Value is IEnumerable<CustomAttributeTypedArgument> values)
            {
                return [.. values.Select(FormatArgument)];
            }

            return [FormatArgument(argument)];
        }

        return null;
    }

    private static string FormatArgument(CustomAttributeTypedArgument argument)
    {
        if (argument.Value is null)
        {
            return "null";
        }

        if (argument.ArgumentType.IsEnum)
        {
            return Enum.ToObject(argument.ArgumentType, argument.Value).ToString() ?? argument.Value.ToString() ?? string.Empty;
        }

        if (argument.Value is string text)
        {
            return text;
        }

        return Convert.ToString(argument.Value, CultureInfo.InvariantCulture) ?? string.Empty;
    }

    private static string ClassOf(string arm)
    {
        var lastDot = arm.LastIndexOf('.');

        return lastDot < 0 ? arm : arm[..lastDot];
    }

    private static string Slug(string text)
    {
        var builder = new System.Text.StringBuilder();

        foreach (var character in text.ToLowerInvariant())
        {
            if (char.IsLetterOrDigit(character) || character == '-')
            {
                builder.Append(character);
            }
            else if (character == ' ' && builder.Length > 0 && builder[^1] != '-')
            {
                builder.Append('-');
            }
        }

        return builder.ToString().Trim('-');
    }

    private static Assembly BenchmarkAssembly => typeof(LibraryReach).Assembly;

    private static Type? BenchmarkTypeNamed(string name) =>
        BenchmarkAssembly.GetTypes().FirstOrDefault(type => string.Equals(type.Name, name, StringComparison.Ordinal));

    internal static IReadOnlyList<ArchitectureEvidenceSection> ArchitectureSections => ArchitectureSectionsCache.Value;
}

internal static class ArchitectureEvidence
{
    internal static IReadOnlyList<ArchitectureEvidenceSection> Read(string path)
    {
        if (!File.Exists(path))
        {
            return [];
        }

        var sections = new List<ArchitectureEvidenceSection>();
        var heading = string.Empty;
        var body = new System.Text.StringBuilder();

        void Flush()
        {
            if (heading.Length > 0)
            {
                sections.Add(new ArchitectureEvidenceSection(heading, EvidenceModel.AnchorOf(heading), body.ToString()));
            }

            body.Clear();
        }

        foreach (var line in File.ReadLines(path))
        {
            if (line.StartsWith("## ", StringComparison.Ordinal))
            {
                Flush();
                heading = line[3..].Trim();
                body.AppendLine(line);
                continue;
            }

            if (heading.Length > 0)
            {
                body.AppendLine(line);
            }
        }

        Flush();
        return sections;
    }
}
