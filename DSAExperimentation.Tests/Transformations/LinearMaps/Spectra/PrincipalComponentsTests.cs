using DSAExperimentation.Transformations.LinearMaps.Spectra;

namespace DSAExperimentation.Tests.Transformations.LinearMaps.Spectra;

public sealed class PrincipalComponentsTests
{
    // The worked example of L. I. Smith's tutorial (2002), with the values it prints.
    private static readonly double[][] Smith =
    [
        [2.5, 2.4], [0.5, 0.7], [2.2, 2.9], [1.9, 2.2], [3.1, 3.0], [2.3, 2.7], [2, 1.6], [1, 1.1], [1.5, 1.6], [1.1, 0.9],
    ];

    [Fact]
    public void Of_ReproducesTheWorkedExample()
    {
        var components = PrincipalComponents.Of(Smith);
        var direction = components.Direction(0);

        Assert.Equal(1.81, components.Mean[0], 12);
        Assert.Equal(1.91, components.Mean[1], 12);
        Assert.Equal(1.28402771, components.Variances[0], 8);
        Assert.Equal(0.0490833989, components.Variances[1], 10);
        Assert.Equal(0.677873399, Math.Abs(direction[0]), 9);
        Assert.Equal(0.735178656, Math.Abs(direction[1]), 9);
        Assert.True(direction[0] * direction[1] > 0);
    }

    // What is given up by keeping only some directions is exactly the variance along the others.
    [Fact]
    public void Rebuild_LosesTheVarianceAlongTheDirectionsLeftOut()
    {
        var components = PrincipalComponents.Of(Smith);
        var lost = Smith.Sum(sample =>
        {
            var rebuilt = components.Rebuild(components.Project(sample, 1));
            return sample.Zip(rebuilt, (value, near) => (value - near) * (value - near)).Sum();
        });

        Assert.Equal(components.Variances[1], lost / (Smith.Length - 1), 12);
        Assert.All(Smith, sample => Assert.All(
            sample.Zip(components.Rebuild(components.Project(sample, 2))), pair => Assert.Equal(pair.First, pair.Second, 12)));
    }

    // Samples on a plane in space vary in two directions, however far from the origin the plane is.
    [Fact]
    public void Variances_AreAsManyAsTheSamplesVaryIn()
    {
        var random = new Random(3);
        double[][] samples =
        [
            .. Enumerable.Range(0, 40).Select(_ => (random.NextDouble(), random.NextDouble()))
                .Select(place => new[] { 100 + place.Item1, 200 + place.Item2, 300 + place.Item1 - place.Item2 }),
        ];

        Assert.Equal(2, PrincipalComponents.Of(samples).Variances.Count);
        Assert.Empty(PrincipalComponents.Of([[1, 2], [1, 2], [1, 2]]).Variances);
    }

    [Fact]
    public void Of_RefusesTooFewSamplesAndUnevenOnes()
    {
        Assert.Throws<ArgumentException>(() => PrincipalComponents.Of([[1, 2]]));
        Assert.Throws<ArgumentException>(() => PrincipalComponents.Of([[1, 2], [1]]));
    }
}
