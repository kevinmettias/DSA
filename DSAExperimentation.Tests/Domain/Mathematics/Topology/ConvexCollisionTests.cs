using DSAExperimentation.Domain.Mathematics.Topology;
using DSAExperimentation.DataStructures.Associative.Spatial;

namespace DSAExperimentation.Tests.Domain.Mathematics.Topology;

// W16 convex collision: GJK reports the schoolbook distance between two unit squares, GJK/EPA/MPR
// agree on intersecting squares, and sweep-and-prune matches the dense O(n^2) overlap baseline.
public sealed class ConvexCollisionTests
{
    [Fact]
    public void Gjk_Epa_Mpr_AgreeOnSmallSquares()
    {
        var first = Square(0, 0, 2);
        var second = Square(1, 1, 2);
        var separated = Square(4, 0, 2);

        Assert.Equal(0.0, Gjk.Distance(first, second), 6);
        Assert.Equal(0.0, Mpr.Distance(first, second), 6);
        Assert.Equal(1.0, Epa.PenetrationDepth(first, second), 4);
        Assert.Equal(Epa.PenetrationDepth(first, second), Mpr.PenetrationDepth(first, second), 9);
        Assert.Equal(2.0, Gjk.Distance(first, separated), 4);
        Assert.Equal(2.0, Mpr.Distance(first, separated), 4);

        var epaContact = Epa.ComputeContact(first, second);
        var mprContact = Mpr.ComputeContact(first, second);
        Assert.Equal(1.0, epaContact.Depth, 4);
        Assert.Equal(1.0, Math.Sqrt((epaContact.Normal.X * epaContact.Normal.X) + (epaContact.Normal.Y * epaContact.Normal.Y)), 9);
        Assert.Equal(epaContact.Depth, mprContact.Depth, 6);
        Assert.Equal(1.0, Math.Sqrt((mprContact.Normal.X * mprContact.Normal.X) + (mprContact.Normal.Y * mprContact.Normal.Y)), 9);
        Assert.NotEqual((0.0, 0.0), epaContact.FirstPoint);
        Assert.NotEqual((0.0, 0.0), epaContact.SecondPoint);
        Assert.Equal(0.0, Epa.ComputeContact(first, separated).Depth, 9);
        Assert.Equal(0.0, Mpr.ComputeContact(first, separated).Depth, 9);
    }

    // The Minkowski difference of two unit diamonds is the diamond |x| + |y| <= 2, whose sides are the square root
    // of 2 from the origin.
    [Fact]
    public void Epa_MeasuresIdenticalDiamondsAcrossTheirSides()
    {
        var diamond = new ConvexPolygon2([(1, 0), (0, 1), (-1, 0), (0, -1)]);

        var contact = Epa.ComputeContact(diamond, diamond);

        Assert.Equal(Math.Sqrt(2.0), contact.Depth, 12);
        Assert.Equal(Math.Sqrt(0.5), Math.Abs(contact.Normal.X), 12);
        Assert.Equal(Math.Sqrt(0.5), Math.Abs(contact.Normal.Y), 12);
    }

    // Two discs of radius 1 and 2 overlap by 3 minus the distance of their centres, whichever way they lie.
    [Theory]
    [InlineData(0.0, 0.0)]
    [InlineData(0.6, -0.8)]
    [InlineData(1.2, 0.5)]
    public void Epa_MeasuresRoundShapes(double x, double y)
    {
        var depth = Epa.PenetrationDepth(new Disc(0, 0, 1), new Disc(x, y, 2));

        Assert.Equal(3.0 - Math.Sqrt((x * x) + (y * y)), depth, 9);
    }

    // For two convex polygons the least translation that separates them is along a side normal of one of them
    // (the separating-axis theorem), so trying every side normal gives the depth.
    [Fact]
    public void Epa_MatchesTheSeparatingAxisDepthOnRandomTriangles()
    {
        var random = new Random(20261223);
        var overlapping = 0;

        for (var pair = 0; pair < 2000; pair++)
        {
            var (first, second) = (RandomTriangle(random), RandomTriangle(random));
            var expected = Math.Max(0.0, SeparatingAxisDepth(first, second));
            overlapping += expected > 0.0 ? 1 : 0;

            Assert.Equal(expected, Epa.PenetrationDepth(first, second), 9);
        }

        Assert.InRange(overlapping, 200, 1800);
    }

    [Fact]
    public void SweepAndPrune_MatchesDenseOverlapBaseline()
    {
        Aabb[] boxes =
        [
            new(0, 0, 2, 2),
            new(1, 1, 3, 3),
            new(4, 4, 5, 5),
            new(-1, 2, 1, 4),
            new(0.5, 0.5, 4, 4),
        ];
        var expected = new List<(int First, int Second)>();

        for (var first = 0; first < boxes.Length; first++)
        {
            for (var second = first + 1; second < boxes.Length; second++)
            {
                if (boxes[first].Intersects(boxes[second]))
                {
                    expected.Add((first, second));
                }
            }
        }

        Assert.Equal(expected, SweepAndPrune.Overlaps(boxes));
    }

    private static ConvexPolygon2 RandomTriangle(Random random)
    {
        var (x, y) = (random.NextDouble() * 3.0, random.NextDouble() * 3.0);
        return new ConvexPolygon2(
            [.. Enumerable.Range(0, 3).Select(_ => (x + (random.NextDouble() * 4.0), y + (random.NextDouble() * 4.0)))]);
    }

    private static double SeparatingAxisDepth(ConvexPolygon2 first, ConvexPolygon2 second)
    {
        var least = double.PositiveInfinity;

        foreach (var polygon in new[] { first, second })
        {
            for (var index = 0; index < polygon.Vertices.Count; index++)
            {
                var (from, to) = (polygon.Vertices[index], polygon.Vertices[(index + 1) % polygon.Vertices.Count]);
                var (x, y) = (to.Y - from.Y, from.X - to.X);
                var length = Math.Sqrt((x * x) + (y * y));
                var firstRange = first.Vertices.Select(vertex => ((vertex.X * x) + (vertex.Y * y)) / length).ToArray();
                var secondRange = second.Vertices.Select(vertex => ((vertex.X * x) + (vertex.Y * y)) / length).ToArray();

                least = Math.Min(least, firstRange.Max() - secondRange.Min());
                least = Math.Min(least, secondRange.Max() - firstRange.Min());
            }
        }

        return least;
    }

    private sealed class Disc(double x, double y, double radius) : ISupportShape
    {
        public (double X, double Y) Support(double directionX, double directionY)
        {
            var length = Math.Sqrt((directionX * directionX) + (directionY * directionY));
            return (x + (radius * directionX / length), y + (radius * directionY / length));
        }
    }

    private static ConvexPolygon2 Square(double x, double y, double size) =>
        new([(x, y), (x + size, y), (x + size, y + size), (x, y + size)]);
}
