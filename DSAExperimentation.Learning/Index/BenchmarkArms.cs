using System.Reflection;

using BenchmarkDotNet.Attributes;

using DSAExperimentation.Learning.Model;

namespace DSAExperimentation.Learning.Index;

// What a benchmark class declares it compares (ARCHITECTURE 21.4, Declared evidence): every arm of a
// class whose [Benchmark(Baseline = true)] names the reference is benchmarked against that arm. The
// rule reads the same attribute BenchmarkDotNet itself reads, so it holds for a generated catalog
// class, a hand-written problem harness and a StrategySwaps suite alike. A class with one arm, or
// with no declared baseline, states no direction and adds no row: the index does not invent one.
internal static class BenchmarkArms
{
    internal const string BaselineSource = "declaration: Benchmark baseline";

    private const BindingFlags AnyArm = BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Instance
        | BindingFlags.Static | BindingFlags.DeclaredOnly;

    // A comparison needs an arm and the baseline it is reported against.
    private const int MinimumComparedArms = 2;

    internal static IEnumerable<IndexRow> ComparedAgainstBaselines(Assembly benchmarks)
    {
        foreach (var type in benchmarks.GetTypes())
        {
            foreach (var (arm, baseline) in ComparisonsOf(type))
            {
                yield return new IndexRow(
                    new IndexEnds(IdentityOf(type, arm), IdentityOf(type, baseline)), RelationshipKind.BenchmarkedAgainst, EvidenceClass.Declared, BaselineSource);
            }
        }
    }

    private static IEnumerable<(MethodInfo Arm, MethodInfo Baseline)> ComparisonsOf(Type type)
    {
        var arms = type.GetMethods(AnyArm).Where(arm => arm.IsDefined(typeof(BenchmarkAttribute))).ToList();
        var baselines = arms.Where(IsBaseline).ToList();

        if (arms.Count < MinimumComparedArms || baselines.Count != 1)
        {
            return [];
        }

        return arms
            .Where(arm => !ReferenceEquals(arm, baselines[0]))
            .Select(arm => (arm, baselines[0]));
    }

    internal static string IdentityOf(Type benchmark, MethodInfo arm) => $"{benchmark.FullName}.{arm.Name}";

    private static bool IsBaseline(MethodInfo arm) =>
        arm.GetCustomAttribute<BenchmarkAttribute>()?.Baseline == true;
}
