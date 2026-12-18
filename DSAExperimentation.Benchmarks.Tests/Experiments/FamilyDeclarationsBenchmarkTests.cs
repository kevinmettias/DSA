using System.CodeDom.Compiler;
using System.Reflection;
using BenchmarkDotNet.Attributes;
using DSAExperimentation.Benchmarks.StrategySwaps;
using DSAExperimentation.Experiments.Declarations;

namespace DSAExperimentation.Benchmarks.Tests.Experiments;

// Phase 5's declarations against the benchmark arms (P5.1): for each declared family with a benchmark class, the
// configurations its arms construct - each arm's newobj types that state the family's contract - are exactly the
// configurations it declares Benchmarked; the arm BenchmarkDotNet takes as the baseline constructs the configuration
// declared Baseline; and the class is on ArmAgreement's list of incomparable answers exactly when a configuration is
// declared not comparable. DSAExperimentation.Tests holds the same check against the law suites.
public sealed partial class FamilyDeclarationsBenchmarkTests
{
    public static TheoryData<string> BenchmarkedFamilies { get; } =
        [.. FamilyDeclarations.All.Where(family => family.Facts.Benchmark is not null).Select(family => family.Declaration.Name)];

    [Theory]
    [MemberData(nameof(BenchmarkedFamilies))]
    public void Configurations_DeclaredBenchmarked_AreExactlyTheArmsConfigurations(string family)
    {
        var declared = Family(family);

        Assert.All(BenchmarkClasses(declared), benchmark =>
        {
            var arms = Arms(benchmark);

            Assert.Equal(
                Sorted(declared.Configurations.Where(configuration => configuration.Facts.Benchmarked).Select(configuration => configuration.ClosedType)),
                Sorted(arms.SelectMany(arm => ConfigurationsBuiltBy(arm, declared))));
        });
    }

    [Theory]
    [MemberData(nameof(BenchmarkedFamilies))]
    public void Baseline_DeclaredOnce_IsTheBaselineArmsConfiguration(string family)
    {
        var declared = Family(family);

        Assert.All(BenchmarkClasses(declared), benchmark =>
        {
            var baseline = Assert.Single(Arms(benchmark), arm => arm.GetCustomAttribute<BenchmarkAttribute>() is { Baseline: true });

            Assert.Equal(
                Assert.Single(declared.Configurations, configuration => configuration.Facts.Baseline).ClosedType,
                Assert.Single(ConfigurationsBuiltBy(baseline, declared)));
        });
    }

    [Theory]
    [MemberData(nameof(BenchmarkedFamilies))]
    public void Arms_Each_AreGeneratedFromTheDeclaration(string family)
    {
        var declared = Family(family);

        Assert.All(BenchmarkClasses(declared), benchmark => Assert.All(Arms(benchmark), arm =>
        {
            var generated = arm.GetCustomAttribute<GeneratedCodeAttribute>(inherit: false);

            Assert.True(
                generated?.Tool == "ArmConfigurationGenerator",
                $"{arm.DeclaringType?.Name}.{arm.Name} is not generated from {declared.Declaration.Name} by ArmConfigurationGenerator");
        }));
    }

    [Theory]
    [MemberData(nameof(BenchmarkedFamilies))]
    public void Comparable_DeclaredFalse_ExactlyWhenTheClassIsListedIncomparable(string family)
    {
        var declared = Family(family);

        Assert.All(BenchmarkClasses(declared), benchmark => Assert.Equal(
            declared.Configurations.Any(configuration => !configuration.Facts.Comparable),
            ArmAgreement.IncomparableAnswers.ContainsKey(benchmark)));
    }

    private static DeclaredFamily Family(string name) => FamilyDeclarations.All.Single(family => family.Declaration.Name == name);

    // The benchmark classes the family names: its primary and, when declared, its second workload class.
    private static IEnumerable<Type> BenchmarkClasses(DeclaredFamily declared)
    {
        yield return BenchmarkClass(declared.Facts.Benchmark);

        if (declared.Facts.SecondBenchmark is { } second)
        {
            yield return BenchmarkClass(second);
        }
    }

    // The benchmark class the family names, found in the benchmarks assembly.
    private static Type BenchmarkClass(string? name)
    {
        var benchmark = typeof(SmallestFreeAllocatorBenchmarks).Assembly.GetTypes().SingleOrDefault(type => type.Name == name);
        Assert.True(benchmark is not null, $"no benchmark class named {name}");
        return benchmark;
    }

    private static IEnumerable<MethodInfo> Arms(Type benchmark) =>
        benchmark.GetMethods(BindingFlags.Public | BindingFlags.Instance).Where(method => method.GetCustomAttribute<BenchmarkAttribute>() is not null);

    // The types an arm constructs that state the family's contract: its configuration, not the components inside it.
    private static IEnumerable<Type> ConfigurationsBuiltBy(MethodInfo arm, DeclaredFamily family) =>
        ArmConstructions.ConstructedTypes(arm).Where(family.States);

    private static List<string> Sorted(IEnumerable<Type> types) => [.. types.Select(type => type.ToString()).Order(StringComparer.Ordinal)];
}
