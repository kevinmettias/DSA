using DSAExperimentation.Domain.Mathematics.Topology;
using DSAExperimentation.Tests.Domain.Mathematics.Topology.Fixtures;

namespace DSAExperimentation.Tests.Domain.Mathematics.Topology;

public sealed class SpaceCurvesTests
{
    private static readonly (int, int, int)[] Ring = [(0, 0, 0), (4, 0, 0), (4, 4, 0), (0, 4, 0), (0, 0, 0)];

    // Two rings in upright planes that go through each other. From straight above both are seen from the side.
    private static readonly (int, int, int)[][] Hooked =
        [[(0, 0, 0), (8, 0, 0), (8, 0, 8), (0, 0, 8), (0, 0, 0)], [(4, -4, 4), (4, 4, 4), (4, 4, 12), (4, -4, 12), (4, -4, 4)]];

    [Fact]
    public void AnUpperCurveToTheRightAcrossOneThatGoesUp_CrossesWithSignOne()
    {
        var curves = new SpaceCurves([(-1, 0, 5), (3, 0, 5)], [(0, -1, 0), (0, 2, 0)]);

        var crossing = Assert.Single(curves.Crossings);

        Assert.Equal((0, 1, 1), (crossing.Over.Curve, crossing.Under.Curve, crossing.Sign));
        Assert.Equal((new(1, 4), new(1, 3)), (crossing.Over.Along, crossing.Under.Along));
        Assert.Equal((1, -1), (curves.Mirrored().Crossings[0].Over.Curve, curves.Mirrored().Crossings[0].Sign));
        Assert.Equal(-1, curves.Reversed(curve => curve == 1).Crossings[0].Sign);
        Assert.False(curves.IsClosed(0));
        Assert.Equal(((0, -1, 0), (0, 2, 0)), curves.Ends(1));
    }

    // Half the sum of the signs between two rings is their linking number. It is 1 or −1 for rings that go through each
    // other once, whichever way they are looked at, and 0 for a ring beside another.
    [Fact]
    public void TheLinkingNumber_IsTheSameFromEverySide()
    {
        var linking = Linking(Hooked);

        Assert.Equal(1, Math.Abs(linking));
        Assert.Equal(-linking, Linking([Hooked[0], [.. Hooked[1].Reverse()]]));
        Assert.All(Enumerable.Range(0, 40), seed => Assert.Equal(linking, Linking(SpacePolygons.Moved(Hooked, new Random(seed)))));
        Assert.All(Enumerable.Range(0, 40), seed =>
            Assert.Equal(0, Linking(SpacePolygons.Moved([Ring, [(2, 2, 9), (9, 3, 9), (5, 9, 9), (2, 2, 9)]], new Random(seed)))));
    }

    [Fact]
    public void CurvesThatTouch_AreRefused()
    {
        // Across each other, a corner on a piece, a ring that goes back on itself, a corner used twice, and rings with a common start.
        Assert.Throws<ArgumentException>(() => new SpaceCurves([(-1, 0, 0), (1, 0, 0)], [(0, -1, -1), (0, 1, 1)]));
        Assert.Throws<ArgumentException>(() => new SpaceCurves(Ring, [(2, 0, 0), (2, -3, 1)]));
        Assert.Throws<ArgumentException>(() => new SpaceCurves([(0, 0, 0), (4, 0, 4), (2, 0, 2)]));
        Assert.Throws<ArgumentException>(() => new SpaceCurves([(0, 0, 0), (4, 0, 0), (0, 4, 1), (4, 0, 0), (9, 9, 9)]));
        Assert.Throws<ArgumentException>(() => new SpaceCurves(Ring, [(0, 0, 0), (-4, 0, 0), (0, -4, 0), (0, 0, 0)]));
        Assert.Throws<ArgumentException>(() => new SpaceCurves([(0, 0, 0)]));
    }

    // Every corner is shared here, so no corner lies inside a piece: out and straight back, and two open curves with both
    // ends in common, run the same way and the opposite way.
    [Fact]
    public void PiecesThatCoverEachOther_AreRefused()
    {
        Assert.Throws<ArgumentException>(() => new SpaceCurves([(0, 0, 0), (4, 1, 2), (0, 0, 0)]));
        Assert.Throws<ArgumentException>(() => new SpaceCurves([(0, 0, 0), (4, 1, 2)], [(0, 0, 0), (4, 1, 2)]));
        Assert.Throws<ArgumentException>(() => new SpaceCurves([(0, 0, 0), (4, 1, 2)], [(4, 1, 2), (0, 0, 0)]));
        Assert.Throws<ArgumentException>(() => new SpaceCurves([(0, 0, 0), (0, 0, 9)], [(0, 0, 0), (0, 0, 9)]));
    }

    // No side shows such a curve as more than a point, so the search for a good drawing would not end.
    [Fact]
    public async Task ACurveThatStaysAtOnePoint_IsRefused()
    {
        var made = Task.Run(() => Record.Exception(() => new SpaceCurves([(0, 0, 0), (0, 0, 0)])));

        Assert.Same(made, await Task.WhenAny(made, Task.Delay(TimeSpan.FromSeconds(5))));
        Assert.IsType<ArgumentException>(await made);
    }

    [Fact]
    public void OpenCurves_MayMeetAtTheirEnds()
    {
        var curves = new SpaceCurves([(0, 0, 0), (4, 0, 0)], [(0, 0, 0), (0, 0, 4)], [(4, 0, 0), (0, 0, 4)]);

        Assert.Empty(curves.Crossings);
        Assert.Equal(3, curves.Count);
    }

    private static int Linking((int, int, int)[][] rings) =>
        new SpaceCurves(rings).Crossings.Where(crossing => crossing.Over.Curve != crossing.Under.Curve).Sum(crossing => crossing.Sign) / 2;
}
