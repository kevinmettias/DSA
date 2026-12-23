using DSAExperimentation.Domain.Mathematics.Algebra.Representations;

namespace DSAExperimentation.Tests.Domain.Mathematics.Algebra.Representations;

public sealed class UncertaintyPrincipleTests
{
    [Fact]
    public void UncertaintyPrinciple_BoundsTheRobertsonProduct()
    {
        Assert.Equal(0.5, UncertaintyPrinciple.Bound(1.0), 12);
        Assert.True(UncertaintyPrinciple.SatisfiesRobertson(1.0, 1.0, 2.0));
        Assert.False(UncertaintyPrinciple.SatisfiesRobertson(0.5, 0.5, 2.0));
    }
}
