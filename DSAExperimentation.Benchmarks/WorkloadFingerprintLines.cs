using BenchmarkDotNet.Configs;
using BenchmarkDotNet.Running;

using DSAExperimentation.Benchmarks.Catalog;

namespace DSAExperimentation.Benchmarks;

// Every hand-written benchmark's realized-workload fingerprint: the class, its parameters, the
// [GlobalSetup] methods those parameters run, and the fingerprint they built. One line per distinct
// preparation, not per arm, because two arms prepared by the same setups receive the same instance -
// and the item asks for each class and parameter combination. It is the enumerator behind the
// `workload-fingerprints` verb, kept apart from the verb so each file has one subject.
internal static class WorkloadFingerprintLines
{
    internal const char ColumnSeparator = '\t';
    internal const char ParameterSeparator = ',';

    // Types are walked in name order, and BenchmarkDotNet's own case order within a type is
    // deterministic, so two processes' files line up without either depending on reflection order.
    internal static IEnumerable<string> All(IReadOnlyList<Type> types, ManualConfig config) =>
        types.SelectMany(type => LinesOf(type, config));

    // A generated catalog class is left out: its fingerprint is the committed catalog's kept cases,
    // which no setup or process can change, so the cross-process question is the hand-written ones'.
    internal static IEnumerable<Type> Types() =>
        typeof(BenchmarkConfig).Assembly.GetTypes()
            .Where(type => type is { IsClass: true, IsAbstract: false, ContainsGenericParameters: false })
            .Where(type => type.GetMethods().Any(method => method.IsDefined(typeof(BenchmarkAttribute), inherit: false)))
            .Where(type => !typeof(ICatalogBenchmarks).IsAssignableFrom(type))
            .OrderBy(type => type.FullName, StringComparer.Ordinal);

    internal static string LineOf(BenchmarkCase benchmarkCase) =>
        string.Join(
            ColumnSeparator,
            benchmarkCase.Descriptor.Type.FullName ?? benchmarkCase.Descriptor.Type.Name,
            ParametersOf(benchmarkCase),
            WorkloadFingerprint.PreparationOf(benchmarkCase),
            WorkloadFingerprint.Of(benchmarkCase));

    internal static string ParametersOf(BenchmarkCase benchmarkCase) =>
        string.Join(
            ParameterSeparator,
            benchmarkCase.Parameters.Items.Select(parameter => $"{parameter.Name}={parameter.Value}"));

    private static IEnumerable<string> LinesOf(Type type, ManualConfig config) =>
        BenchmarkConverter.TypeToBenchmarks(type, config).BenchmarksCases
            .GroupBy(PreparationKey)
            .Select(preparation => LineOf(preparation.First()));

    // A class's parameters and the setups they run, which together decide what an instance is prepared with; the
    // retained-size lines group by it too.
    internal static string PreparationKey(BenchmarkCase benchmarkCase) =>
        $"{ParametersOf(benchmarkCase)}{ColumnSeparator}{WorkloadFingerprint.PreparationOf(benchmarkCase)}";
}
