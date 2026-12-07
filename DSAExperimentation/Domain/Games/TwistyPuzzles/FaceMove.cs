using DSAExperimentation.Domain.Mathematics.Algebra.Monoids.Groups.Permutations;

namespace DSAExperimentation.Domain.Games.TwistyPuzzles;

// One move of the half-turn metric: a face turned clockwise, as one looks at it, by one, two or three
// quarter turns, the cubers' R, R2 and R' (three quarter turns clockwise is one counterclockwise).
// Every such move counts one, the metric God's numbers are stated in.
/// <summary>A face turned one, two or three quarter turns clockwise: one move of the half-turn metric.</summary>
/// <param name="Face">The face turned.</param>
/// <param name="QuarterTurns">How many clockwise quarter turns: 1, 2 or 3.</param>
public readonly record struct FaceMove(CubeFace Face, int QuarterTurns)
{
    /// <summary>The permutation the move makes of a cube's stickers.</summary>
    /// <param name="cube">The cube.</param>
    /// <returns>The face's quarter turn composed with itself QuarterTurns times.</returns>
    public Permutation On(RubiksCube cube)
    {
        var turn = cube.FaceTurn(Face);
        var move = turn;

        for (var quarter = 1; quarter < QuarterTurns; quarter++)
        {
            move = turn.After(move);
        }

        return move;
    }
}
