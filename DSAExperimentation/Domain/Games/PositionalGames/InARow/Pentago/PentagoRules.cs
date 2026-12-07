using System.Collections.Immutable;
using System.Numerics;

namespace DSAExperimentation.Domain.Games.PositionalGames.InARow.Pentago;

// Pentago's rules on boards of at most 64 cells, a player's marbles a bit mask. A turn places a marble
// and then turns one block a quarter of a turn, clockwise or anticlockwise, which carries every
// marble in the block, both players', to its turned cell. A player wins with k in a row along the
// m,n,k game's lines (MnkGame), and wins at once if the marble placed makes one, before any turn; a
// turn that gives both players a line draws, and so does a full board with none. Each block's two
// turns are cell maps built once, a quarter turn taking the block's row r and column c to row c and
// column side - 1 - r, and each line a mask, so a turn and a win check are a few mask operations.
/// <summary>Pentago's rules: a block's quarter turns, and lines, on bit-mask boards of at most 64 cells.</summary>
/// <typeparam name="TShape">The board's shape, such as <see cref="ClassicPentago"/>.</typeparam>
public static class PentagoRules<TShape>
    where TShape : struct, IPentagoShape
{
    private const int Directions = 2;

    // For each block and direction (clockwise at 2b, anticlockwise at 2b + 1), each cell's image.
    private static readonly int[][] Turns = BuildTurns();

    private static readonly ImmutableArray<ulong> LineMasks = BuildLineMasks();

    /// <summary>How many blocks the board has: the blocks along a side, squared.</summary>
    public static int BlockCount => BlocksPerSide * BlocksPerSide;

    /// <summary>How many winning lines the board has.</summary>
    public static int LineCount => LineMasks.Length;

    private static int BlocksPerSide => TShape.Columns / TShape.BlockSide;

    /// <summary>Finds the cell a quarter turn of a block carries a cell to; a cell outside the block stays.</summary>
    /// <param name="cell">The cell, numbered row by row.</param>
    /// <param name="block">The block turned, numbered row by row from 0.</param>
    /// <param name="clockwise">Whether the block turns clockwise.</param>
    /// <returns>The cell's place after the turn.</returns>
    public static int Turned(int cell, int block, bool clockwise) => Turns[TurnIndex(block, clockwise)][cell];

    /// <summary>Turns a block of a mask a quarter of a turn.</summary>
    /// <param name="marbles">A player's marbles.</param>
    /// <param name="block">The block turned.</param>
    /// <param name="clockwise">Whether the block turns clockwise.</param>
    /// <returns>The marbles after the turn.</returns>
    public static ulong Turn(ulong marbles, int block, bool clockwise)
    {
        var map = Turns[TurnIndex(block, clockwise)];
        var turned = 0UL;

        for (var rest = marbles; rest != 0; rest &= rest - 1)
        {
            turned |= 1UL << map[BitOperations.TrailingZeroCount(rest)];
        }

        return turned;
    }

    /// <summary>Finds whether a player's marbles hold a winning line.</summary>
    /// <param name="marbles">The player's marbles.</param>
    /// <returns>Whether every cell of some line is among them.</returns>
    public static bool HasLine(ulong marbles)
    {
        foreach (var line in LineMasks)
        {
            if ((marbles & line) == line)
            {
                return true;
            }
        }

        return false;
    }

    private static int TurnIndex(int block, bool clockwise) => (block * Directions) + (clockwise ? 0 : 1);

    private static int[][] BuildTurns()
    {
        var side = TShape.BlockSide;
        var turns = new int[BlockCount * Directions][];

        for (var block = 0; block < BlockCount; block++)
        {
            var top = block / BlocksPerSide * side;
            var left = block % BlocksPerSide * side;
            var clockwise = Enumerable.Range(0, MnkGame<TShape>.CellCount).ToArray();
            var anticlockwise = Enumerable.Range(0, MnkGame<TShape>.CellCount).ToArray();

            for (var row = 0; row < side; row++)
            {
                for (var column = 0; column < side; column++)
                {
                    var cell = MnkGame<TShape>.CellAt(top + row, left + column);
                    clockwise[cell] = MnkGame<TShape>.CellAt(top + column, left + side - 1 - row);
                    anticlockwise[clockwise[cell]] = cell;
                }
            }

            turns[TurnIndex(block, clockwise: true)] = clockwise;
            turns[TurnIndex(block, clockwise: false)] = anticlockwise;
        }

        return turns;
    }

    private static ImmutableArray<ulong> BuildLineMasks()
    {
        var lines = MnkGame<TShape>.Lines;
        var masks = ImmutableArray.CreateBuilder<ulong>(lines.Count);

        for (var line = 0; line < lines.Count; line++)
        {
            var mask = 0UL;

            foreach (var cell in lines.CellsOf(line))
            {
                mask |= 1UL << cell;
            }

            masks.Add(mask);
        }

        return masks.MoveToImmutable();
    }
}
