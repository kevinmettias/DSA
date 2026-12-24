using DSAExperimentation.Domain.Mathematics.Topology;

namespace DSAExperimentation.Tests.Domain.Mathematics.Topology;

public sealed class StandingWavesTests
{
    // Two drums of different outline with the same sound, found by Gordon, Webb and Wolpert.
    private static readonly (int Across, int Up)[] FirstDrum = [(0, 0), (0, 1), (2, 3), (2, 2), (3, 2), (2, 1), (1, 1), (1, 0)];
    private static readonly (int Across, int Up)[] SecondDrum = [(0, 1), (0, 2), (2, 2), (2, 3), (3, 2), (2, 1), (1, 1), (1, 0)];

    // The waves of a string on a grid are sines, and the second difference of a sine is a multiple of it.
    [Fact]
    public void AString_HasTheWavenumbersOfItsSines()
    {
        const int Points = 24;
        const double Spacing = 0.1;
        var wavenumbers = StandingWaves.Wavenumbers([.. Enumerable.Range(1, Points)], OnALine, Spacing);
        var laplacian = new PathLaplacian(1.0 / (Spacing * Spacing));

        for (var overtone = 1; overtone <= Points; overtone++)
        {
            Assert.Equal(2.0 / Spacing * Math.Sin(overtone * Math.PI / (2.0 * (Points + 1))), wavenumbers[overtone - 1], 1e-9);
            var wave = Enumerable.Range(1, Points).Select(point => Math.Sin(overtone * Math.PI * point / (Points + 1))).ToArray();
            var square = wavenumbers[overtone - 1] * wavenumbers[overtone - 1];
            Assert.All(laplacian.Apply(wave).Zip(wave), pair => Assert.Equal(square * pair.Second, pair.First, 1e-8));
        }
    }

    // The A string of a violin: 0.325 m long, with waves at 286 m/s, sounds at 440 Hz, and its overtones at the multiples.
    [Fact]
    public void AViolinString_SoundsAnA()
    {
        const int Points = 199;
        var wavenumbers = StandingWaves.Wavenumbers([.. Enumerable.Range(1, Points)], OnALine, 0.325 / (Points + 1));

        Assert.Equal(440.0, StandingWaves.Frequency(wavenumbers[0], 286.0), 0.05);
        Assert.Equal(880.0, StandingWaves.Frequency(wavenumbers[1], 286.0), 0.1);
        Assert.Equal(1320.0, StandingWaves.Frequency(wavenumbers[2], 286.0), 0.2);
    }

    [Fact]
    public void ARectangle_AddsTheSquaresOfTwoStrings()
    {
        var wavenumbers = StandingWaves.Wavenumbers(Rectangle(5, 8), InThePlane, 0.5);
        var expected =
            from across in Enumerable.Range(1, 5)
            from up in Enumerable.Range(1, 8)
            select double.Hypot(4.0 * Math.Sin(across * Math.PI / 12.0), 4.0 * Math.Sin(up * Math.PI / 18.0));

        AssertClose([.. expected.Order()], wavenumbers);
    }

    // The pressure in a closed room is free at the walls, so it also has the wave that is the same everywhere.
    [Fact]
    public void ARoom_HasCosinesAndASteadyPressure()
    {
        var wavenumbers = StandingWaves.Wavenumbers(Rectangle(6, 4), InThePlane, 0.5, heldAtTheEdge: false);
        var expected =
            from across in Enumerable.Range(0, 6)
            from up in Enumerable.Range(0, 4)
            select double.Hypot(4.0 * Math.Sin(across * Math.PI / 12.0), 4.0 * Math.Sin(up * Math.PI / 8.0));

        Assert.Equal(0.0, wavenumbers[0], 1e-6);
        AssertClose([.. expected.Order().Skip(1)], wavenumbers[1..]);
    }

    // Around a ring a wave must meet itself: 2π·overtone over the length, and once each way round.
    [Fact]
    public void ARingOfFive_HasEachOvertoneTwice()
    {
        var wavenumbers = StandingWaves.Wavenumbers([0, 1, 2, 3, 4], point => [(point + 4) % 5, (point + 1) % 5], 0.5);
        var (first, second) = (4.0 * Math.Sin(Math.PI / 5.0), 4.0 * Math.Sin(2.0 * Math.PI / 5.0));

        Assert.Equal(0.0, wavenumbers[0], 1e-6);
        AssertClose([first, first, second, second], wavenumbers[1..]);
    }

