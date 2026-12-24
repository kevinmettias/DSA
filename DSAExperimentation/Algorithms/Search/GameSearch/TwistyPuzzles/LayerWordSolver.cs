using DSAExperimentation.Domain.Games.TwistyPuzzles;
using DSAExperimentation.Domain.Mathematics.Algebra.Monoids.Groups.Permutations;

namespace DSAExperimentation.Algorithms.Search.GameSearch.TwistyPuzzles;

// A cube of any side solved with nothing known about it but its moves: an arrangement of the stickers is
// an element of the group the layer turns generate, and a word for its inverse is a solution
// (GeneratorWords). Every sticker counts, the centers' too, so on a side of four or more even the
// interchangeable center stickers go home. The solutions are long, about a hundred moves
// for a side of three, 350 for four and 800 for five, where TwoPhaseCubeSolver and PocketCubeSolver,
// built for their sides, need about twenty and at most eleven.
/// <summary>Solves a cube of any side by writing its arrangement in the layer turns.</summary>
public sealed class LayerWordSolver
{
    private const int Axes = 3;
    private const int FullTurn = 4;

    private readonly GeneratorWords _words;

    /// <summary>Initializes the solver, finding a word for each representative of the cube's group.</summary>
    /// <param name="side">The cube's side, one or more; the work grows steeply with it.</param>
    /// <param name="rounds">How many rounds of shortening to make at least, 0 or more; finding every word may take some itself.</param>
    public LayerWordSolver(int side, int rounds)
    {
        Cube = new(side);
        _words = new(Cube.Facelets.Length, [.. Enumerable.Range(0, Axes * side).Select(turn => MoveOf(new(turn, IsInverse: false)).On(Cube))], rounds);
    }

    /// <summary>The cube solved.</summary>
    public RubiksCube Cube { get; }

    /// <summary>Finds moves that solve an arrangement.</summary>
    /// <param name="position">The stickers' arrangement: where each one is.</param>
    /// <returns>The moves, first to last, after which every sticker is home.</returns>
    /// <exception cref="ArgumentException">The arrangement is not one layer turns reach.</exception>
    public LayerMove[] Solve(Permutation position)
    {
        if (!_words.TryWrite(position.Inverse(), out var word))
        {
            throw new ArgumentException("The arrangement is not one that turning layers reaches.", nameof(position));
        }

        var moves = new List<LayerMove>();

        foreach (var step in word)
        {
            AddMerged(moves, MoveOf(step));
        }

        return [.. moves];
    }

    private LayerMove MoveOf(GeneratorStep step) =>
        new(step.Generator / Cube.Side, step.Generator % Cube.Side, step.IsInverse ? FullTurn - 1 : 1);

    // Layers about one axis turn independently, so a move joins an earlier one of its own layer when only
    // moves about that axis lie between, and four quarter turns are none.
    private static void AddMerged(List<LayerMove> moves, LayerMove move)
    {
        for (var index = moves.Count - 1; index >= 0 && moves[index].Axis == move.Axis; index--)
        {
            if (moves[index].Layer != move.Layer)
            {
                continue;
            }

            var turns = (moves[index].QuarterTurns + move.QuarterTurns) % FullTurn;

            if (turns == 0)
            {
                moves.RemoveAt(index);
            }
            else
            {
                moves[index] = move with { QuarterTurns = turns };
            }

            return;
        }

        moves.Add(move);
    }
}
