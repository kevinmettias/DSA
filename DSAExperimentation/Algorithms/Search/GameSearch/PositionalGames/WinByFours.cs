using DSAExperimentation.Algorithms.Search.GameSearch.Threats;
using DSAExperimentation.Domain.Games.PositionalGames;
using DSAExperimentation.Domain.Games.PositionalGames.InARow;

namespace DSAExperimentation.Algorithms.Search.GameSearch.PositionalGames;

/// <summary>A victory by continuous fours, as a forced win other searches can threaten.</summary>
/// <typeparam name="TShape">The board's columns and rows, and how many in a row win.</typeparam>
/// <typeparam name="TOverline">Whether a run longer than k wins.</typeparam>
/// <param name="game">The game's rules.</param>
public readonly struct WinByFours<TShape, TOverline>(InARowGame<TShape, TOverline> game) : IForcedWin<Bitboard256Position>
    where TShape : struct, IMnkShape
    where TOverline : struct, IOverlineRule
{
    /// <inheritdoc/>
    public bool TryFind(Bitboard256Position state, out int move)
    {
        if (!ContinuousFours.TryFindWin(game, state, out var sequence))
        {
            move = -1;
            return false;
        }

        move = game.OpenCells(state).CountBelow(InARowLines<TShape, TOverline>.BitOf(sequence[0]));
        return true;
    }
}
