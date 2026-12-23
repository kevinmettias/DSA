using DSAExperimentation.Domain.Mathematics.Algebra.Representations;

namespace DSAExperimentation.Tests.Domain.Mathematics.Algebra.Representations;

public sealed class QuantumFoundationsTests
{
    [Fact]
    public void TsirelsonBound_SeparatesQuantumFromClassicalChsh()
    {
        Assert.Equal(2, TsirelsonBound.ClassicalValue, 12);
        Assert.Equal(2 * Math.Sqrt(2), TsirelsonBound.QuantumValue, 12);
        Assert.True(TsirelsonBound.QuantumValue > TsirelsonBound.ClassicalValue);
        Assert.Equal(TsirelsonBound.QuantumValue, TsirelsonBound.Correlator(), 12);
    }

    [Fact]
    public void NoCloning_LinearityForbidsCloningASuperposition()
    {
        Assert.True(NoCloning.LinearityForbidsClone());
        Assert.True(NoCloning.LinearityGap() > 0.5);
    }

    [Fact]
    public void ShorPeriodFinding_FindsOrdersAndFactorsSmallComposites()
    {
        Assert.Equal(4, ShorPeriodFinding.FindOrder(7, 15));
        Assert.Equal(6, ShorPeriodFinding.FindOrder(2, 9));

        var fifteen = ShorPeriodFinding.Factor(15);
        Assert.NotNull(fifteen);
        Assert.Equal(15, fifteen!.Value.First * fifteen.Value.Second);
        Assert.True(fifteen.Value.First is 3 or 5);

        var twentyOne = ShorPeriodFinding.Factor(21);
        Assert.NotNull(twentyOne);
        Assert.Equal(21, twentyOne!.Value.First * twentyOne.Value.Second);
    }
}
