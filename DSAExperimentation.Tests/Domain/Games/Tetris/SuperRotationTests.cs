using DSAExperimentation.Domain.Games.Tetris;
using DSAExperimentation.Relations.Spaces.Lattices;
using DSAExperimentation.Relations.Spaces.Lattices.Polyforms;

namespace DSAExperimentation.Tests.Domain.Games.Tetris;

// The turns against the two tables the Tetris Guideline publishes, as (x to the right, y up) from where
// the piece's square frame puts it: three by three for J, L, S, T and Z, four by four for I. The frame
// is where a piece sits in each orientation, so the box's own step is the frame's plus the kick.
public sealed partial class SuperRotationTests
{
    // From an orientation, turning clockwise or not, the kicks tried.
    public static TheoryData<int, bool, int[]> OtherKicks => new()
    {
        { 0, true, [0, 0, -1, 0, -1, 1, 0, -2, -1, -2] },
        { 1, false, [0, 0, 1, 0, 1, -1, 0, 2, 1, 2] },
        { 1, true, [0, 0, 1, 0, 1, -1, 0, 2, 1, 2] },
        { 2, false, [0, 0, -1, 0, -1, 1, 0, -2, -1, -2] },
        { 2, true, [0, 0, 1, 0, 1, 1, 0, -2, 1, -2] },
        { 3, false, [0, 0, -1, 0, -1, -1, 0, 2, -1, 2] },
        { 3, true, [0, 0, -1, 0, -1, -1, 0, 2, -1, 2] },
        { 0, false, [0, 0, 1, 0, 1, 1, 0, -2, 1, -2] },
    };

    public static TheoryData<int, bool, int[]> BarKicks => new()
    {
        { 0, true, [0, 0, -2, 0, 1, 0, -2, -1, 1, 2] },
        { 1, false, [0, 0, 2, 0, -1, 0, 2, 1, -1, -2] },
        { 1, true, [0, 0, -1, 0, 2, 0, -1, 2, 2, -1] },
        { 2, false, [0, 0, 1, 0, -2, 0, 1, -2, -2, 1] },
        { 2, true, [0, 0, 2, 0, -1, 0, 2, 1, -1, -2] },
        { 3, false, [0, 0, -2, 0, 1, 0, -2, -1, 1, 2] },
        { 3, true, [0, 0, 1, 0, -2, 0, 1, -2, -2, 1] },
        { 0, false, [0, 0, -1, 0, 2, 0, -1, 2, 2, -1] },
    };

    // The box's corner inside the frame, by orientation.
    private static readonly GridStep[] OtherCorners = [new(0, 0), new(0, 1), new(1, 0), new(0, 0)];
    private static readonly GridStep[] BarCorners = [new(1, 0), new(0, 2), new(2, 0), new(0, 1)];

    [Theory]
    [MemberData(nameof(OtherKicks))]
    public void Places_JLSTAndZ_AreThePublishedKicks(int turns, bool clockwise, int[] kicks)
    {
        foreach (var piece in (Polyform<GridStep, SquareCells>[])[Tetrominoes.J, Tetrominoes.L, Tetrominoes.S, Tetrominoes.T, Tetrominoes.Z])
        {
            Assert.Equal(Expected(OtherCorners, turns, clockwise, kicks), SuperRotation.Places(piece, turns, clockwise));
        }
    }

    [Theory]
    [MemberData(nameof(BarKicks))]
    public void Places_I_AreThePublishedKicks(int turns, bool clockwise, int[] kicks) =>
        Assert.Equal(Expected(BarCorners, turns, clockwise, kicks), SuperRotation.Places(Tetrominoes.I, turns, clockwise));

    [Fact]
    public void Places_O_NeverMovesIt()
    {
        foreach (var turns in Enumerable.Range(0, 4))
        {
            Assert.Equal(GridStep.AdditiveIdentity, Assert.Single(SuperRotation.Places(Tetrominoes.O, turns, clockwise: true)));
            Assert.Equal(GridStep.AdditiveIdentity, Assert.Single(SuperRotation.Places(Tetrominoes.O, turns, clockwise: false)));
        }
    }

    [Fact]
    public void Places_APieceAlreadyTurned_IsRefused()
    {
        Assert.Throws<ArgumentException>(() => SuperRotation.Places(Tetrominoes.T.Turned(1), 0, clockwise: true));
        Assert.Equal(GridStep.AdditiveIdentity, Assert.Single(CornerRotation.Places(Tetrominoes.T.Turned(1), 0, clockwise: true)));
    }

    private static IEnumerable<GridStep> Expected(GridStep[] corners, int turns, bool clockwise, int[] kicks)
    {
        var next = (turns + (clockwise ? 1 : 3)) % 4;

        return kicks.Chunk(2).Select(kick => new GridStep(
            corners[next].DeltaRow - corners[turns].DeltaRow - kick[1], corners[next].DeltaCol - corners[turns].DeltaCol + kick[0]));
    }
}
