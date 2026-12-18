using Microsoft.CodeAnalysis;

namespace DSAExperimentation.Benchmarks.Tests.Experiments;

// P5.2's generator end to end over ExperimentsGeneratorProbe: the configurations it writes into a marked class.
public sealed partial class LawConfigurationGeneratorTests
{
    [Fact]
    public void Initialize_WritesOneConfigurationPerFactoryDeclaredVerified()
    {
        var generated = ExperimentsGeneratorProbe.Generated(ExperimentsProbeConstants.LawHolder);

        Assert.Empty(generated.GetDiagnostics().Where(diagnostic => diagnostic.Severity == DiagnosticSeverity.Error));
        Assert.NotNull(generated.GetTypeByMetadataName($"{ExperimentsProbeConstants.LawHolderName}+{ExperimentsProbeConstants.PlainFactory}"));
        Assert.NotNull(generated.GetTypeByMetadataName($"{ExperimentsProbeConstants.LawHolderName}+{ExperimentsProbeConstants.SteppedFactory}"));
        Assert.Null(generated.GetTypeByMetadataName($"{ExperimentsProbeConstants.LawHolderName}+Benchmarked"));
    }

    [Fact]
    public void Initialize_WithLawSuiteArguments_ClosesTheSuiteOverTheFactoryTypeAndThoseArguments()
    {
        var generated = ExperimentsGeneratorProbe.Generated(ExperimentsProbeConstants.OrderedLawHolder);
        var plain = generated.GetTypeByMetadataName("Probe.Tests.OrderedLaws+Plain");

        Assert.Empty(generated.GetDiagnostics().Where(diagnostic => diagnostic.Severity == DiagnosticSeverity.Error));
        Assert.Equal(
            $"Probe.Tests.OrderedCounterLawTests<{ExperimentsProbeConstants.CounterName}, int>",
            plain?.BaseType?.ToDisplayString());
    }
}
