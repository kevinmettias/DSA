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

    // What counts as zero is small beside the largest entry, so the unit of the signal changes no support.
    [Theory]
    [InlineData(1.0)]
    [InlineData(1e-12)]
    [InlineData(1e12)]
    public void SupportProduct_DoesNotDependOnTheUnit(double unit)
    {
        Complex[] signal = [.. Enumerable.Range(0, 16).Select(index => new Complex(unit * Math.Cos(Math.PI * index / 4), 0))];

        Assert.Equal(12 * 2, UncertaintyPrinciple.SupportProduct(signal));
    }

    [Fact]
    public void SupportProduct_OfSilence_IsRefused() =>
        Assert.Throws<ArgumentException>(() => UncertaintyPrinciple.SupportProduct(new Complex[8]));
}
