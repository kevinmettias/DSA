using DSAExperimentation.Learning.Practice;

namespace DSAExperimentation.Learning.Tests;

// The math problem corpus: concrete finite objects paired with known invariants.
public sealed class InvariantCatalogTests
{
    [Fact]
    public void Catalog_ContainsKnownFiniteInvariants()
    {
        Assert.NotEmpty(InvariantCatalog.Entries);
        Assert.Contains(InvariantCatalog.ForObject("S3"), entry => entry.Value.Contains("1^3", StringComparison.Ordinal));
        Assert.Contains(InvariantCatalog.ForObject("F5 curve y^2 = x^3 - x"), entry => entry.Value.Contains("8", StringComparison.Ordinal));
        Assert.Equal(2, InvariantCatalog.ForObject("2-simplex").Count + InvariantCatalog.ForObject("triangle boundary").Count);
    }
}
