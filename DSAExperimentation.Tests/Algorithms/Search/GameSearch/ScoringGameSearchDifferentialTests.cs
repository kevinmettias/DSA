using DSAExperimentation.Domain.Mathematics.Algebra;
using DSAExperimentation.Algorithms.Search.GameSearch;
using DSAExperimentation.Tests.Algorithms.Search.GameSearch.Fixtures;
using DSAExperimentation.Domain.Mathematics.Algebra.Game;

namespace DSAExperimentation.Tests.Algorithms.Search.GameSearch;

// The review's adversarial-search family, the scoring configuration: on seeded end-pick rows - up to
// ten numbers from both signs - the memoized exact negamax, alpha-beta searched to the full length
// under two move orders, and a plain recursive definition must all agree. The definition is written
// directly as the game states it (a move's gain less the opponent's value of the successor, the best
// over the moves), so the engine's cache and the alpha-beta pruning are checked against the rule, not
// against each other.
public sealed partial class ScoringGameSearchDifferentialTests
{
    private const int TrialCount = 100;

    [Fact]
    public void Engines_AgreeWithThePlainDefinitionOnRandomRows()
    {
        var random = new Random(864209);

        for (var trial = 0; trial < TrialCount; trial++)
        {
            var row = new int[random.Next(0, 11)];

            for (var index = 0; index < row.Length; index++)
            {
                row[index] = random.Next(-20, 21);
            }

            var game = new EndPickGame(row);
            var start = (Left: 0, Right: row.Length - 1);
            var expected = PlainValue(game, start);

            Assert.Equal(expected, Negamax.Value<EndPickGame, (int Left, int Right), int>(game, start));
            AssertAlphaBetaMatches<MoveNumberOrder<(int, int)>>(game, start, row.Length, expected);
            AssertAlphaBetaMatches<ReversedMoveOrder<(int, int)>>(game, start, row.Length, expected);
        }
    }

    private static void AssertAlphaBetaMatches<TOrdering>(
        EndPickGame game,
        (int Left, int Right) start,
        int depth,
        int expected)
        where TOrdering : struct, IMoveOrdering<(int, int)> =>
        Assert.Equal(
            expected,
            AlphaBeta.Value<EndPickGame, ZeroEvaluation<(int, int)>, TOrdering, (int, int), int>(
                game, default, default, start, depth));

    // The game's own definition: the best over the moves of the move's gain less the opponent's value
    // of the successor, with no cache and no pruning.
    private static int PlainValue(EndPickGame game, (int Left, int Right) state)
    {
        var moveCount = game.MoveCount(state);

        if (moveCount == 0)
        {
            return game.ValueWhenOver(state);
        }

        var best = int.MinValue;

        for (var move = 0; move < moveCount; move++)
        {
            var gain = game.Gain(state, move);
            var reply = PlainValue(game, game.Next(state, move));

            best = Math.Max(best, gain - reply);
        }

        return best;
    }
}
