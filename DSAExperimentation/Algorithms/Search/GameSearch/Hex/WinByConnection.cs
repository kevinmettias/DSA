using System.Numerics;
using DSAExperimentation.Algorithms.Search.GameSearch.Threats;
using DSAExperimentation.Domain.Games.Hex;

namespace DSAExperimentation.Algorithms.Search.GameSearch.Hex;

/// <summary>Finds a Hex move after which the mover's sides are joined whatever the opponent does.</summary>
/// <param name="side">The board's side, 1 to <see cref="HexCells.MaxSide"/>.</param>
/// <param name="mostPerPair">How many carriers to keep for a pair of points, at least 1.</param>
public readonly struct WinByConnection(int side, int mostPerPair) : IForcedWin<HexPosition>
{
    private readonly HexCells _cells = new(side);

    /// <inheritdoc/>
    public bool TryFind(HexPosition state, out int move)
    {
        var connections = VirtualConnections.Of(_cells, state, state.ToMove, mostPerPair);

        if (!connections.TryJoinSides(out var cell))
        {
            move = -1;
            return false;
        }

        // Moves are numbered by the empty cells in order.
        move = BitOperations.PopCount(_cells.All & ~state.Occupied & ((1UL << cell) - 1));
        return true;
    }
}
