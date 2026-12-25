using DSAExperimentation.Transformations.RealFunctions;

namespace DSAExperimentation.Tests.Transformations.RealFunctions;

public sealed class ContractionIterationTests
{
    [Fact]
    public void ContractionIteration_ApproachesItsFixedPoint()
    {
        var iterates = ContractionIteration.Iterate(value => (value + 2) / 2, 0, 10);
        Assert.InRange(iterates[^1], 1.99, 2.0);
        Assert.True(iterates[5] > iterates[1]);
    }

    [Fact]
    public void Orbit_CallsTheMapOnlyForTheIteratesAskedFor()
    {
        var calls = 0;
        var iterates = ContractionIteration.Orbit(value => { calls++; return value / 2; }, 8).Take(3).ToArray();

        Assert.Equal([8, 4, 2], iterates);
        Assert.Equal(2, calls);
    }
}
