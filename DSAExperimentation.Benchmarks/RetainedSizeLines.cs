using System.Reflection;
using System.Runtime.CompilerServices;

using BenchmarkDotNet.Configs;
using BenchmarkDotNet.Running;

namespace DSAExperimentation.Benchmarks;

// Every field's retained size for named benchmark classes (ARCHITECTURE 21.14): one line per class, parameter
// combination and field - the class, its parameters, the field and the bytes that field alone holds (RetainedSize).
// Each reading of a field takes an instance prepared for it alone, through the setups BenchmarkDotNet runs, since
// clearing cannot be undone. A field with no heap behind it - a number, an enumeration, the property behind a parameter - is
// left out. It is the enumerator behind the `retained` verb, kept apart from the verb so each file has one subject.
internal static class RetainedSizeLines
{
    private const BindingFlags DeclaredInstanceFields =
        BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.DeclaredOnly;

    internal static IEnumerable<string> All(IReadOnlyList<Type> types, ManualConfig config) =>
        types.SelectMany(type => LinesOf(type, config));

    // The fields a prepared instance of a class can hold heap through, in declaration order.
    internal static IEnumerable<FieldInfo> FieldsOf(Type type) =>
        type.GetFields(DeclaredInstanceFields)
            .Where(field => !field.IsDefined(typeof(CompilerGeneratedAttribute), inherit: false))
            .Where(field => field.FieldType is { IsPrimitive: false, IsEnum: false })
            .OrderBy(field => field.MetadataToken);

    private static IEnumerable<string> LinesOf(Type type, ManualConfig config) =>
        BenchmarkConverter.TypeToBenchmarks(type, config).BenchmarksCases
            .GroupBy(WorkloadFingerprintLines.PreparationKey)
            .SelectMany(preparation => LinesOf(preparation.First()));

    private static IEnumerable<string> LinesOf(BenchmarkCase benchmarkCase) =>
        FieldsOf(benchmarkCase.Descriptor.Type).Select(field => LineOf(benchmarkCase, field));

    private static string LineOf(BenchmarkCase benchmarkCase, FieldInfo field)
    {
        var bytes = RetainedSize.ExclusiveBytes(() => WorkloadFingerprint.Prepare(benchmarkCase), field);

        return string.Join(
            WorkloadFingerprintLines.ColumnSeparator,
            benchmarkCase.Descriptor.Type.FullName ?? benchmarkCase.Descriptor.Type.Name,
            WorkloadFingerprintLines.ParametersOf(benchmarkCase),
            field.Name,
            bytes);
    }
}
