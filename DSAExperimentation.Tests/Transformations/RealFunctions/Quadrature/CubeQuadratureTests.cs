using DSAExperimentation.Transformations.RealFunctions.Quadrature;

namespace DSAExperimentation.Tests.Transformations.RealFunctions.Quadrature;

public sealed class CubeQuadratureTests
{
    // Of the cube with side 2 around it a ball fills π/6, and in four dimensions π²/32.
    [Fact]
    public void Integrate_ComesAsNearAsItSays()
    {
        static double IsInBall(double[] point) => point.Sum(place => ((2 * place) - 1) * ((2 * place) - 1)) <= 1 ? 1 : 0;

        AssertNear(Math.PI / 6, CubeQuadrature.Integrate(IsInBall, new HaltonPoints(3), 100_000));
        AssertNear(Math.PI / 6, CubeQuadrature.Integrate(IsInBall, new PseudorandomPoints(3, 5), 100_000));
        AssertNear(Math.PI * Math.PI / 32, CubeQuadrature.Integrate(IsInBall, new HaltonPoints(4), 100_000));

        static void AssertNear(double expected, (double Value, double Error) actual)
        {
            Assert.InRange(actual.Error, 1e-6, 0.005);
            Assert.InRange(actual.Value, expected - (4 * actual.Error), expected + (4 * actual.Error));
        }
    }

    // On a smooth function points that avoid one another gain nearly with their number, random ones with its root.
    [Fact]
    public void Integrate_GainsMoreFromPointsThatAvoidOneAnother()
    {
        static double Smooth(double[] point) => point.Aggregate(1.0, (product, place) => product * (Math.Exp(place) / (Math.E - 1)));

        var evenly = CubeQuadrature.Integrate(Smooth, new HaltonPoints(4), 1 << 17);
        var atRandom = CubeQuadrature.Integrate(Smooth, new PseudorandomPoints(4, 3), 1 << 17);

        Assert.InRange(evenly.Value, 1 - (4 * evenly.Error), 1 + (4 * evenly.Error));
        Assert.InRange(atRandom.Value, 1 - (4 * atRandom.Error), 1 + (4 * atRandom.Error));
        Assert.True(atRandom.Error > 10 * evenly.Error, $"{atRandom.Error} and {evenly.Error}");
    }

    // The digits of 1, 2, 3, ... written backwards behind the point.
    [Fact]
    public void Next_OfHaltonsPointsTurnsTheDigitsRound()
    {
        var points = new HaltonPoints(6);
        var seen = new double[4][];

        for (var index = 0; index < seen.Length; index++)
        {
            points.Next(seen[index] = new double[6]);
        }

        Assert.Equal([0.5, 0.25, 0.75, 0.125], seen.Select(point => point[0]));
        Assert.All(seen.Select(point => point[1]).Zip(new[] { 1.0 / 3, 2.0 / 3, 1.0 / 9, 4.0 / 9 }), pair => Assert.Equal(pair.Second, pair.First, 15));
        Assert.Equal(4.0 / 13, seen[3][5], 15);
        Assert.Equal(6, points.Dimension);
    }

    [Fact]
    public void Next_StaysInsideTheCubeInManyDimensions()
    {
        var points = new HaltonPoints(200);
        var point = new double[200];

        for (var index = 0; index < 2000; index++)
        {
            points.Next(point);
            Assert.InRange(point.Min(), double.Epsilon, 1);
            Assert.True(point.Max() < 1);
        }
    }
}
