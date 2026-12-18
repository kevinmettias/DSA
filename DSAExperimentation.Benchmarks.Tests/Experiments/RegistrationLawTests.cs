using System.CodeDom.Compiler;
using System.Reflection;
using BenchmarkDotNet.Attributes;
using BenchmarkDotNet.Running;

namespace DSAExperimentation.Benchmarks.Tests.Experiments;

// Phase 5's P5.5: a fixture configuration admitted by adding its declaration alone appears in both consumers - as a
// generated law configuration whose inherited fact runs, and as a BenchmarkDotNet arm whose case and baseline
// discovery find it. The family is compiled twice: once as declared, and once with one more [Configuration] factory
// in its declaration class. The suite and both marked holder classes are the same sources in the two builds, with no
// configuration-specific entry for the added one.
public sealed partial class RegistrationLawTests
{
    private const string Plain = "Plain";
    private const string Added = ExperimentsProbeConstants.FixtureConfigurationName;
    private const string SuiteName = "FixtureLawTests";
    private const string LawGenerator = "LawConfigurationGenerator";
    private const string ArmGenerator = "ArmConfigurationGenerator";

    [Fact]
    public void AddingAFixtureConfigurationToItsDeclaration_Only_AppearsInTheLawSuiteAndBenchmarkArms()
    {
        using var before = Admit(string.Empty);
        using var after = Admit(ExperimentsProbeConstants.FixtureConfiguration);

        Assert.DoesNotContain(Added, ExperimentsProbeConstants.FixtureLawHolder + ExperimentsProbeConstants.FixtureArmHolder, StringComparison.Ordinal);
        Assert.Equal([Plain], LawConfigurationsOf(before.Assembly));
        Assert.Equal([Added, Plain], LawConfigurationsOf(after.Assembly));
        Assert.Equal([Plain], ArmCaseNames(before.Assembly));
        Assert.Equal([Added, Plain], ArmCaseNames(after.Assembly));

        var addedLaw = after.Type($"{ExperimentsProbeConstants.FixtureLawHolderName}+{Added}");
        Assert.Equal(LawGenerator, addedLaw.GetCustomAttribute<GeneratedCodeAttribute>(inherit: false)?.Tool);
        var fact = Assert.Single(
            addedLaw.GetMethods(BindingFlags.Public | BindingFlags.Instance),
            method => method.GetCustomAttribute<Xunit.FactAttribute>() is not null);
        Assert.Null(fact.Invoke(Activator.CreateInstance(addedLaw), null));

        var benchmarkType = after.Type(ExperimentsProbeConstants.FixtureArmHolderName);
        var addedArm = ArmMethod(benchmarkType, Added);
        Assert.Equal(ArmGenerator, addedArm.GetCustomAttribute<GeneratedCodeAttribute>(inherit: false)?.Tool);
        Assert.Equal(6, addedArm.Invoke(Activator.CreateInstance(benchmarkType), null));
        Assert.Equal(5, ArmMethod(benchmarkType, Plain).Invoke(Activator.CreateInstance(benchmarkType), null));
        Assert.Equal(
            Plain,
            Assert.Single(
                CasesOf(benchmarkType),
                benchmarkCase => benchmarkCase.Descriptor.WorkloadMethod.GetCustomAttribute<BenchmarkAttribute>()?.Baseline == true)
                .Descriptor.WorkloadMethod.Name);
    }

    private static ExperimentsGeneratorProbe.LoadedProbe Admit(string configuration) =>
        ExperimentsGeneratorProbe.Loaded(
            ExperimentsProbeConstants.FixtureFamily(configuration),
            ExperimentsProbeConstants.FixtureSuite,
            ExperimentsProbeConstants.FixtureLawHolder,
            ExperimentsProbeConstants.FixtureArmHolder);

    private static List<string> LawConfigurationsOf(Assembly assembly) =>
        [.. assembly.GetTypes()
            .Where(type => !type.IsAbstract)
            .Where(type => type.BaseType is { IsGenericType: true } baseType
                && baseType.GetGenericTypeDefinition().Name == $"{SuiteName}`1")
            .Select(type => type.Name)
            .Order(StringComparer.Ordinal)];

    private static List<string> ArmCaseNames(Assembly assembly) =>
        [.. CasesOf(assembly.GetType(ExperimentsProbeConstants.FixtureArmHolderName)
                ?? throw new InvalidOperationException("The emitted assembly declares no benchmark class."))
            .Select(benchmarkCase => benchmarkCase.Descriptor.WorkloadMethod.Name)
            .Order(StringComparer.Ordinal)];

    private static IReadOnlyList<BenchmarkCase> CasesOf(Type benchmarkType) =>
        [.. BenchmarkConverter.TypeToBenchmarks(benchmarkType, BenchmarkConfig.For([])).BenchmarksCases];

    private static MethodInfo ArmMethod(Type benchmarkType, string name) =>
        benchmarkType.GetMethod(name, BindingFlags.Public | BindingFlags.Instance)
            ?? throw new InvalidOperationException($"{benchmarkType.Name} declares no arm {name}.");
}
