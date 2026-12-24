using DSAExperimentation.Domain.Mathematics.Algebra.Monoids.Groups.Permutations;

namespace DSAExperimentation.Domain.Games.TwistyPuzzles;

/// <summary>A turn of any layer of a cube, outer or inner.</summary>
/// <param name="Axis">The axis the layer turns about: 0 for x, 1 for y, 2 for z.</param>
/// <param name="Layer">The layer, from 0 at the axis's negative end.</param>
/// <param name="QuarterTurns">How many quarter turns, anticlockwise as seen from the axis's positive end.</param>
public readonly record struct LayerMove(int Axis, int Layer, int QuarterTurns)
{
    /// <summary>Finds what the move does to a cube's stickers.</summary>
    /// <param name="cube">The cube.</param>
    /// <returns>The permutation of the cube's stickers.</returns>
    public Permutation On(RubiksCube cube) => cube.LayerTurn(Axis, Layer, QuarterTurns);
}
