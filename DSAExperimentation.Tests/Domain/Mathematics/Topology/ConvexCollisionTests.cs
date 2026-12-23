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

    private static ConvexPolygon2 Square(double x, double y, double size) =>
        new([(x, y), (x + size, y), (x + size, y + size), (x, y + size)]);
}
