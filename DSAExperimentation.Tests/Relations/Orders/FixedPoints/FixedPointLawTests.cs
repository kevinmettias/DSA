using DSAExperimentation.Relations.Orders;
using DSAExperimentation.Relations.Orders.FixedPoints;
using DSAExperimentation.Relations.Orders.Lattices;

namespace DSAExperimentation.Tests.Relations.Orders.FixedPoints;

// The complete-lattice laws and the ascending least-fixed-point law: on the four-element Boolean
// lattice the map x -> x | 1 | 2 stabilizes at 3 from Bottom 0, while a map that fixes 2 and sends
// 0 to 2 reaches the smaller fixed point 2 rather than Top.
public sealed class FixedPointLawTests
{
    [Fact]
    public void FourElementBooleanLattice_HoldsCompleteLatticeLaws()
    {
        var elements = new[] { 0, 1, 2, 3 };

        foreach (var value in elements)
        {
            Assert.Equal(value, MaskLattice.Meet(value, MaskLattice.Top));
            Assert.Equal(value, MaskLattice.Join(value, MaskLattice.Bottom));
            Assert.True(MaskLattice.Meet(MaskLattice.Top, value) == value);
            Assert.True(MaskLattice.Join(MaskLattice.Bottom, value) == value);
        }
    }

    [Fact]
    public void AscendingIteration_FromBottom_ReachesTheLeastFixedPoint()
    {
        var fixedPoint = AscendingFixedPoint<int, GrowMap, MaskLattice>.Fix(default);

        Assert.Equal(3, fixedPoint);
        Assert.Equal(fixedPoint, GrowMap.Apply(fixedPoint));
    }

    [Fact]
    public void AscendingIteration_StopsAtAnEarlierFixedPointBelowTop()
    {
        var fixedPoint = AscendingFixedPoint<int, StopAtTwoMap, MaskLattice>.Fix(default);

        Assert.Equal(2, fixedPoint);
        Assert.Equal(fixedPoint, StopAtTwoMap.Apply(fixedPoint));
        Assert.Equal(fixedPoint, MaskLattice.Meet(fixedPoint, MaskLattice.Top));
    }

    private readonly struct MaskLattice : ICompleteLattice<int>
    {
        public static int Top => 3;

        public static int Bottom => 0;

        public static int Meet(int left, int right) => left & right;

        public static int Join(int left, int right) => left | right;
    }

    private readonly struct GrowMap : IMonotoneMap<int>
    {
        public static int Apply(int value) => value | 1 | 2;
    }

    private readonly struct StopAtTwoMap : IMonotoneMap<int>
    {
        public static int Apply(int value) => value == 0 ? 2 : value | 2;
    }
}
