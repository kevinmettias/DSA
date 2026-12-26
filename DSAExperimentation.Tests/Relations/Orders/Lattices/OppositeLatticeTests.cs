using DSAExperimentation.Relations.Orders.Lattices;

namespace DSAExperimentation.Tests.Relations.Orders.Lattices;

public sealed class OppositeLatticeTests
{
    [Fact]
    public void Opposite_ExchangesTopWithBottomAndMeetWithJoin()
    {
        Assert.Equal((0, 3), Bounds<OppositeLattice<int, Chain>>());
        Assert.Equal((2, 1), MeetAndJoin<OppositeLattice<int, Chain>>(1, 2));
    }

    [Fact]
    public void Opposite_TakenTwice_IsTheLatticeItself()
    {
        Assert.Equal((3, 0), Bounds<OppositeLattice<int, OppositeLattice<int, Chain>>>());
        Assert.Equal((1, 2), MeetAndJoin<OppositeLattice<int, OppositeLattice<int, Chain>>>(1, 2));
    }

    private static (int Top, int Bottom) Bounds<TLattice>()
        where TLattice : struct, ICompleteLattice<int> => (TLattice.Top, TLattice.Bottom);

    private static (int Meet, int Join) MeetAndJoin<TLattice>(int left, int right)
        where TLattice : struct, ICompleteLattice<int> => (TLattice.Meet(left, right), TLattice.Join(left, right));

    private readonly struct Chain : ICompleteLattice<int>
    {
        public static int Top => 3;

        public static int Bottom => 0;

        public static int Meet(int left, int right) => Math.Min(left, right);

        public static int Join(int left, int right) => Math.Max(left, right);
    }
}
