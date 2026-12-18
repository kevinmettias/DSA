using DSAExperimentation.Experiments.Generators;

namespace DSAExperimentation.Benchmarks.Tests.Experiments;

// The text the law generator writes, over ExperimentsGeneratorProbe's compilation.
public sealed partial class LawTextTests
{
    // The override the probe's suite gives a counter configuration.
    private const string CounterOverride = $"protected override global::{ExperimentsProbeConstants.CounterName} Create(int first) =>";

    [Fact]
    public void HintOf_IsTheMarkedClassesFullNameWithTheGeneratedEnding() =>
        Assert.Equal(
            $"{ExperimentsProbeConstants.LawHolderName}.{LawGeneratorConstants.HintName}",
            LawText.HintOf(ExperimentsGeneratorProbe.MarkedClass(
                ExperimentsGeneratorProbe.Compiled(ExperimentsProbeConstants.LawHolder), ExperimentsProbeConstants.LawHolderName)));

    [Fact]
    public void Refusal_IsAnErrorDirectiveNamingTheRefusedAndWhy() =>
        Assert.Contains(
            $"#error LawConfigurationGenerator: {ExperimentsProbeConstants.LawHolderName} {LawGeneratorConstants.IsNested}",
            LawText.Refusal(
                ExperimentsGeneratorProbe.MarkedClass(
                    ExperimentsGeneratorProbe.Compiled(ExperimentsProbeConstants.LawHolder), ExperimentsProbeConstants.LawHolderName),
                LawGeneratorConstants.IsNested),
            StringComparison.Ordinal);

    [Fact]
    public void Holder_IsAPartOfTheMarkedClassInItsNamespace()
    {
        var text = ExperimentsGeneratorProbe.GeneratedText(ExperimentsProbeConstants.LawHolder);

        Assert.Contains($"namespace {ExperimentsProbeConstants.LawHolderNamespace};", text, StringComparison.Ordinal);
        Assert.Contains($"partial class {ExperimentsProbeConstants.LawHolderClass}", text, StringComparison.Ordinal);
    }

    [Fact]
    public void Configuration_OverridesCreateWithTheSuitesAccessToCallTheFactory()
    {
        var compilation = ExperimentsGeneratorProbe.Compiled(ExperimentsProbeConstants.LawHolder);
        var suite = LawSuiteShape.Find(compilation, ExperimentsProbeConstants.SuiteName);
        Assert.NotNull(suite);

        var stepped = ExperimentsGeneratorProbe.Factory(compilation, ExperimentsProbeConstants.SteppedFactory);
        var text = LawText.Configuration(ExperimentsProbeConstants.SteppedFactory, stepped, suite, [ExperimentsGeneratorProbe.MarkedClass(compilation, ExperimentsProbeConstants.LawHolderName)]);

        Assert.Contains(CounterOverride, text, StringComparison.Ordinal);
        Assert.Contains($"global::{ExperimentsProbeConstants.FamilyName}.{ExperimentsProbeConstants.SteppedFactory}(first, Step());", text, StringComparison.Ordinal);
    }
}
