using System.Reflection;
using BenchmarkDotNet.Columns;
using BenchmarkDotNet.Reports;
using BenchmarkDotNet.Running;

namespace DSAExperimentation.Benchmarks;

// The Scope column every report carries (ARCHITECTURE 17.7, 21.5): what each arm's timed region includes,
// stated beside its time. An arm states its scope itself with [BenchmarkScope], as a hand-labeled
// strategy-swap class and every generated catalog arm do; otherwise the build-time classifier's entry is
// read - the scope generated from what the arm's body calls, never from a name. An arm neither states nor
// is placed as "unstated" rather than being given a default, and BenchmarkScopeTests fails on any.
internal sealed class ScopeColumn : IColumn
{
    private const string Unstated = "unstated";
    private const string FlagSeparator = "+";

    public static ScopeColumn Instance { get; } = new();

    public string Id => "Scope";

    public string ColumnName => "Scope";

    public ColumnCategory Category => ColumnCategory.Custom;

    public int PriorityInCategory => 0;

    public bool IsNumeric => false;

    public UnitType UnitType => UnitType.Dimensionless;

    public bool AlwaysShow => true;

    public string Legend => "Which costs the timed region includes: preparation, validation, execution, output.";

    private ScopeColumn()
    {
    }

    public bool IsAvailable(Summary summary) => true;

    public bool IsDefault(Summary summary, BenchmarkCase benchmarkCase) => false;

    public string GetValue(Summary summary, BenchmarkCase benchmarkCase) =>
        TextOf(benchmarkCase.Descriptor.WorkloadMethod);

    public string GetValue(Summary summary, BenchmarkCase benchmarkCase, SummaryStyle style) =>
        GetValue(summary, benchmarkCase);

    // The arm's stated scope, or the classifier's, or "unstated". A stated scope is the arm author's, so it
    // wins over the classifier's reading of the same body.
    public static string TextOf(MethodInfo arm) =>
        ScopeOf(arm) is { } scope ? Format(scope) : Unstated;

    // The arm's scope, when it has one: its own statement first, then the build-time classifier's entry.
    public static BenchmarkScope? ScopeOf(MethodInfo arm) =>
        arm.GetCustomAttribute<BenchmarkScopeAttribute>()?.Scope
            ?? (arm.DeclaringType is { } type ? BenchmarkScopes.Of(type, arm.Name) : null);

    public static string Format(BenchmarkScope scope)
    {
        if (scope == BenchmarkScope.None)
        {
            return nameof(BenchmarkScope.None);
        }

        var flags = new List<string>();

        Add(flags, scope, BenchmarkScope.Preparation);
        Add(flags, scope, BenchmarkScope.Validation);
        Add(flags, scope, BenchmarkScope.Execution);
        Add(flags, scope, BenchmarkScope.Output);

        return string.Join(FlagSeparator, flags);
    }

    private static void Add(List<string> flags, BenchmarkScope scope, BenchmarkScope flag)
    {
        if (scope.HasFlag(flag))
        {
            flags.Add(flag.ToString());
        }
    }
}
