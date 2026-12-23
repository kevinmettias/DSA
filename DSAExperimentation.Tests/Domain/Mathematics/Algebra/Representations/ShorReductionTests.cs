using DSAExperimentation.Domain.Mathematics.Algebra.Representations;

namespace DSAExperimentation.Tests.Domain.Mathematics.Algebra.Representations;

public sealed class ShorReductionTests
{
[Fact]
    public void ShorFactor_UsesExistingFactorization() =>
        Assert.Equal([3L, 5L], ShorReduction.Factor(15));
}
