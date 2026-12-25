using DSAExperimentation.Tests.Transitions.Games.Fixtures;
using DSAExperimentation.Transitions.Games;

namespace DSAExperimentation.Tests.Transitions.Games;

// The review's adversarial-search family, the solved-game configuration: on seeded token graphs -
// up to eight positions, random edges including self-loops and cycles, normal play where a stuck
// player loses - both retrograde solvers must value every position as a fixed-point model does. The
// model iterates the rule directly (a position is lost when it has no moves or every successor is
// won, won when a successor is lost, and drawn when the iteration leaves it unknown), so it shares no
// reverse-degree bookkeeping with either solver.
public sealed partial class RetrogradeAnalysisDifferentialTests
{
    private const int TrialCount = 200;

    [Fact]
    public void BothSolvers_MatchTheFixedPointModelOnRandomGraphs()
    {
        var random = new Random(135791);

        for (var trial = 0; trial < TrialCount; trial++)
        {
            var edges = RandomEdges(random);
            var game = new TokenGraphGame(edges, GameOutcome.Loss);
            var expected = FixedPointOutcomes(edges);
            var solved = RetrogradeAnalysis.Solve<TokenGraphGame, int>(game);
            var byPredecessors = RetrogradeAnalysis.SolveByPredecessors<TokenGraphGame, int>(game);
            var deepened = IterativeDeepening.Solve<TokenGraphGame, int>(game);

            for (var position = 0; position < edges.Length; position++)
            {
                Assert.Equal(expected[position], solved.OutcomeOf(position));
                Assert.Equal(expected[position], byPredecessors.OutcomeOf(position));
                Assert.Equal(expected[position], deepened.OutcomeOf(position));
                Assert.Equal(solved.MovesToEnd(position), byPredecessors.MovesToEnd(position));
                Assert.Equal(solved.MovesToEnd(position), deepened.MovesToEnd(position));
            }
        }
    }

    private static int[][] RandomEdges(Random random)
    {
        var edges = new int[random.Next(1, 9)][];

        for (var position = 0; position < edges.Length; position++)
        {
            edges[position] =
            [
                .. Enumerable.Range(0, random.Next(0, 4))
                    .Select(_ => random.Next(edges.Length))
                    .Distinct(),
            ];
        }

        return edges;
    }

    private static GameOutcome[] FixedPointOutcomes(int[][] edges)
    {
        var outcomes = new GameOutcome?[edges.Length];
        var changed = true;

        while (changed)
        {
            changed = false;

            for (var position = 0; position < edges.Length; position++)
            {
                if (outcomes[position] is not null)
                {
                    continue;
                }

                changed |= TryValue(edges, outcomes, position);
            }
        }

        return [.. outcomes.Select(outcome => outcome ?? GameOutcome.Draw)];
    }

    // One pass of the rule: a position with no moves is lost; one with a lost successor is won; one
    // whose every successor is won is lost. Unknown until every successor is decided, then drawn.
    private static bool TryValue(int[][] edges, GameOutcome?[] outcomes, int position)
    {
        var successors = edges[position];

        if (successors.Length == 0)
        {
            outcomes[position] = GameOutcome.Loss;
            return true;
        }

        if (successors.Any(successor => outcomes[successor] == GameOutcome.Loss))
        {
            outcomes[position] = GameOutcome.Win;
            return true;
        }

        if (successors.All(successor => outcomes[successor] == GameOutcome.Win))
        {
            outcomes[position] = GameOutcome.Loss;
            return true;
        }

        return false;
    }
}
