using Microsoft.CodeAnalysis;

namespace DSAExperimentation.Benchmarks.Tests.Experiments;

// What the writer reads from a family, over ExperimentsGeneratorProbe: the suite each configuration derives, and the build error
// a family whose suite it cannot find becomes.
public sealed partial class LawConfigurationWriterTests
{
    [Fact]
    public void Write_DerivesEachConfigurationFromTheSuiteTheFamilyNames()
    {
        var plain = ExperimentsGeneratorProbe.Generated(ExperimentsProbeConstants.LawHolder)
            .GetTypeByMetadataName($"{ExperimentsProbeConstants.LawHolderName}+{ExperimentsProbeConstants.PlainFactory}");

        Assert.Equal(
            $"{ExperimentsProbeConstants.LawHolderNamespace}.{ExperimentsProbeConstants.SuiteName}<{ExperimentsProbeConstants.CounterName}>",
            plain?.BaseType?.ToDisplayString());
    }

    [Fact]
    public void Write_RefusesAFamilyWhoseLawSuiteIsNotFound()
    {
        var errors = ExperimentsGeneratorProbe.Generated(ExperimentsProbeConstants.UnsuitedLawHolder).GetDiagnostics()
            .Where(diagnostic => diagnostic.Severity == DiagnosticSeverity.Error);

        Assert.Contains(errors, error => error.GetMessage().Contains(ExperimentsProbeConstants.MissingSuiteName, StringComparison.Ordinal));
    }
}
