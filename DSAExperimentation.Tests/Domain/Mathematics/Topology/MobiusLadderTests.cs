using DSAExperimentation.Domain.Mathematics.Topology;
using DSAExperimentation.Tests.Domain.Mathematics.Topology.Fixtures;

namespace DSAExperimentation.Tests.Domain.Mathematics.Topology;

public sealed class MobiusLadderTests
{
    // Between two rungs of a band with k half twists to the right the two sides cross k times with sign 1, and no other edges
    // cross. In each ladder with three rungs those are opposite sides of the ring of six, which have weight 1, so the number
    // is k. A ladder with n > 3 rungs has n such ladders of neighbouring rungs.
    [Theory]
    [InlineData(3, 1, 1)]
    [InlineData(3, 3, 3)]
    [InlineData(3, -1, -1)]
    [InlineData(3, -5, -5)]
    [InlineData(4, 1, 4)]
    [InlineData(5, 1, 5)]
    [InlineData(6, -3, -18)]
    public void ATwistedBand_HasItsNumberOfHalfTwists(int rungs, int halfTwists, int expected)
    {
        var ladder = Ladder(Band(rungs, halfTwists));

        Assert.Equal(expected, ladder.Twist);
        Assert.True(ladder.ShowsChirality);
    }

    // Flapan's theorem: with an odd number of rungs no ladder in space is its own mirror image, however it lies there.
    [Theory]
    [InlineData(3)]
    [InlineData(5)]
    [InlineData(7)]
    public void ALadderWithAnOddNumberOfRungs_IsNeverItsMirrorImage(int rungs) =>
        Assert.All(Enumerable.Range(0, 60), seed =>
        {
            var ladder = Ladder(Tangled(rungs, new Random(seed)));

            Assert.True(int.IsOddInteger(ladder.Twist));
            Assert.True(ladder.ShowsChirality);
        });

    [Fact]
    public void ALadderWithFourRungs_MayLieWithoutTwist() =>
        Assert.Contains(Enumerable.Range(0, 60), seed => !Ladder(Tangled(4, new Random(seed))).ShowsChirality);

    [Theory]
    [InlineData(3)]
    [InlineData(4)]
    [InlineData(5)]
    public void TheTwist_BelongsToTheLadderAndNotToTheDrawing(int rungs) =>
        Assert.All(Enumerable.Range(0, 20), seed =>
        {
            var random = new Random(seed);
            var curves = Tangled(rungs, random);
            var twist = Ladder(curves).Twist;

            Assert.Equal(twist, Ladder(SpacePolygons.Moved(curves, random)).Twist);
            Assert.Equal(-twist, Ladder([.. curves.Select(curve => curve.Select(point => (point.X, point.Y, -point.Z)).ToArray())]).Twist);
        });

    // All 4n ways to put the ladder onto itself with rungs on rungs: start at another point of the ring, and go around either way.
    [Theory]
    [InlineData(3)]
    [InlineData(4)]
    [InlineData(5)]
    public void TheTwist_DoesNotDependOnTheNumbering(int rungs)
    {
        var points = Points(rungs, new Random(rungs));
        var twist = Ladder(Straight(points)).Twist;

        Assert.NotEqual(0, twist);
        Assert.All(Enumerable.Range(0, 2 * rungs), start =>
        {
            Assert.Equal(twist, Ladder(Straight([.. points[start..], .. points[..start]])).Twist);
            Assert.Equal(twist, Ladder(Straight([.. points[..start].Reverse(), .. points[start..].Reverse()])).Twist);
        });
    }

    [Fact]
    public void OtherCurves_AreNoLadder()
    {
        var curves = Tangled(3, new Random(1));
        var four = Straight(Points(2, new Random(1)));

        Assert.Throws<ArgumentException>(() => new MobiusLadder(four[..4], four[4..]));
        Assert.Throws<ArgumentException>(() => new MobiusLadder(curves[..5], curves[6..]));
        Assert.Throws<ArgumentException>(() => Ladder([curves[1], curves[0], .. curves[2..]]));
        Assert.Throws<ArgumentException>(() => Ladder([.. curves[..6], curves[7], curves[6], curves[8]]));
        Assert.Throws<ArgumentException>(() => Ladder([.. curves[..8], [.. curves[8].Reverse()]]));
        Assert.Throws<ArgumentException>(() => Ladder([.. curves[..6], [curves[6][0], curves[7][^1]], [curves[7][0], curves[6][^1]], curves[8]]));
    }

    private static MobiusLadder Ladder((int X, int Y, int Z)[][] curves) => new(curves[..(curves.Length / 3 * 2)], curves[(curves.Length / 3 * 2)..]);

    private static (int X, int Y, int Z)[] Points(int rungs, Random random) =>
        [.. Enumerable.Range(0, 2 * rungs).Select(_ => (random.Next(1000), random.Next(1000), random.Next(1000)))];

    private static (int X, int Y, int Z)[][] Straight((int X, int Y, int Z)[] points) =>
        [.. points.Select((point, i) => new[] { point, points[(i + 1) % points.Length] }),
            .. points[..(points.Length / 2)].Select((point, i) => new[] { point, points[i + (points.Length / 2)] })];

    // Every edge has a corner somewhere on its way.
    private static (int X, int Y, int Z)[][] Tangled(int rungs, Random random) =>
        [.. Straight(Points(rungs, random)).Select(edge => new[] { edge[0], (random.Next(1000), random.Next(1000), random.Next(1000)), edge[1] })];

    // The middle of the band is a circle, and its cross-section turns about it by half a turn for each half twist.
    private static (int X, int Y, int Z)[][] Band(int rungs, int halfTwists)
    {
        const int PiecesPerSide = 8;
        return [.. Enumerable.Range(0, 2 * rungs).Select(side => Enumerable.Range(0, PiecesPerSide + 1).Select(piece => Edge((side * PiecesPerSide) + piece)).ToArray()),
            .. Enumerable.Range(0, rungs).Select(rung => new[] { Edge(rung * PiecesPerSide), Edge((rung + rungs) * PiecesPerSide) })];

        (int X, int Y, int Z) Edge(int place)
        {
            var around = Math.Tau * (place % (2 * rungs * PiecesPerSide)) / (rungs * PiecesPerSide);
            var (turned, radius) = (around * halfTwists / 2, 1000 + (300 * Math.Cos(around * halfTwists / 2)));
            return ((int)Math.Round(radius * Math.Cos(around)), (int)Math.Round(radius * Math.Sin(around)), (int)Math.Round(-300 * Math.Sin(turned)));
        }
    }
}
