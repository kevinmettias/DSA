using Microsoft.CodeAnalysis;

namespace DSAExperimentation.Benchmarks.Tests.Experiments;

// P5.3's generator end to end over ExperimentsGeneratorProbe: the arms it writes into a marked benchmark class.
public sealed partial class ArmConfigurationGeneratorTests
{
    private const string BenchmarkAttribute = "BenchmarkDotNet.Attributes.BenchmarkAttribute";

    // Doubled is declared Verified and not benchmarked, so it has a law configuration and no arm.
    [Fact]
    public void Initialize_WritesOneArmPerConfigurationDeclaredBenchmarked()
    {
        var generated = ExperimentsGeneratorProbe.Generated(ExperimentsProbeConstants.ArmHolder);
        var benchmarks = ExperimentsGeneratorProbe.MarkedClass(generated, ExperimentsProbeConstants.ArmHolderName);
        var arms = benchmarks.GetMembers().OfType<IMethodSymbol>()
            .Where(method => method.GetAttributes().Any(data => data.AttributeClass?.ToDisplayString() == BenchmarkAttribute))
            .Select(method => method.Name);

        Assert.Empty(generated.GetDiagnostics().Where(diagnostic => diagnostic.Severity == DiagnosticSeverity.Error));
        Assert.Equal(
            [ExperimentsProbeConstants.BenchmarkedName, ExperimentsProbeConstants.PlainFactory, ExperimentsProbeConstants.SteppedFactory],
            arms.Order());
    }
}
