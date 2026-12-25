using DSAExperimentation.Products.Sequences.Deques.Monotonic;
using DSAExperimentation.Relations.Orders;
using DSAExperimentation.Relations.Orders.Frontiers;
using DSAExperimentation.Relations.Orders.Lattices;
using DSAExperimentation.Relations.Orders.OrderedSets;
using DSAExperimentation.Relations.Orders.PriorityQueues;

namespace DSAExperimentation.Tests.Relations.Orders;

// The order laws: partial orders are reflexive, antisymmetric and transitive; total orders also
// compare every pair; strict orders are irreflexive, asymmetric and transitive; the reverse,
// lexicographic and composite orders preserve the laws; and a Galois connection satisfies its
// adjunction equivalence. Existing heap, window, Pareto and natural-comparer witnesses re-enter
// the new contracts without changing their semantics.
public sealed class OrderLawTests
{
    private static readonly int[] Values = [-3, -1, 0, 1, 2, 4];
    private static readonly (int X, int Y)[] Points = [(0, 0), (1, 2), (2, 1), (3, 3)];

    [Fact]
    public void NaturalIntOrder_HoldsTotalOrderLaws() => AssertTotalOrderLaws<int, NaturalIntOrder>(Values);

    [Fact]
    public void ExistingOrders_ReWitnessTheNewContracts()
    {
        AssertTotalOrderLaws<int, NaturalOrderComparer<int>>(Values);
        AssertTotalOrderLaws<int, MinWindowOrder<int>>(Values);
        AssertTotalOrderLaws<int, MaxWindowOrder<int>>(Values);
        AssertStrictOrderLaws<int, MinHeapOrder<int>>(Values);
        AssertStrictOrderLaws<int, MaxHeapOrder<int>>(Values);
        AssertStrictOrderLaws<(int X, int Y), MinimizeBothOrder>(Points);
        AssertStrictOrderLaws<(int X, int Y), PointsStrictOrder>(Points);
    }

    [Fact]
    public void ReverseOrder_ReversesEveryComparison()
    {
        AssertPartialOrderLaws<int, ReverseOrder<int, NaturalIntOrder>>(Values);
        Assert.True(ReverseOrder<int, NaturalIntOrder>.LessThanOrEqual(4, -3));
        Assert.False(ReverseOrder<int, NaturalIntOrder>.LessThanOrEqual(-3, 4));
    }

    [Fact]
    public void LexicographicOrder_ComparesFirstThenSecond()
    {
        (int First, int Second)[] pairs = [.. Points, (0, 1), (1, 0)];
        AssertTotalOrderLaws<(int First, int Second), LexicographicOrder<int, int, NaturalIntOrder, NaturalIntOrder>>(pairs);
        Assert.True(LexicographicOrder<int, int, NaturalIntOrder, NaturalIntOrder>.LessThanOrEqual((0, 1), (0, 2)));
        Assert.False(LexicographicOrder<int, int, NaturalIntOrder, NaturalIntOrder>.LessThanOrEqual((1, 0), (0, 2)));
    }

    [Fact]
    public void CompositeOrder_RequiresBothOrders()
    {
        AssertPartialOrderLaws<int, CompositeOrder<int, NaturalIntOrder, ReverseOrder<int, NaturalIntOrder>>>(Values);
        Assert.True(CompositeOrder<int, NaturalIntOrder, ReverseOrder<int, NaturalIntOrder>>.LessThanOrEqual(2, 2));
        Assert.False(CompositeOrder<int, NaturalIntOrder, ReverseOrder<int, NaturalIntOrder>>.LessThanOrEqual(1, 2));
    }

    [Fact]
    public void DoubleFloorConnection_HoldsTheGaloisAdjunction()
    {
        foreach (var x in new[] { 0, 1, 2, 3, 4 })
        {
            foreach (var y in new[] { 0, 1, 2, 3, 5, 7, 8 })
            {
                Assert.Equal(
                    NaturalIntOrder.LessThanOrEqual(DoubleFloorConnection.Left(x), y),
                    NaturalIntOrder.LessThanOrEqual(x, DoubleFloorConnection.Right(y)));
            }
        }
    }

    private static void AssertPartialOrderLaws<T, TOrder>(IReadOnlyList<T> sample)
        where TOrder : IPartialOrder<T>
    {
        var equality = EqualityComparer<T>.Default;

        foreach (var left in sample)
        {
            Assert.True(TOrder.LessThanOrEqual(left, left));

            foreach (var right in sample)
            {
                if (TOrder.LessThanOrEqual(left, right) && TOrder.LessThanOrEqual(right, left))
                {
                    Assert.True(equality.Equals(left, right));
                }

                foreach (var third in sample)
                {
                    if (TOrder.LessThanOrEqual(left, right) && TOrder.LessThanOrEqual(right, third))
                    {
                        Assert.True(TOrder.LessThanOrEqual(left, third));
                    }
                }
            }
        }
    }

    private static void AssertTotalOrderLaws<T, TOrder>(IReadOnlyList<T> sample)
        where TOrder : IPartialOrder<T>
    {
        AssertPartialOrderLaws<T, TOrder>(sample);

        foreach (var left in sample)
        {
            foreach (var right in sample)
            {
                Assert.True(TOrder.LessThanOrEqual(left, right) || TOrder.LessThanOrEqual(right, left));
            }
        }
    }

    private static void AssertStrictOrderLaws<T, TOrder>(IReadOnlyList<T> sample)
        where TOrder : IStrictOrder<T>
    {
        foreach (var left in sample)
        {
            Assert.False(TOrder.LessThan(left, left));

            foreach (var right in sample)
            {
                Assert.False(TOrder.LessThan(left, right) && TOrder.LessThan(right, left));

                foreach (var third in sample)
                {
                    if (TOrder.LessThan(left, right) && TOrder.LessThan(right, third))
                    {
                        Assert.True(TOrder.LessThan(left, third));
                    }
                }
            }
        }
    }

    private readonly struct NaturalIntOrder : ITotalOrder<int>
    {
        public static bool LessThanOrEqual(int left, int right) => left <= right;
    }

    private readonly struct PointsStrictOrder : IStrictOrder<(int X, int Y)>
    {
        public static bool LessThan((int X, int Y) left, (int X, int Y) right) =>
            right.X <= left.X && right.Y <= left.Y && left != right;
    }

    private readonly struct DoubleFloorConnection : IGaloisConnection<int, int>
    {
        public static int Left(int value) => 2 * value;

        public static int Right(int value) => value / 2;
    }
}
