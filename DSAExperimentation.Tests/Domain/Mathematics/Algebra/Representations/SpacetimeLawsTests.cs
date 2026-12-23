using DSAExperimentation.Domain.Mathematics.Algebra.Representations;

namespace DSAExperimentation.Tests.Domain.Mathematics.Algebra.Representations;

// The static sphere spacetime has divergence-free Einstein tensor and Minkowski free fall is straight.
public sealed class SpacetimeLawsTests
{
    [Fact]
    public void SpacetimeLaws_EinsteinDivergenceAndFlatGeodesicHold()
    {
        Assert.True(SpacetimeLaws.EinsteinTensorDivergenceVanishes(2.0, 1e-2));
        Assert.True(SpacetimeLaws.FlatFreeFallIsStraight());
    }
}
