using DSAExperimentation.Relations.Orders;
using DSAExperimentation.Relations.Orders.FixedPoints;
using DSAExperimentation.Relations.Orders.Lattices;

namespace DSAExperimentation.Tests.Relations.Orders.FixedPoints;

// Descending greatest-fixed-point iteration as the coinductive dual.
public sealed class GreatestFixedPointTests
{
    [Fact]
    public void DescendingIteration_ReachesTheGreatestFixedPoint()
    {
        var identity = default(IdentityMap);
        Assert.Equal(0, AscendingFixedPoint<int, IdentityMap, Chain>.Fix(identity));
        Assert.Equal(3, DescendingFixedPoint<int, IdentityMap, Chain>.Fix(identity));
    }

    [Fact]
    public void DescendingIteration_FindsTheGreatestOfSeveralFixedPoints()
    {
        // f(x) = min(x, 2) has 0, 1 and 2 fixed; descending iteration reaches the greatest, 2.
        var value = DescendingFixedPoint<int, CapAtTwo, Chain>.Fix(default);
        Assert.Equal(2, value);
    }

    private readonly struct IdentityMap : IMonotoneMap<int>
    {
        public static int Apply(int value) => value;
    }

    private readonly struct CapAtTwo : IMonotoneMap<int>
    {
        public static int Apply(int value) => Math.Min(value, 2);
    }

    private readonly struct Chain : ICompleteLattice<int>
    {
        public static int Top => 3;

        public static int Bottom => 0;

        public static int Meet(int left, int right) => Math.Min(left, right);

        public static int Join(int left, int right) => Math.Max(left, right);
    }
}
