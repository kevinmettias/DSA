using DSAExperimentation.Domain.Mathematics.Topology;

namespace DSAExperimentation.Tests.Domain.Mathematics.Topology;

// The minimal model of S^2 has rational homotopy ranks 1 in degree 2 and 1 in degree 3; S^3 has
// rank 1 only in degree 3; and the wedge S^2 ∨ S^3 has ranks 1 in degree 2, 2 in degree 3 and 1
// in degree 4, matching the free graded Lie brackets [x,x] and [x,y].
public sealed class MinimalModelTests
{
    [Fact]
    public void SphereS2_HasPi2AndPi3()
    {
        var model = SullivanMinimalModels.Sphere(2);

        Assert.Equal(1, model.RankAt(2));
        Assert.Equal(1, model.RankAt(3));
        Assert.Equal(0, model.RankAt(4));
    }

    [Fact]
    public void SphereS3_HasOnlyPi3()
    {
        var model = SullivanMinimalModels.Sphere(3);

        Assert.Equal(0, model.RankAt(2));
        Assert.Equal(1, model.RankAt(3));
        Assert.Equal(0, model.RankAt(4));
        Assert.Equal(0, model.RankAt(5));
    }

    [Fact]
    public void WedgeS2S3_HasFreeLieRanks()
    {
        var model = SullivanMinimalModels.Wedge(2, 3);

        Assert.Equal(1, model.RankAt(2));
        Assert.Equal(2, model.RankAt(3));
        Assert.Equal(1, model.RankAt(4));
    }

    [Fact]
    public void FreeGradedLie_SingleOddGenerator_HasTwoBrackets()
    {
        var dimensions = SullivanMinimalModels.FreeGradedLieDimensions([1], 4);

        Assert.Equal(1, dimensions[1]);
        Assert.Equal(1, dimensions[2]);
        Assert.False(dimensions.ContainsKey(3));
        Assert.False(dimensions.ContainsKey(4));
    }
}
