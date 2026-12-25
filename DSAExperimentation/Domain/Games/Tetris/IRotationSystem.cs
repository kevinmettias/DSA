using System.Collections.Immutable;
using DSAExperimentation.Relations.Spaces.Lattices;
using DSAExperimentation.Relations.Spaces.Lattices.Polyforms;

namespace DSAExperimentation.Domain.Games.Tetris;

// Which cells a piece covers when turned is the polyomino's own (Polyform.Turned); where they go is the
// game's choice, and the versions of Tetris differ in it. A rotation system lists the places to try, in
// order, and the piece takes the first that is free or does not turn.
/// <summary>Where a piece goes when it is turned: the places tried, in order.</summary>
public interface IRotationSystem
{
    /// <summary>Lists the places tried when a piece turns a quarter turn.</summary>
    /// <param name="piece">The piece as it enters the well.</param>
    /// <param name="turns">How many clockwise quarter turns it has made, 0 to 3.</param>
    /// <param name="clockwise">Which way it turns now.</param>
    /// <returns>Each place as the step from its box's top-left corner to that of the turned piece's box.</returns>
    static abstract ImmutableArray<GridStep> Places(Polyform<GridStep, SquareCells> piece, int turns, bool clockwise);
}
