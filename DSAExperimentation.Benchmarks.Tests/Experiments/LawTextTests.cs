using DSAExperimentation.Experiments.Generators;

namespace DSAExperimentation.Benchmarks.Tests.Experiments;

// The text the law generator writes, over LawGeneratorProbe's compilation.
public sealed partial class LawTextTests
{
    // The override the probe's suite gives a counter configuration.
    private const string CounterOverride = $"protected override global::{LawProbeConstants.CounterName} Create(int first) =>";

    [Fact]
    public void HintOf_IsTheMarkedClassesFullNameWithTheGeneratedEnding() =>
        Assert.Equal(
            $"{LawProbeConstants.HolderName}.{LawGeneratorConstants.HintName}",
            LawText.HintOf(LawGeneratorProbe.MarkedClass(LawGeneratorProbe.TestCompilation(LawProbeConstants.Holder))));

    [Fact]
    public void Refusal_IsAnErrorDirectiveNamingTheRefusedAndWhy() =>
        Assert.Contains(
            $"#error LawConfigurationGenerator: {LawProbeConstants.HolderName} {LawGeneratorConstants.IsNested}",
            LawText.Refusal(LawGeneratorProbe.MarkedClass(LawGeneratorProbe.TestCompilation(LawProbeConstants.Holder)), LawGeneratorConstants.IsNested),
            StringComparison.Ordinal);

    [Fact]
    public void Holder_IsAPartOfTheMarkedClassInItsNamespace()
    {
        var text = LawGeneratorProbe.GeneratedText(LawProbeConstants.Holder);

        Assert.Contains($"namespace {LawProbeConstants.HolderNamespace};", text, StringComparison.Ordinal);
        Assert.Contains($"partial class {LawProbeConstants.HolderClass}", text, StringComparison.Ordinal);
    }

    [Fact]
    public void Configuration_OverridesCreateWithTheSuitesAccessToCallTheFactory()
    {
        var compilation = LawGeneratorProbe.TestCompilation(LawProbeConstants.Holder);
        var suite = LawSuiteShape.Find(compilation, LawProbeConstants.SuiteName);
        Assert.NotNull(suite);

        var stepped = LawGeneratorProbe.Factory(compilation, LawProbeConstants.SteppedFactory);
        var text = LawText.Configuration(LawProbeConstants.SteppedFactory, stepped, suite);

        Assert.Contains(CounterOverride, text, StringComparison.Ordinal);
        Assert.Contains($"global::{LawProbeConstants.FamilyName}.{LawProbeConstants.SteppedFactory}(first, Step());", text, StringComparison.Ordinal);
    }
}
