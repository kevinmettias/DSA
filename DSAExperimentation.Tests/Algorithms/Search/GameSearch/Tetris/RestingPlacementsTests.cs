using DSAExperimentation.Algorithms.Search.GameSearch.Tetris;
using DSAExperimentation.Domain.Games.Tetris;
using DSAExperimentation.Domain.Mathematics.Topology;

namespace DSAExperimentation.Tests.Algorithms.Search.GameSearch.Tetris;

// On an empty well the resting places are the straight drops, 34 for a J in ten columns, 17 for an I and
// 9 for an O; under an overhang there are more, a slide any system makes and a T turned into its slot
// that only the kicks reach.
public sealed partial class RestingPlacementsTests
{
    public static TheoryData<int, int> CountsByPiece => new()
    {
        // In Tetrominoes.OneSided's order: I, O, T, S, Z, J, L.
        { 0, 17 }, { 1, 9 }, { 2, 34 }, { 3, 17 }, { 4, 17 }, { 5, 34 }, { 6, 34 },
    };

    [Theory]
    [MemberData(nameof(CountsByPiece))]
    public void Of_AnEmptyWell_AreTheStraightDrops(int piece, int expected)
    {
        var well = TetrisWell.Standard();
        var entering = Tetrominoes.OneSided[piece];
        var resting = RestingPlacements.Of<SuperRotation>(well, entering);

        Assert.Equal(expected, resting.Count);
        Assert.All(resting, placement => Assert.Equal(well.LandingRow(entering.Turned(placement.Turns), placement.Column), placement.Row));
    }

    [Fact]
    public void Of_ATSlot_IsReachedByAKickAndNotByTurningInPlace()
    {
        // The slot of a T-spin double: the T pointing down into the gap of the last row, under the
        // overhang on the left.
        var well = WellDrawing.Of(
            "..........",
            "..........",
            "..........",
            "..........",
            "####......",
            "###...####",
            "####.#####");
        var slot = new PiecePlacement(2, 5, 3);

        Assert.Contains(slot, RestingPlacements.Of<SuperRotation>(well, Tetrominoes.T));
        Assert.DoesNotContain(slot, RestingPlacements.Of<CornerRotation>(well, Tetrominoes.T));
        Assert.Equal(2, well.Lock(Tetrominoes.T.Turned(2), slot.Row, slot.Column));
    }

    [Fact]
    public void Of_AnOverhang_IsSlidUnder()
    {
        var well = WellDrawing.Of(
            "......",
            "......",
            "......",
            "##....",
            "......",
            "......");

        Assert.Contains(new PiecePlacement(0, 4, 0), RestingPlacements.Of<CornerRotation>(well, Tetrominoes.O));
    }

    [Fact]
    public void Of_AWellFilledAtTheTop_IsNowhere() =>
        Assert.Empty(RestingPlacements.Of<SuperRotation>(WellDrawing.Of(".##.", "....", "...."), Tetrominoes.O));
}
