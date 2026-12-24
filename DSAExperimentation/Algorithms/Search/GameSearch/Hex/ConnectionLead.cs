using DSAExperimentation.Domain.Games.Hex;
using DSAExperimentation.Domain.Mathematics.Algebra.Game;

namespace DSAExperimentation.Algorithms.Search.GameSearch.Hex;

// How many stones a player still needs is a shortest path from one of their sides to the other, on which
// their own stones cost nothing, empty cells one and the opponent's cannot be crossed. The player who
// needs fewer is ahead. With 0 and 1 as the only costs the path is found in rounds, each adding the
// empty cells next to what was reached and then every own stone joined to them, all of it on bit masks.
/// <summary>Estimates a Hex position by how many fewer stones the player to move needs than the opponent.</summary>
/// <param name="side">The board's side, 1 to <see cref="HexCells.MaxSide"/>.</param>
public readonly struct ConnectionLead(int side) : IStaticEvaluation<HexPosition, int>
{
    /// <summary>What a win should be worth beside this estimate: more than any lead.</summary>
    public const int WinStakes = 1_000;

    private readonly HexCells _cells = new(side);

    /// <inheritdoc/>
    public int Evaluate(HexPosition state) =>
        StonesNeeded(state, HexCells.OpponentOf(state.ToMove)) - StonesNeeded(state, state.ToMove);

    /// <summary>Counts the stones a player must add to join their sides if the opponent never answers.</summary>
    /// <param name="position">The position.</param>
    /// <param name="player">The player.</param>
    /// <returns>The fewest stones, 0 when the sides are joined; one more than the board's cells when they cannot be.</returns>
    public int StonesNeeded(HexPosition position, HexPlayer player)
    {
        var own = HexCells.StonesOf(position, player);
        var open = _cells.All & ~position.Occupied;
        var near = _cells.NearSide(player);
        var far = _cells.FarSide(player);
        var reached = WithJoined(near & own, own);

        for (var stones = 0; ; stones++)
        {
            if ((reached & far) != 0)
            {
                return stones;
            }

            var added = (near | _cells.Around(reached)) & open & ~reached;

            if (added == 0)
            {
                return (_cells.Side * _cells.Side) + 1;
            }

            reached = WithJoined(reached | added, own);
        }
    }

    private ulong WithJoined(ulong reached, ulong own)
    {
        while (true)
        {
            var joined = _cells.Around(reached) & own & ~reached;

            if (joined == 0)
            {
                return reached;
            }

            reached |= joined;
        }
    }
}
