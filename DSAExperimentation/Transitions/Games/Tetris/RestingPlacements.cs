using DSAExperimentation.Domain.Games.Tetris;
using DSAExperimentation.Relations.Spaces.Lattices;
using DSAExperimentation.Relations.Spaces.Lattices.Polyforms;

namespace DSAExperimentation.Transitions.Games.Tetris;

// Every place a piece can come to rest, by breadth-first search over its moves from where it enters. An
// orientation that covers the same cells as another, as the I's two flat ones do, gives the same
// placement, and the one reached first is kept.
/// <summary>The places a piece can be steered to rest in.</summary>
public static class RestingPlacements
{
    /// <summary>Finds every resting place the piece can reach.</summary>
    /// <typeparam name="TRotation">The rotation system.</typeparam>
    /// <param name="well">The well.</param>
    /// <param name="piece">The piece as it enters.</param>
    /// <returns>The places, each covering cells no other does; none when the piece cannot enter.</returns>
    public static List<PiecePlacement> Of<TRotation>(TetrisWell well, Polyform<GridStep, SquareCells> piece)
        where TRotation : struct, IRotationSystem
    {
        var falling = new FallingPiece<TRotation>(well, piece);
        var resting = new List<PiecePlacement>();

        if (!falling.Fits(falling.Entry))
        {
            return resting;
        }

        var covered = new HashSet<(Polyform<GridStep, SquareCells>, int, int)>();
        var turned = Enumerable.Range(0, 4).Select(turns => piece.Turned(turns)).ToArray();
        var seen = new HashSet<PiecePlacement> { falling.Entry };
        var open = new Queue<PiecePlacement>(seen);

        while (open.TryDequeue(out var placement))
        {
            if (falling.Rests(placement) && covered.Add((turned[placement.Turns], placement.Row, placement.Column)))
            {
                resting.Add(placement);
            }

            var moves = falling.MoveCount(placement);

            for (var move = 0; move < moves; move++)
            {
                var next = falling.Next(placement, move);

                if (seen.Add(next))
                {
                    open.Enqueue(next);
                }
            }
        }

        return resting;
    }
}
