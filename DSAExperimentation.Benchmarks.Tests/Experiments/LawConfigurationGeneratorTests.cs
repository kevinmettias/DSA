using Microsoft.CodeAnalysis;

namespace DSAExperimentation.Benchmarks.Tests.Experiments;

// P5.2's generator end to end over LawGeneratorProbe: the configurations it writes into a marked class.
public sealed partial class LawConfigurationGeneratorTests
{
    [Fact]
    public void Initialize_WritesOneConfigurationPerFactoryDeclaredVerified()
    {
        var generated = LawGeneratorProbe.Generated(LawProbeConstants.Holder);

        Assert.Empty(generated.GetDiagnostics().Where(diagnostic => diagnostic.Severity == DiagnosticSeverity.Error));
        Assert.NotNull(generated.GetTypeByMetadataName($"{LawProbeConstants.HolderName}+{LawProbeConstants.PlainFactory}"));
        Assert.NotNull(generated.GetTypeByMetadataName($"{LawProbeConstants.HolderName}+{LawProbeConstants.SteppedFactory}"));
        Assert.Null(generated.GetTypeByMetadataName($"{LawProbeConstants.HolderName}+Benchmarked"));
    }
}
