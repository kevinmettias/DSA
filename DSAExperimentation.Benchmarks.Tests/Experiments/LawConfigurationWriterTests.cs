using Microsoft.CodeAnalysis;

namespace DSAExperimentation.Benchmarks.Tests.Experiments;

// What the writer reads from a family, over LawGeneratorProbe: the suite each configuration derives, and the build error
// a family whose suite it cannot find becomes.
public sealed partial class LawConfigurationWriterTests
{
    [Fact]
    public void Write_DerivesEachConfigurationFromTheSuiteTheFamilyNames()
    {
        var plain = LawGeneratorProbe.Generated(LawProbeConstants.Holder)
            .GetTypeByMetadataName($"{LawProbeConstants.HolderName}+{LawProbeConstants.PlainFactory}");

        Assert.Equal(
            $"{LawProbeConstants.HolderNamespace}.{LawProbeConstants.SuiteName}<{LawProbeConstants.CounterName}>",
            plain?.BaseType?.ToDisplayString());
    }

    [Fact]
    public void Write_RefusesAFamilyWhoseLawSuiteIsNotFound()
    {
        var errors = LawGeneratorProbe.Generated(LawProbeConstants.UnsuitedHolder).GetDiagnostics()
            .Where(diagnostic => diagnostic.Severity == DiagnosticSeverity.Error);

        Assert.Contains(errors, error => error.GetMessage().Contains(LawProbeConstants.MissingSuiteName, StringComparison.Ordinal));
    }
}
