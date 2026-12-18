using DSAExperimentation.Experiments.Generators;

namespace DSAExperimentation.Benchmarks.Tests.Experiments;

// The text the arm generator writes, over ExperimentsGeneratorProbe's benchmark class.
public sealed partial class ArmTextTests
{
    private const string TemplateAttribute = "[System.ComponentModel.Description(\"probe\")]";
    private const string BaselineMark = "[global::BenchmarkDotNet.Attributes.Benchmark(Baseline = true)]";
    private const string PlainArm = $"public int {ExperimentsProbeConstants.PlainFactory}() => Made().First + _script.Length;";
    private const string FamilyUsing = "using Probe.Families;";

    [Fact]
    public void HintOf_IsTheMarkedClassesFullNameWithTheArmEnding() =>
        Assert.Equal($"{ExperimentsProbeConstants.ArmHolderName}.{ArmGeneratorConstants.HintName}", ArmText.HintOf(MarkedClass()));

    [Fact]
    public void Refusal_IsAnErrorDirectiveNamingTheRefusedAndWhy() =>
        Assert.Contains(
            $"#error ArmConfigurationGenerator: {ExperimentsProbeConstants.ArmHolderName} {ArmGeneratorConstants.HasNoTemplate}",
            ArmText.Refusal(MarkedClass(), ArmGeneratorConstants.HasNoTemplate),
            StringComparison.Ordinal);

    [Fact]
    public void Holder_IsAPartOfTheMarkedClassWithItsTemplatesUsings()
    {
        var text = ExperimentsGeneratorProbe.GeneratedText(ExperimentsProbeConstants.ArmHolder);

        Assert.Contains(FamilyUsing, text, StringComparison.Ordinal);
        Assert.Contains($"namespace {ExperimentsProbeConstants.ArmHolderNamespace};", text, StringComparison.Ordinal);
        Assert.Contains($"partial class {ExperimentsProbeConstants.ArmHolderClass}", text, StringComparison.Ordinal);
    }

    [Fact]
    public void Arm_CarriesTheTemplatesAttributesTheBaselineMarkAndItsBody()
    {
        var template = ArmTemplate.Find(MarkedClass()) ?? throw new InvalidOperationException("The probe declares no template.");
        var text = ArmText.Arm(ExperimentsProbeConstants.PlainFactory, baseline: true, template, ($"global::{ExperimentsProbeConstants.CounterName}", "Made()"));

        Assert.Contains(TemplateAttribute, text, StringComparison.Ordinal);
        Assert.Contains(BaselineMark, text, StringComparison.Ordinal);
        Assert.Contains(PlainArm, text, StringComparison.Ordinal);
    }

    private static Microsoft.CodeAnalysis.INamedTypeSymbol MarkedClass() =>
        ExperimentsGeneratorProbe.MarkedClass(
            ExperimentsGeneratorProbe.Compiled(ExperimentsProbeConstants.ArmHolder), ExperimentsProbeConstants.ArmHolderName);
}
