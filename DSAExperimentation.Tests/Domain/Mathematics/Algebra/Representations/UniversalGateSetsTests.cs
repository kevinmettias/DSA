using DSAExperimentation.Domain.Mathematics.Algebra.Representations;

namespace DSAExperimentation.Tests.Domain.Mathematics.Algebra.Representations;

public sealed class UniversalGateSetsTests
{
[Fact]
    public void UniversalGateSet_ListsCliffordTAndSolovayKitaev()
    {
        Assert.Contains("H", UniversalGateSets.CliffordT);
        Assert.Contains("T", UniversalGateSets.CliffordT);
        Assert.Contains("CNOT", UniversalGateSets.CliffordT);
        Assert.NotEmpty(UniversalGateSets.SolovayKitaev);
    }
}
