using DSAExperimentation.Domain.Mathematics.Algebra;
using DSAExperimentation.Algorithms.Search.GameSearch;
using DSAExperimentation.Tests.Algorithms.Search.GameSearch.Fixtures;
using DSAExperimentation.Domain.Mathematics.Algebra.Game;

namespace DSAExperimentation.Tests.Algorithms.Search.GameSearch;

// The same games through the predecessor view: every case the hand-laid run answers, answered again
// by the shared reverse relation, plus a position-by-position agreement over each fixture.
public sealed partial class RetrogradeAnalysisTests
{
    [Fact]
    public void SolveByPredecessors_TakeAway_LosesExactlyOnMultiplesOfFour()
    {
        var game = TokenGraphs.TakeAway(MostPerTurn, LargestPile);
        var solved = RetrogradeAnalysis.SolveByPredecessors<TokenGraphGame, int>(game);

        Assert.All(
            Enumerable.Range(0, LargestPile + 1),
            pile => Assert.Equal(ExpectedTakeAwayOutcome(pile), solved.OutcomeOf(pile)));
    }

    [Theory]
    [MemberData(nameof(LoopyOutcomes))]
    public void SolveByPredecessors_LoopyGraph_DrawsWhereNeitherPlayerCanForceAnEnd(
        int vertex, GameOutcome expected)
    {
        var solved = RetrogradeAnalysis.SolveByPredecessors<TokenGraphGame, int>(TokenGraphs.Loopy);

        Assert.Equal(expected, solved.OutcomeOf(vertex));
    }

    [Theory]
    [MemberData(nameof(PathOutcomes))]
    public void SolveByPredecessors_Path_AlternatesFromTheStuckPlayersOutcome(
        GameOutcome whenStuck, GameOutcome[] expected)
    {
        var solved = RetrogradeAnalysis.SolveByPredecessors<TokenGraphGame, int>(TokenGraphs.Path(PathLength, whenStuck));

        Assert.Equal(expected, Enumerable.Range(0, PathLength).Select(solved.OutcomeOf));
    }

    [Fact]
    public void SolveByPredecessors_EveryFixture_AgreesWithSolveOnEveryPosition()
    {
        AssertAgrees(TokenGraphs.TakeAway(MostPerTurn, LargestPile));
        AssertAgrees(TokenGraphs.Loopy);
        AssertAgrees(TokenGraphs.Path(PathLength, GameOutcome.Loss));
        AssertAgrees(TokenGraphs.Path(PathLength, GameOutcome.Win));
        AssertAgrees(TokenGraphs.Path(PathLength, GameOutcome.Draw));
    }

    // Both forms value the same game, so every position's outcome and length of best play is equal.
    private static void AssertAgrees(TokenGraphGame game)
    {
        var handLaid = RetrogradeAnalysis.Solve<TokenGraphGame, int>(game);
        var sharedView = RetrogradeAnalysis.SolveByPredecessors<TokenGraphGame, int>(game);

        Assert.All(
            Enumerable.Range(0, game.PositionCount),
            position =>
            {
                Assert.Equal(handLaid.OutcomeOf(position), sharedView.OutcomeOf(position));
                Assert.Equal(handLaid.MovesToEnd(position), sharedView.MovesToEnd(position));
            });
    }
}
