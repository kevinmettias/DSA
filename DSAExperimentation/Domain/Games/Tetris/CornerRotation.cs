using System.Collections.Immutable;
using DSAExperimentation.Relations.Spaces.Lattices;
using DSAExperimentation.Relations.Spaces.Lattices.Polyforms;

namespace DSAExperimentation.Domain.Games.Tetris;

/// <summary>Turns a piece in place: its box keeps its top-left corner, and nothing else is tried.</summary>
public readonly struct CornerRotation : IRotationSystem
{
    /// <inheritdoc/>
    public static ImmutableArray<GridStep> Places(Polyform<GridStep, SquareCells> piece, int turns, bool clockwise) => [GridStep.AdditiveIdentity];
}