    [Theory]
    [InlineData(3)]
    [InlineData(6)]
    public void TwoDrums_SoundTheSame(int steps)
    {
        var (first, second) = (Inside(FirstDrum, steps), Inside(SecondDrum, steps));

        Assert.NotEqual(Outline(first), Outline(second));
        AssertClose(
            StandingWaves.Wavenumbers(first, InThePlane, 1.0 / steps), StandingWaves.Wavenumbers(second, InThePlane, 1.0 / steps));
    }

    private static IEnumerable<int> OnALine(int point) => [point - 1, point + 1];

    private static IEnumerable<(int, int)> InThePlane((int Across, int Up) point) =>
        [(point.Across - 1, point.Up), (point.Across + 1, point.Up), (point.Across, point.Up - 1), (point.Across, point.Up + 1)];

    private static (int, int)[] Rectangle(int across, int up) =>
        [.. from column in Enumerable.Range(0, across) from row in Enumerable.Range(0, up) select (column, row)];

    // How many neighbors each point has inside, which no turn or reflection changes.
    private static string Outline((int, int)[] region) =>
        string.Concat(region.Select(point => InThePlane(point).Count(region.Contains)).Order());

    private static (int, int)[] Inside((int Across, int Up)[] corners, int steps)
    {
        var scaled = corners.Select(corner => (Across: corner.Across * steps, Up: corner.Up * steps)).ToArray();
        return [.. Rectangle((3 * steps) + 1, (3 * steps) + 1).Where(point => IsInside(scaled, point))];
    }

    private static bool IsInside((int Across, int Up)[] corners, (int Across, int Up) point)
    {
        var inside = false;
        for (var index = 0; index < corners.Length; index++)
        {
            var (from, to) = (corners[index], corners[(index + 1) % corners.Length]);
            var turn = ((to.Across - from.Across) * (point.Up - from.Up)) - ((to.Up - from.Up) * (point.Across - from.Across));
            var isBetween = Math.Min(from.Across, to.Across) <= point.Across && point.Across <= Math.Max(from.Across, to.Across)
                && Math.Min(from.Up, to.Up) <= point.Up && point.Up <= Math.Max(from.Up, to.Up);
            if (turn == 0 && isBetween)
            {
                return false;
            }

            if ((from.Up > point.Up) != (to.Up > point.Up) && turn > 0 == to.Up > from.Up)
            {
                inside = !inside;
            }
        }

        return inside;
    }

    private static void AssertClose(double[] expected, double[] actual)
    {
        Assert.Equal(expected.Length, actual.Length);
        Assert.All(expected.Zip(actual), pair => Assert.Equal(pair.First, pair.Second, 1e-9));
    }

    // Lamé: the lowest wave of an equilateral triangle of side 1 has the wavenumber 4π/√3. In a grid of small triangles it
    // is N·√(16/3)·sin(π/N) with N steps to a side, which tends to that.
    [Theory]
    [InlineData(6)]
    [InlineData(12)]
    public void ATriangularDrum_HasTheWavenumberOfLame(int steps)
    {
        (int, int)[] inside =
            [.. from first in Enumerable.Range(1, steps - 1) from second in Enumerable.Range(1, steps - 1) where first + second < steps select (first, second)];
        var wavenumbers = StandingWaves.Wavenumbers(inside, AroundATriangleCorner, 1.0 / steps, dimensions: 2);

        Assert.Equal(steps * Math.Sqrt(16.0 / 3.0) * Math.Sin(Math.PI / steps), wavenumbers[0], 1e-9);
        Assert.Equal(4.0 * Math.PI / Math.Sqrt(3.0), wavenumbers[0], 12.0 / (steps * steps));
    }

    [Fact]
    public void ANumberOfDimensions_ChangesNothingInAGridOfSquares()
    {
        var region = Rectangle(4, 3);

        AssertClose(
            StandingWaves.Wavenumbers(region, InThePlane, 0.5), StandingWaves.Wavenumbers(region, InThePlane, 0.5, dimensions: 2));
        Assert.Throws<ArgumentException>(() => StandingWaves.Wavenumbers([0, 1], point => Enumerable.Range(5, point + 1), 1.0));
    }

    private static IEnumerable<(int, int)> AroundATriangleCorner((int First, int Second) point) =>
        [.. InThePlane(point), (point.First + 1, point.Second - 1), (point.First - 1, point.Second + 1)];
}
