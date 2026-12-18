using DSAExperimentation.Experiments.Generators;
using Microsoft.CodeAnalysis;

namespace DSAExperimentation.Benchmarks.Tests.Experiments;

// What the arm writer reads from a family, over ExperimentsGeneratorProbe: which arm is the baseline, and the build error
// a benchmark class with no template becomes.
public sealed partial class ArmConfigurationWriterTests
{
    private const string BenchmarkAttribute = "BenchmarkDotNet.Attributes.BenchmarkAttribute";
    private const string Baseline = "Baseline";

    [Fact]
    public void Write_MarksOnlyTheDeclaredBaseline()
    {
        var benchmarks = ExperimentsGeneratorProbe.MarkedClass(
            ExperimentsGeneratorProbe.Generated(ExperimentsProbeConstants.ArmHolder), ExperimentsProbeConstants.ArmHolderName);

        Assert.True(IsBaseline(benchmarks, ExperimentsProbeConstants.PlainFactory));
        Assert.False(IsBaseline(benchmarks, ExperimentsProbeConstants.SteppedFactory));
        Assert.False(IsBaseline(benchmarks, ExperimentsProbeConstants.BenchmarkedName));
    }

    [Fact]
    public void Write_RefusesABenchmarkClassWithNoTemplate()
    {
        var errors = ExperimentsGeneratorProbe.Generated(ExperimentsProbeConstants.TemplatelessArmHolder).GetDiagnostics()
            .Where(diagnostic => diagnostic.Severity == DiagnosticSeverity.Error);

        Assert.Contains(errors, error => error.GetMessage().Contains(ArmGeneratorConstants.HasNoTemplate, StringComparison.Ordinal));
    }

    private static bool IsBaseline(INamedTypeSymbol benchmarks, string arm) =>
        benchmarks.GetMembers(arm).OfType<IMethodSymbol>().Single().GetAttributes()
            .Single(data => data.AttributeClass?.ToDisplayString() == BenchmarkAttribute)
            .NamedArguments.Any(named => named.Key == Baseline && named.Value.Value is true);
}
