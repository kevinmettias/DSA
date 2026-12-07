using DSAExperimentation.Domain.Devices.Compass;

namespace DSAExperimentation.Tests.Domain.Devices.Compass;

// The mariner's thirty-two names in order, and the smaller roses reading them at a stride; turns that
// wrap both ways; bearings; lattice steps only on the eight directions; and the four-point rose held
// to CompassRules, which LC 874 and LC 1041 read. A twelve-wind rose and a five-point one stand for
// the counts no names or opposites serve.
public sealed partial class CompassRoseTests
{
    private static readonly string[] Mariners =
    [
        "N", "NbE", "NNE", "NEbN", "NE", "NEbE", "ENE", "EbN",
        "E", "EbS", "ESE", "SEbE", "SE", "SEbS", "SSE", "SbE",
        "S", "SbW", "SSW", "SWbS", "SW", "SWbW", "WSW", "WbS",
        "W", "WbN", "WNW", "NWbW", "NW", "NWbN", "NNW", "NbW",
    ];

    [Fact]
    public void Counts_AreFourEightSixteenAndThirtyTwo()
    {
        Assert.Equal(4, FourPointRose.Count);
        Assert.Equal(8, EightPointRose.Count);
        Assert.Equal(16, SixteenPointRose.Count);
        Assert.Equal(32, ThirtyTwoPointRose.Count);
    }

    [Fact]
    public void TryNameOf_ThirtyTwoPoints_BoxesTheCompass() =>
        Assert.Equal(Mariners, NamesOf<ThirtyTwoPointRose>());

    [Fact]
    public void TryNameOf_SmallerRoses_ReadTheMarinersNamesAtAStride()
    {
        Assert.Equal(["N", "NNE", "NE", "ENE", "E", "ESE", "SE", "SSE", "S", "SSW", "SW", "WSW", "W", "WNW", "NW", "NNW"], NamesOf<SixteenPointRose>());
        Assert.Equal(["N", "NE", "E", "SE", "S", "SW", "W", "NW"], NamesOf<EightPointRose>());
        Assert.Equal(["N", "E", "S", "W"], NamesOf<FourPointRose>());
    }

    [Fact]
    public void TryNameOf_TwelveWinds_HasNoNames()
    {
        Assert.False(CompassRose<TwelvePointRose>.TryNameOf(1, out var name));
        Assert.Empty(name);
    }

    [Theory]
    [InlineData(0, 1, 1)]
    [InlineData(0, -1, 31)]
    [InlineData(31, 1, 0)]
    [InlineData(5, 32, 5)]
    [InlineData(5, -70, 31)]
    public void Turn_WrapsBothWays(int point, int clockwise, int expected) =>
        Assert.Equal(expected, CompassRose<ThirtyTwoPointRose>.Turn(point, clockwise));

    [Fact]
    public void Opposite_IsHalfATurnAway()
    {
        Assert.Equal(16, CompassRose<ThirtyTwoPointRose>.Opposite(0));
        Assert.Equal(2, CompassRose<SixteenPointRose>.Opposite(10));
        Assert.Throws<InvalidOperationException>(() => CompassRose<FivePointRose>.Opposite(0));
    }

    [Fact]
    public void DegreesOf_IsThreeSixtyOverTheCountPerPoint()
    {
        Assert.Equal(11.25, CompassRose<ThirtyTwoPointRose>.DegreesOf(1));
        Assert.Equal(67.5, CompassRose<SixteenPointRose>.DegreesOf(3));
        Assert.Equal(270, CompassRose<FourPointRose>.DegreesOf(3));
        Assert.Equal(30, CompassRose<TwelvePointRose>.DegreesOf(1));
    }

    [Fact]
    public void TryStepOf_EightPoints_AreTheKingsSteps()
    {
        CompassStep[] expected = [new(0, 1), new(1, 1), new(1, 0), new(1, -1), new(0, -1), new(-1, -1), new(-1, 0), new(-1, 1)];

        Assert.Equal(expected, Enumerable.Range(0, 8).Select(point => StepOf<EightPointRose>(point)));
    }

    [Fact]
    public void TryStepOf_BetweenTheLatticeDirections_HasNoStep()
    {
        Assert.False(CompassRose<SixteenPointRose>.TryStepOf(1, out var step));
        Assert.Equal(default, step);
        Assert.Equal(new CompassStep(1, 1), StepOf<SixteenPointRose>(2));
        Assert.Equal([0, 3, 6, 9], Enumerable.Range(0, 12).Where(point => CompassRose<TwelvePointRose>.TryStepOf(point, out _)));
    }

    [Fact]
    public void FourPoints_AgreeWithCompassRules()
    {
        foreach (var heading in Enum.GetValues<CompassHeading>())
        {
            var point = (int)heading;

            Assert.Equal((int)CompassRules.TurnRight(heading), CompassRose<FourPointRose>.Turn(point, 1));
            Assert.Equal((int)CompassRules.TurnLeft(heading), CompassRose<FourPointRose>.Turn(point, -1));
            Assert.Equal(CompassRules.StepOf(heading), StepOf<FourPointRose>(point));
        }
    }

    private static List<string> NamesOf<TPoints>()
        where TPoints : struct, ICompassPoints =>
        [.. Enumerable.Range(0, TPoints.Count).Select(point => CompassRose<TPoints>.TryNameOf(point, out var name) ? name : "?")];

    private static CompassStep StepOf<TPoints>(int point)
        where TPoints : struct, ICompassPoints
    {
        Assert.True(CompassRose<TPoints>.TryStepOf(point, out var step));
        return step;
    }

    // The twelve-wind rose of classical antiquity, whose points the mariner's names do not reach.
    private readonly struct TwelvePointRose : ICompassPoints
    {
        public static int Count => 12;
    }

    // An odd rose, which has no opposite points.
    private readonly struct FivePointRose : ICompassPoints
    {
        public static int Count => 5;
    }
}
