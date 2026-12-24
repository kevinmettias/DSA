using DSAExperimentation.Domain.Mathematics.Algebra.Representations;

namespace DSAExperimentation.Tests.Domain.Mathematics.Algebra.Representations;

public sealed class TsirelsonBoundTests
{
    [Fact]
    public void TsirelsonBound_SeparatesQuantumFromClassicalChsh()
    {
        Assert.Equal(2, TsirelsonBound.ClassicalValue, 12);
        Assert.Equal(2 * Math.Sqrt(2), TsirelsonBound.QuantumValue, 12);
    }

    // A Bell pair measured at angles α and β in the same plane has the correlation cos(α − β).
    [Theory]
    [InlineData(0.3, 0.3)]
    [InlineData(0.0, 1.1)]
    [InlineData(-0.7, 2.0)]
    public void Correlator_IsTheCosineOfTheDifference(double alice, double bob) =>
        Assert.Equal(Math.Cos(alice - bob), TsirelsonBound.Correlator(alice, bob), 12);

    // The right angles between 0, π/2 and ±π/4 reach the bound with a Bell pair; measuring one thing only gives 2.
    [Fact]
    public void BellPair_ReachesTheBoundAtTheBestAngles()
    {
        Assert.Equal(
            2 * Math.Sqrt(2),
            TsirelsonBound.BellPairValue((0, Math.PI / 2), (Math.PI / 4, -Math.PI / 4)),
            12);
        Assert.Equal(2, TsirelsonBound.BellPairValue((0, 0), (0, 0)), 12);
    }

    // For angles that differ by a and b on the two sides, the norm is 2√(1 + |sin a · sin b|), which is at most 2√2.
    [Fact]
    public void NoAnglesAndNoState_ExceedTheBound()
    {
        for (var first = 0; first <= 12; first++)
        {
            for (var second = 0; second <= 12; second++)
            {
                var (a, b) = (first * Math.PI / 12, second * Math.PI / 12);
                var norm = TsirelsonBound.OperatorNorm((0.4, 0.4 + a), (1.3, 1.3 + b));

                Assert.Equal(2 * Math.Sqrt(1 + Math.Abs(Math.Sin(a) * Math.Sin(b))), norm, 9);
                Assert.True(Math.Abs(TsirelsonBound.BellPairValue((0.4, 0.4 + a), (1.3, 1.3 + b))) <= norm + 1e-12);
            }
        }
    }
}
