namespace DSAExperimentation.Domain.Games.Hex;

// The board's adjacency on bit masks, for boards of at most 64 cells, where a position is two words: the
// cells next to a set of cells are the set shifted in the six directions, with the columns that would
// wrap round masked off. It is HexBoard's grid of neighbors in the form a search wants.
/// <summary>Hex's cells as bit masks: neighbors and sides, on a board of at most 64 cells.</summary>
public readonly struct HexCells
{
    /// <summary>The largest side whose cells fit one word.</summary>
    public const int MaxSide = 8;

    private const int WordBits = 64;

    private readonly ulong _firstColumn;
    private readonly ulong _lastColumn;

    /// <summary>Initializes the masks of a board.</summary>
    /// <param name="side">The rhombus's side, 1 to <see cref="MaxSide"/>.</param>
    public HexCells(int side)
    {
        ArgumentOutOfRangeException.ThrowIfLessThan(side, 1);
        ArgumentOutOfRangeException.ThrowIfGreaterThan(side, MaxSide);
        Side = side;
        All = ulong.MaxValue >> (WordBits - (side * side));

        for (var row = 0; row < side; row++)
        {
            _firstColumn |= 1UL << (row * side);
        }

        _lastColumn = _firstColumn << (side - 1);
    }

    /// <summary>The rhombus's side.</summary>
    public int Side { get; }

    /// <summary>Every cell of the board.</summary>
    public ulong All { get; }

    /// <summary>Finds the cells next to any cell of a set.</summary>
    /// <param name="cells">The set.</param>
    /// <returns>Every neighbor of the set's cells, some of which may be in the set.</returns>
    public ulong Around(ulong cells)
    {
        var notInFirst = cells & ~_firstColumn;
        var notInLast = cells & ~_lastColumn;

        return All & ((notInFirst >> 1) | (notInLast << 1)
            | (cells >> Side) | (cells << Side)
            | (notInLast >> (Side - 1)) | (notInFirst << (Side - 1)));
    }

    /// <summary>Finds the side a player's chain starts from: the top row, or the left column.</summary>
    /// <param name="player">The player.</param>
    /// <returns>The side's cells.</returns>
    public ulong NearSide(HexPlayer player) => player == HexPlayer.Vertical ? All & ((1UL << Side) - 1) : _firstColumn;

    /// <summary>Finds the side a player's chain must reach: the bottom row, or the right column.</summary>
    /// <param name="player">The player.</param>
    /// <returns>The side's cells.</returns>
    public ulong FarSide(HexPlayer player) =>
        player == HexPlayer.Vertical ? NearSide(player) << (Side * (Side - 1)) : _lastColumn;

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
