using System.Globalization;
using System.Reflection;

using BenchmarkDotNet.Columns;
using BenchmarkDotNet.Parameters;
using BenchmarkDotNet.Reports;
using BenchmarkDotNet.Running;

using DSAExperimentation.Benchmarks.Catalog;
using DSAExperimentation.LeetCode.Catalog;
using DSAExperimentation.LeetCode.Harness;

namespace DSAExperimentation.Benchmarks;

// What builds a benchmark's workload, stated as a fact the report carries rather than one a reader
// infers from a name (ARCHITECTURE 21.5). A generated catalog class's workload is its question's
// catalog snapshot - the slug and how many cases the snapshot holds, read from the solution type's
// LeetCodeQuestion attribute and the catalog, never from a run. A hand-written class's is its
// [Params] values and every constant it declares, in declaration order and with their declared
// values; which constant seeds a draw is not a fact a name settles, so every constant is part of
// the specification. It reads the benchmark type and the case's parameters only: it runs no setup
// and no arm, and adds nothing inside a timed method.
internal sealed class WorkloadColumn : IColumn
{
    private const string CatalogMarker = "catalog";
    private const string ConstantMarker = "const";
    private const string NoWorkload = "none";
    private const string DeclaredSeparator = "; ";
    private const string ItemSeparator = ", ";
    private const string Marker = "Workload";

    public static WorkloadColumn Instance { get; } = new();

    public string Id => ColumnName;

    public string ColumnName => Marker;

    // Custom, so the table places it after the measured columns rather than beside the parameters:
    // the A/B report reads every column between Method and Mean as a parameter set.
    public ColumnCategory Category => ColumnCategory.Custom;

    public int PriorityInCategory => 0;

    public bool IsNumeric => false;

    public UnitType UnitType => UnitType.Dimensionless;

    public bool AlwaysShow => true;

    public string Legend => "What builds the arm's workload.";

    public bool IsAvailable(Summary summary) => true;

    public string GetValue(Summary summary, BenchmarkCase benchmarkCase) =>
        GetValue(summary, benchmarkCase, SummaryStyle.Default);

    public string GetValue(Summary summary, BenchmarkCase benchmarkCase, SummaryStyle style) =>
        WorkloadOf(benchmarkCase);

    public bool IsDefault(Summary summary, BenchmarkCase benchmarkCase) => false;

    // The workload an arm is measured on, from the benchmark type and the case's parameters alone:
    // it runs no setup and no arm, which is why a test can state a row without running one. It stays
    // here, internal, because the IColumn entry points above cannot be called without a Summary.
    internal string WorkloadOf(BenchmarkCase benchmarkCase)
    {
        var benchmarkType = benchmarkCase.Descriptor.Type;

        return typeof(ICatalogBenchmarks).IsAssignableFrom(benchmarkType)
            ? CatalogWorkload(benchmarkType)
            : DeclaredWorkload(benchmarkType, benchmarkCase.Parameters.Items);
    }

    private static string CatalogWorkload(Type benchmarkType)
    {
        var question = CatalogColumns.QuestionOf(SolutionOf(benchmarkType));
        var cases = LeetCodeCatalog.Cases(question.TitleSlug);

        return $"{CatalogMarker} {question.TitleSlug} ({cases.Count} cases)";
    }

    // The solution a generated class times, from its own explicit ICatalogBenchmarks implementation.
    // A generated class has only the implicit parameterless constructor the generator gives it.
    private static Type SolutionOf(Type benchmarkType)
    {
        if (Activator.CreateInstance(benchmarkType) is ICatalogBenchmarks catalog)
        {
            return catalog.Solution;
        }

        throw new InvalidOperationException(
            $"{benchmarkType.Name} implements ICatalogBenchmarks, so it must have a public parameterless constructor.");
    }

    private static string DeclaredWorkload(Type benchmarkType, IReadOnlyList<ParameterInstance> parameters)
    {
        var declared = new List<string>(capacity: parameters.Count + 1);

        if (parameters.Count > 0)
        {
            declared.Add(Join(parameters.Select(parameter => $"{parameter.Name}={Format(parameter.Value)}")));
        }

        var constants = ConstantsOf(benchmarkType);

        if (constants.Count > 0)
        {
            declared.Add($"{ConstantMarker} {Join(constants)}");
        }

        return declared.Count == 0 ? NoWorkload : string.Join(DeclaredSeparator, declared);
    }

    private static List<string> ConstantsOf(Type benchmarkType) =>
        [.. benchmarkType
            .GetFields(BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Static | BindingFlags.DeclaredOnly)
            .Where(field => field.IsLiteral)
            .OrderBy(field => field.MetadataToken)
            .Select(field => $"{field.Name}={Format(field.GetRawConstantValue())}")];

    private static string Join(IEnumerable<string> parts) => string.Join(ItemSeparator, parts);

    private static string Format(object? value) => value switch
    {
        null => "null",
        IFormattable formattable => formattable.ToString(format: null, CultureInfo.InvariantCulture),
        _ => value.ToString() ?? string.Empty,
    };
}
