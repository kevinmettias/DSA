using System.Reflection;

using BenchmarkDotNet.Attributes;
using BenchmarkDotNet.Parameters;
using BenchmarkDotNet.Running;

using DSAExperimentation.Benchmarks.Catalog;

namespace DSAExperimentation.Benchmarks;

// The realized half of a workload's identity (ARCHITECTURE 21.5): a hash of the logical input the
// timed code actually receives once its [GlobalSetup] has run, carried in the Workload column beside
// the specification. Two classes can share a specification and build different inputs - a draw
// ordered by a per-process hash, for example - so the specification alone does not identify what a
// measurement timed. A generated catalog class's input is its kept cases' texts, read through its own
// ICatalogBenchmarks implementation rather than restating the generator's kept-case rule; a
// hand-written class's is a structural hash of its fields after setup (FingerprintWalk).
internal static class WorkloadFingerprint
{
    internal const string ErrorMarker = "error";
    internal const string UnwalkableMarker = "unwalkable";

    private const BindingFlags InstanceMembers = BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic;
    private const BindingFlags StaticMembers = BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic;
    private const BindingFlags AnySetup = BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Instance | BindingFlags.Static | BindingFlags.DeclaredOnly;

    // A column must never take a report down, so a workload that cannot be built or walked states
    // why it has no fingerprint instead of throwing; the fingerprint test lists every such class.
    public static string Of(BenchmarkCase benchmarkCase)
    {
        object instance;

        try
        {
            instance = Prepare(benchmarkCase);
        }
        catch (Exception exception) when (exception is not OutOfMemoryException)
        {
            return $"{ErrorMarker}:{exception.GetType().Name}";
        }

        try
        {
            return instance is ICatalogBenchmarks catalog
                ? CatalogOf(catalog, benchmarkCase.Descriptor.WorkloadMethod)
                : FingerprintWalk.Of(instance);
        }
        catch (Exception exception) when (exception is not OutOfMemoryException)
        {
            return $"{UnwalkableMarker}:{exception.GetType().Name}";
        }
    }

    private static string CatalogOf(ICatalogBenchmarks catalog, MethodInfo arm)
    {
        var cases = catalog.CasesOf(arm.Name);
        var hash = new WorkloadHash();

        hash.Add(cases.Count);

        foreach (var catalogCase in cases)
        {
            hash.Add(catalogCase.Inputs.Count);

            foreach (var input in catalogCase.Inputs)
            {
                hash.Add(input);
            }
        }

        return hash.Text;
    }

    // The harness as BenchmarkDotNet hands it to a global setup: a fresh instance, its [Params] and
    // [Arguments] assigned, then every [GlobalSetup] that targets the arm. The retained-size lines
    // prepare their instances through it too.
    internal static object Prepare(BenchmarkCase benchmarkCase)
    {
        var type = benchmarkCase.Descriptor.Type;
        var instance = Activator.CreateInstance(type)
            ?? throw new InvalidOperationException($"{type.Name} could not be constructed for its workload fingerprint.");

        foreach (var parameter in benchmarkCase.Parameters.Items)
        {
            Assign(instance, type, parameter);
        }

        foreach (var setup in GlobalSetupsOf(type, benchmarkCase.Descriptor.WorkloadMethod.Name))
        {
            setup.Invoke(setup.IsStatic ? null : instance, BindingFlags.DoNotWrapExceptions, binder: null, parameters: null, culture: null);
        }

        return instance;
    }

    private static void Assign(object instance, Type type, ParameterInstance parameter)
    {
        if (type.GetProperty(parameter.Name, InstanceMembers) is { } property)
        {
            property.SetValue(instance, parameter.Value);
        }
        else if (type.GetField(parameter.Name, InstanceMembers) is { } field)
        {
            field.SetValue(instance, parameter.Value);
        }
        else if (type.GetProperty(parameter.Name, StaticMembers) is { } staticProperty)
        {
            staticProperty.SetValue(obj: null, parameter.Value);
        }
        else if (type.GetField(parameter.Name, StaticMembers) is { } staticField)
        {
            staticField.SetValue(obj: null, parameter.Value);
        }

        // An [Arguments] value has no member: BenchmarkDotNet passes it to the arm, not the harness.
    }

    // The [GlobalSetup] methods this arm runs, by name: two arms whose sets are equal are prepared
    // identically, so the fingerprint test needs each distinct preparation once.
    internal static string PreparationOf(BenchmarkCase benchmarkCase) =>
        string.Join(
            "+",
            GlobalSetupsOf(benchmarkCase.Descriptor.Type, benchmarkCase.Descriptor.WorkloadMethod.Name)
                .Select(method => method.Name));

    private static IEnumerable<MethodInfo> GlobalSetupsOf(Type type, string arm) =>
        type.GetMethods(AnySetup)
            .Where(method => method.GetCustomAttribute<GlobalSetupAttribute>() is { } setup
                && (setup.Targets.Length == 0 || setup.Targets.Contains(arm, StringComparer.Ordinal)))
            .OrderBy(method => method.MetadataToken);
}
