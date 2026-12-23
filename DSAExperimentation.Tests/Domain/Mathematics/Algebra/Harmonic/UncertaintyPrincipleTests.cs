using System.Numerics;
using DSAExperimentation.Domain.Mathematics.Algebra.Harmonic;

namespace DSAExperimentation.Tests.Domain.Mathematics.Algebra.Harmonic;

public sealed class UncertaintyPrincipleTests
{
    [Fact]
    public void UncertaintyPrinciple_SatisfiesDiscreteSupportAndEntropicBounds()
    {
        Complex[] delta = [1, 0, 0, 0];
        Complex[] constant = [1, 1, 1, 1];

        Assert.Equal(4, UncertaintyPrinciple.SupportProduct(delta));
        Assert.Equal(4, UncertaintyPrinciple.SupportProduct(constant));
        Assert.Equal(Math.Log(4), UncertaintyPrinciple.EntropicSum(delta), 9);
        Assert.True(UncertaintyPrinciple.EntropicSum([1, 2, 0, -1]) >= Math.Log(4) - 1e-9);
    }
}
