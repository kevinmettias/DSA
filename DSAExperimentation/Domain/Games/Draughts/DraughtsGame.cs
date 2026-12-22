using DSAExperimentation.Domain.Mathematics.Algebra;
using DSAExperimentation.Domain.Mathematics.Algebra.Game;

namespace DSAExperimentation.Domain.Games.Draughts;

// Draughts as a two-player alternating game a generic solver plays: a move is one of the position's
// moves in DraughtsRules' order, and a player left without a move, every piece taken or blocked, has
// lost. A win or a loss is all the rules decide; the draw by agreement or repetition that tournament
// play adds is not a rule of the moves.
/// <summary>Draughts as an alternating game over its positions.</summary>
/// <typeparam name="TRules">The rule set, such as <see cref="EnglishDraughts"/>.</typeparam>
public readonly struct DraughtsGame<TRules> : IAlternatingGame<DraughtsPosition, int>
    where TRules : struct, IDraughtsRules
{
    private const int Loss = -1;

    /// <summary>Counts the moves: every capture sequence when one is open, else every step and slide.</summary>
    /// <param name="state">The position.</param>
    /// <returns>How many moves the player to move has; zero when they have lost.</returns>
    public int MoveCount(DraughtsPosition state) => DraughtsRules<TRules>.Moves(state).Count;

    /// <summary>Plays a move.</summary>
    /// <param name="state">The position before the move.</param>
    /// <param name="move">The move's number, from 0 below <see cref="MoveCount"/>.</param>
    /// <returns>The position after the move.</returns>
    public DraughtsPosition Next(DraughtsPosition state, int move) => DraughtsRules<TRules>.Moves(state)[move];

    /// <summary>Nothing: draughts is won or lost only at its end.</summary>
    /// <param name="state">The position before the move.</param>
    /// <param name="move">The move.</param>
    /// <returns>Zero.</returns>
    public int Gain(DraughtsPosition state, int move) => 0;

    /// <summary>A loss: the player to move has no move.</summary>
    /// <param name="state">The finished position.</param>
    /// <returns>-1.</returns>
    public int ValueWhenOver(DraughtsPosition state) => Loss;
}
