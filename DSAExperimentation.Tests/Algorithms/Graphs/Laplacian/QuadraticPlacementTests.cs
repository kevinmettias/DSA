using DSAExperimentation.Algorithms.Graphs.Laplacian;

namespace DSAExperimentation.Tests.Algorithms.Graphs.Laplacian;

public sealed class QuadraticPlacementTests
{
    // Between nails at 0 and 6, springs of strength 1, 2 and 3 stretch to lengths in the ratio 6 : 3 : 2.
    [Fact]
    public void SpringsInARow_StretchAgainstTheirStrength()
    {
        var places = QuadraticPlacement.Place(
            4, [(0, 1, 1.0), (1, 2, 2.0), (2, 3, 3.0)], new Dictionary<int, double[]> { [0] = [0.0], [3] = [11.0] });

        Assert.Equal([0.0, 6.0, 9.0, 11.0], places.Select(place => Math.Round(place[0], 12)));
    }

    // The cube drawn from outside a face: the far face appears at a third of the size.
    [Fact]
    public void ACube_HasItsFarFaceAtAThird()
    {
        var corners = new Dictionary<int, double[]> { [0] = [1, 1], [1] = [-1, 1], [2] = [-1, -1], [3] = [1, -1] };
        var edges = Enumerable.Range(0, 4).SelectMany(corner => ((int, int, double)[])
            [(corner, (corner + 1) % 4, 1.0), (corner, corner + 4, 1.0), (corner + 4, ((corner + 1) % 4) + 4, 1.0)]).ToArray();

        var places = QuadraticPlacement.Place(8, edges, corners);

        Assert.All(corners, corner => Assert.All(
            corner.Value.Zip(places[corner.Key + 4]), pair => Assert.Equal(pair.First / 3.0, pair.Second, 1e-12)));
    }

    // Tutte: the dodecahedron with one face nailed to a pentagon is drawn without a crossing.
    [Fact]
    public void ADodecahedron_IsDrawnWithoutACrossing()
    {
        (int From, int To, double Weight)[] edges =
        [
            .. Enumerable.Range(0, 10).SelectMany(corner => ((int, int, double)[])
                [(corner, (corner + 1) % 10, 1.0), (corner, corner + 10, 1.0), (corner + 10, ((corner + 2) % 10) + 10, 1.0)]),
        ];
        var pentagon = Enumerable.Range(0, 5).ToDictionary(
            corner => 10 + (2 * corner), corner => new[] { Math.Cos(corner * Math.Tau / 5.0), Math.Sin(corner * Math.Tau / 5.0) });

        var places = QuadraticPlacement.Place(20, edges, pentagon);

        foreach (var first in edges)
        {
            foreach (var second in edges.Where(edge => !Touches(first, edge)))
            {
                Assert.False(Cross(places[first.From], places[first.To], places[second.From], places[second.To]));
            }
        }
    }

    [Fact]
    public void AVertexOnItsOwn_IsRefused()
    {
        var nail = new Dictionary<int, double[]> { [0] = [0.0] };

        Assert.Throws<ArgumentException>(() => QuadraticPlacement.Place(3, [(0, 1, 1.0)], nail));
        Assert.Throws<ArgumentException>(() => QuadraticPlacement.Place(2, [(0, 1, -1.0)], nail));
        Assert.Throws<ArgumentException>(() => QuadraticPlacement.Place(2, [(0, 1, 1.0)], new Dictionary<int, double[]>()));
    }

    private static bool Touches((int From, int To, double) first, (int From, int To, double) second) =>
        first.From == second.From || first.From == second.To || first.To == second.From || first.To == second.To;

    private static bool Cross(double[] from, double[] to, double[] start, double[] end) =>
        Turn(from, to, start) * Turn(from, to, end) < 0.0 && Turn(start, end, from) * Turn(start, end, to) < 0.0;

    private static double Turn(double[] from, double[] to, double[] point) =>
        ((to[0] - from[0]) * (point[1] - from[1])) - ((to[1] - from[1]) * (point[0] - from[0]));
}
