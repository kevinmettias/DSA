using DSAExperimentation.DataStructures.Capabilities.Spatial;

namespace DSAExperimentation.Tests.DataStructures.Capabilities.Spatial;

// The box the range counters compare against: inclusive edges, emptiness when inverted, containment of a box, and
// disjointness only when an edge separates them.
public sealed partial class AxisBoxTests
{
    private static readonly AxisBox Box = new(1, 1, 4, 4);

    [Fact]
    public void IsEmpty_AnInvertedBox_IsTrue() => Assert.Equal((true, false), (new AxisBox(2, 0, 1, 5).IsEmpty, Box.IsEmpty));

    [Fact]
    public void Contains_ThePointsOnItsEdges_IsTrue() => Assert.Equal((true, true, false), (Box.Contains(1, 4), Box.Contains(4, 1), Box.Contains(5, 1)));

    [Fact]
    public void IsDisjointFrom_ABoxTouchingAnEdge_IsFalse() => Assert.Equal((false, true), (Box.IsDisjointFrom(new(4, 4, 6, 6)), Box.IsDisjointFrom(new(5, 0, 6, 6))));

    [Fact]
    public void Including_APointOutside_GrowsToHoldIt() => Assert.Equal(new AxisBox(0, 1, 4, 6), Box.Including(0, 6));
}
