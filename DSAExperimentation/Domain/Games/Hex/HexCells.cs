namespace DSAExperimentation.Domain.Games.Hex;

// The board's adjacency on bit masks, for boards of at most 64 cells, where a position is two words: the
// cells next to a set of cells are the set shifted in the six directions, with the columns that would
// wrap round masked off. It is HexBoard's grid of neighbors in the form a search wants. The side is kept less one and
// the masks with the first cell's bit turned over, so the default value of the type is the board of one cell.
/// <summary>Hex's cells as bit masks: neighbors and sides, on a board of at most 64 cells.</summary>
public readonly struct HexCells
{
    // The largest side whose cells fit one word.
    private const int MaxSide = 8;
    private const int WordBits = 64;

    private const ulong FirstCell = 1;

    private readonly int _sideLessOne;
    private readonly ulong _turnedAll;
    private readonly ulong _turnedFirstColumn;
    private readonly ulong _turnedLastColumn;

    /// <summary>Initializes the masks of a board.</summary>
    /// <param name="side">The rhombus's side, 1 to 8.</param>
    public HexCells(int side)
    {
        ArgumentOutOfRangeException.ThrowIfLessThan(side, 1);
        ArgumentOutOfRangeException.ThrowIfGreaterThan(side, MaxSide);
        _sideLessOne = side - 1;
        _turnedAll = FirstCell ^ (ulong.MaxValue >> (WordBits - (side * side)));
        var firstColumn = 0UL;

        for (var row = 0; row < side; row++)
        {
            firstColumn |= FirstCell << (row * side);
        }

        _turnedFirstColumn = FirstCell ^ firstColumn;
        _turnedLastColumn = FirstCell ^ (firstColumn << (side - 1));
    }

    /// <summary>The rhombus's side; 1 by default.</summary>
    public int Side => _sideLessOne + 1;

    /// <summary>Every cell of the board.</summary>
    public ulong All => FirstCell ^ _turnedAll;

    private ulong FirstColumn => FirstCell ^ _turnedFirstColumn;

    private ulong LastColumn => FirstCell ^ _turnedLastColumn;

    /// <summary>Finds the cells next to any cell of a set.</summary>
    /// <param name="cells">The set.</param>
    /// <returns>Every neighbor of the set's cells, some of which may be in the set.</returns>
    public ulong Around(ulong cells)
    {
        var notInFirst = cells & ~FirstColumn;
        var notInLast = cells & ~LastColumn;

        return All & ((notInFirst >> 1) | (notInLast << 1)
            | (cells >> Side) | (cells << Side)
            | (notInLast >> _sideLessOne) | (notInFirst << _sideLessOne));
    }

    /// <summary>Finds the side a player's chain starts from: the top row, or the left column.</summary>
    /// <param name="player">The player.</param>
    /// <returns>The side's cells.</returns>
    public ulong NearSide(HexPlayer player) => player == HexPlayer.Vertical ? All & ((1UL << Side) - 1) : FirstColumn;

    /// <summary>Finds the side a player's chain must reach: the bottom row, or the right column.</summary>
    /// <param name="player">The player.</param>
    /// <returns>The side's cells.</returns>
    public ulong FarSide(HexPlayer player) =>
        player == HexPlayer.Vertical ? NearSide(player) << (Side * _sideLessOne) : LastColumn;

    /// <summary>Finds a player's stones.</summary>
    /// <param name="position">The position.</param>
    /// <param name="player">The player.</param>
    /// <returns>The cells the player holds.</returns>
    public static ulong StonesOf(HexPosition position, HexPlayer player) =>
        player == HexPlayer.Vertical ? position.Vertical : position.Horizontal;

    /// <summary>Finds a player's opponent.</summary>
    /// <param name="player">The player, not <see cref="HexPlayer.None"/>.</param>
    /// <returns>The other player.</returns>
    public static HexPlayer OpponentOf(HexPlayer player) =>
        player == HexPlayer.Vertical ? HexPlayer.Horizontal : HexPlayer.Vertical;
}
