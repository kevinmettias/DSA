using DSAExperimentation.Domain.Mathematics.Measure;

namespace DSAExperimentation.Tests.Domain.Mathematics.Measure;

public sealed class SauerShelahTests
{
    [Fact]
    public void SauerShelah_BoundsDistinctTraces()
    {
        Assert.Equal(1L + 7L + 21L + 35L, SauerShelah.Bound(7, 3));
        Assert.Equal(6L, SauerShelah.Bound(5, 1));
        Assert.Equal(1L, SauerShelah.Bound(5, 0));
    }
}
