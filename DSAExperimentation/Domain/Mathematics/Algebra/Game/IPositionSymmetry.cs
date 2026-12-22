namespace DSAExperimentation.Domain.Mathematics.Algebra.Game;

// A finite group acting on a game's positions (program S, R7): symmetry 0 the identity, each symmetry undone by its
// inverse, and every position's orbit represented by one canonical position. Moves are numbered per position, so a
// symmetry also maps a move of a position to the move of the image that is its image - which needs the position,
// since the image move is a different ordinal there. The laws that make a search's transposition table safe to share
// across an orbit are partly the game's: the image of a move's result is the result of the image move, and every
// symmetry keeps the move count, the outcome and any evaluation a search uses. A static witness, so a table over it
// compiles the group into the search.
//
// Laws: Apply(s, 0) == s; Apply(Apply(s, g), Inverse(g)) == s; Canonicalize(Apply(s, g)) gives the same position as
// Canonicalize(s) for every g, and Apply(s, symmetry) is that position for the symmetry it gives; and, for the game the
// witness is paired with, Next(Apply(s, g), MapMove(s, m, g)) == Apply(Next(s, m), g).
/// <summary>A finite group of symmetries acting on a game's positions and moves, with a canonical position per orbit.</summary>
/// <typeparam name="TState">The position type.</typeparam>
public interface IPositionSymmetry<TState>
{
    /// <summary>Gets how many symmetries the group has; symmetry 0 is the identity.</summary>
    static abstract int Order { get; }

    /// <summary>Maps a position through a symmetry.</summary>
    /// <param name="state">The position.</param>
    /// <param name="symmetry">The symmetry, from 0 below <see cref="Order"/>.</param>
    /// <returns>The image position.</returns>
    static abstract TState Apply(TState state, int symmetry);

    /// <summary>Finds the symmetry that undoes another.</summary>
    /// <param name="symmetry">The symmetry, from 0 below <see cref="Order"/>.</param>
    /// <returns>Its inverse.</returns>
    static abstract int Inverse(int symmetry);

    /// <summary>Maps a move of a position to the move of the image position that is its image.</summary>
    /// <param name="state">The position the move is played in.</param>
    /// <param name="move">The move, numbered as the game numbers the position's moves.</param>
    /// <param name="symmetry">The symmetry, from 0 below <see cref="Order"/>.</param>
    /// <returns>The image move, numbered as the game numbers the image position's moves.</returns>
    static abstract int MapMove(TState state, int move, int symmetry);

    /// <summary>Finds the canonical position of a position's orbit, and a symmetry taking the position to it.</summary>
    /// <param name="state">The position.</param>
    /// <returns>The orbit's canonical position, and a symmetry whose image of the position it is.</returns>
    static abstract (TState Canonical, int Symmetry) Canonicalize(TState state);
}
