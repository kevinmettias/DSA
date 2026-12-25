using DSAExperimentation.Operations.Measures.Hypotheses;

namespace DSAExperimentation.Tests.Operations.Measures.Hypotheses;

public sealed class SauerShelahTests
{
    [Fact]
    public void SauerShelah_BoundsDistinctTraces()
    {
        Assert.Equal(1L + 7L + 21L + 35L, SauerShelah.Bound(7, 3));
        Assert.Equal(6L, SauerShelah.Bound(5, 1));
        Assert.Equal(1L, SauerShelah.Bound(5, 0));
    }

    // Sums of binomial coefficients that fit a long although the products on the way to them do not.
    [Theory]
    [InlineData(62, 31, 2538557185841324496)]
    [InlineData(62, 28, 1212350826991816339)]
    [InlineData(100, 16, 1651708052337824226)]
    public void Bound_IsExactUpToTheLargestLong(int points, int dimension, long expected) =>
        Assert.Equal(expected, SauerShelah.Bound(points, dimension));

    [Fact]
    public void Bound_BeyondALong_Overflows() =>
        Assert.Throws<OverflowException>(() => SauerShelah.Bound(64, 64));
}
