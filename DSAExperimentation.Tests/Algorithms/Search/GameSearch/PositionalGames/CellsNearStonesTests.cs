using DSAExperimentation.Algorithms.Search.GameSearch.PositionalGames;
using DSAExperimentation.Domain.Games.PositionalGames;
using DSAExperimentation.Domain.Games.PositionalGames.InARow;
using DSAExperimentation.Tests.Algorithms.Search.GameSearch.PositionalGames.Fixtures;
using Gomoku = DSAExperimentation.Domain.Games.PositionalGames.InARow.InARowGame<
    DSAExperimentation.Domain.Games.PositionalGames.InARow.GomokuBoard,
    DSAExperimentation.Domain.Games.PositionalGames.InARow.KOrMore>;

namespace DSAExperimentation.Tests.Algorithms.Search.GameSearch.PositionalGames;

// The candidates against every open cell's distance to the nearest stone, counted cell by cell; the
// middle of an empty board; and a board whose holes cut its one stone off, where every cell is kept.
public sealed partial class CellsNearStonesTests
{
    private static readonly Gomoku Game = new(MnkGame<GomokuBoard>.Board);

    public static TheoryData<string[], int> Positions => new()
    {
        { GomokuPositions.DoubleFour, 1 },
        { GomokuPositions.DoubleFour, 2 },
        { GomokuPositions.SixFoursDeep, 1 },
        { GomokuPositions.CounterFour, 3 },
    };

    [Theory]
    [MemberData(nameof(Positions))]
    public void MoveOf_EveryCandidate_IsAnOpenCellWithinReach(string[] rows, int reach)
    {
        var position = GomokuDiagram.Position(rows);
        var (mover, opponent) = GomokuDiagram.Cells(rows);
        int[] stones = [.. mover, .. opponent];
        var expected = Enumerable.Range(0, GomokuBoard.Size * GomokuBoard.Size)
            .Where(cell => !stones.Contains(cell) && stones.Any(stone => StepsBetween(cell, stone) <= reach));

        Assert.Equal(expected, Candidates(Game, position, reach));
    }

    [Fact]
    public void MoveOf_AnEmptyBoard_IsTheMiddleCell() =>
        Assert.Equal([GomokuDiagram.Cell(7, 7)], Candidates(Game, default, 1));

    [Fact]
    public void MoveOf_AStoneCutOffByHoles_KeepsEveryOpenCell()
    {
        int[] around = [GomokuDiagram.Cell(0, 1), GomokuDiagram.Cell(1, 0), GomokuDiagram.Cell(1, 1)];
        var game = new Gomoku(new BoardMask(GomokuBoard.Size * GomokuBoard.Size, around));
        var corner = game.Next(default, 0);

        Assert.Equal((GomokuBoard.Size * GomokuBoard.Size) - 4, Candidates(game, corner, 1).Count);
    }

    [Fact]
    public void Constructor_AReachOfNothing_Throws() =>
        Assert.Throws<ArgumentOutOfRangeException>(() => new CellsNearStones<GomokuBoard, KOrMore>(Game, 0));

    private static List<int> Candidates(Gomoku game, Bitboard256Position position, int reach)
    {
        var near = new CellsNearStones<GomokuBoard, KOrMore>(game, reach);

        return [.. Enumerable.Range(0, near.Count(position)).Select(candidate => game.ChoiceOf(position, near.MoveOf(position, candidate)))];
    }

    private static int StepsBetween(int cell, int other) => Math.Max(
        Math.Abs((cell / GomokuBoard.Size) - (other / GomokuBoard.Size)),
        Math.Abs((cell % GomokuBoard.Size) - (other % GomokuBoard.Size)));

    [Fact]
    public void Reach_ByDefault_IsOne() => Assert.Equal(1, default(CellsNearStones<GomokuBoard, KOrMore>).Reach);
}
