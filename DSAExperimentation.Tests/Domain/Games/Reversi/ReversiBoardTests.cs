using DSAExperimentation.Domain.Games.Reversi;

namespace DSAExperimentation.Tests.Domain.Games.Reversi;

// The openings: four crossed discs at the center and four legal first moves on 4x4 and on Othello's
// 8x8; a disc closing runs along several directions at once; a taken cell and a move that closes
// nothing are illegal; and random positions held to a reference that walks each direction itself.
public sealed partial class ReversiBoardTests
{
    private const int RandomPositions = 500;

    [Fact]
    public void Start_CrossesFourDiscsAtTheCenter()
    {
        Assert.Equal((Mask(6, 9), Mask(5, 10)), new ReversiBoard(4).Start);
        Assert.Equal((Mask(28, 35), Mask(27, 36)), ReversiBoard.Othello.Start);
    }

    [Fact]
    public void Moves_FromTheStart_AreTheFourOpenings()
    {
        var small = new ReversiBoard(4);
        var (first, second) = small.Start;

        Assert.Equal(Mask(1, 4, 11, 14), small.Moves(first, second));
        Assert.Equal(Mask(19, 26, 37, 44), ReversiBoard.Othello.Moves(ReversiBoard.Othello.Start.First, ReversiBoard.Othello.Start.Second));
    }

    [Fact]
    public void Flips_ADiscClosingThreeRuns_TurnsThemAll()
    {
        // On 4x4 a disc on the corner 15 closes the opponent's run up its column (11, 7) against the
        // mover's 3, along its row (14, 13) against 12, and along the diagonal (10, 5) against 0.
        var opponent = Mask(5, 7, 10, 11, 13, 14);

        Assert.Equal(opponent, new ReversiBoard(4).Flips(Mask(0, 3, 12), opponent, 15));
    }

    [Fact]
    public void Flips_ARunLeftOpen_IsNotTurned()
    {
        // Without the mover's disc on 3 the column's run reaches the edge open: only the row and the
        // diagonal turn.
        var opponent = Mask(5, 7, 10, 11, 13, 14);

        Assert.Equal(Mask(5, 10, 13, 14), new ReversiBoard(4).Flips(Mask(0, 12), opponent, 15));
    }

    [Fact]
    public void Flips_ATakenCellOrARunEndingOnAnEmptyCell_TurnsNothing()
    {
        var board = new ReversiBoard(4);

        Assert.Equal(0UL, board.Flips(Mask(0), Mask(1), 1));
        Assert.Equal(0UL, board.Flips(Mask(15), Mask(1), 2));
    }

    [Fact]
    public void Flips_RandomPositions_AgreeWithAReferenceWalk()
    {
        var random = new Random(1883);
        var board = new ReversiBoard(6);

        for (var trial = 0; trial < RandomPositions; trial++)
        {
            ulong mover = 0;
            ulong opponent = 0;

            for (var cell = 0; cell < board.CellCount; cell++)
            {
                switch (random.Next(3))
                {
                    case 0: mover |= 1UL << cell; break;
                    case 1: opponent |= 1UL << cell; break;
                }
            }

            for (var cell = 0; cell < board.CellCount; cell++)
            {
                Assert.Equal(ReferenceFlips(board.Side, mover, opponent, cell), board.Flips(mover, opponent, cell));
            }
        }
    }

    private static ulong ReferenceFlips(int side, ulong mover, ulong opponent, int cell)
    {
        if (((mover | opponent) >> cell & 1) != 0)
        {
            return 0;
        }

        var flips = 0UL;

        for (var deltaRow = -1; deltaRow <= 1; deltaRow++)
        {
            for (var deltaColumn = -1; deltaColumn <= 1; deltaColumn++)
            {
                if (deltaRow == 0 && deltaColumn == 0)
                {
                    continue;
                }

                var (row, column, run) = ((cell / side) + deltaRow, (cell % side) + deltaColumn, 0UL);

                while (HoldsDisc(opponent, row, column))
                {
                    run |= 1UL << ((row * side) + column);
                    (row, column) = (row + deltaRow, column + deltaColumn);
                }

                flips |= HoldsDisc(mover, row, column) ? run : 0;
            }
        }

        return flips;

        // Whether the cell at a row and column is on the board and holds one of these discs.
        bool HoldsDisc(ulong discs, int row, int column) =>
            row >= 0 && row < side && column >= 0 && column < side && ((discs >> ((row * side) + column)) & 1) != 0;
    }

    private static ulong Mask(params int[] cells) => cells.Aggregate(0UL, (mask, cell) => mask | (1UL << cell));
}
