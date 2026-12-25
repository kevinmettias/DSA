using DSAExperimentation.Relations.Graphs.Properties;

namespace DSAExperimentation.Transitions.Games;

// Retrograde analysis built from Negamax: every position is valued under a limit of no moves, then of one, then of two.
// The first limit at which a position stops being a draw is how many moves best play lasts from it, since a win is
// forced as soon as the limit allows its quickest line and a loss is certain as soon as it allows its slowest. When a
// limit decides no new position none after it will, because what a limit decides follows from what the one before did.
//
// The recursion and the memo are Negamax's; only the limit is added, and ClockedGame adds it. Every position is valued
// once for each limit tried, where RetrogradeAnalysis works back along every move once, so that is the one to use.
/// <summary>Values every position of a finite game graph by negamax under a growing move limit.</summary>
public static class IterativeDeepening
{
    /// <summary>Values every position of a game as a win, a loss or a draw for the player to move.</summary>
    /// <typeparam name="TGame">The game's rules.</typeparam>
    /// <typeparam name="TPosition">A position, with the player to move implied.</typeparam>
    /// <param name="game">The game's rules, carrying the problem's input.</param>
    /// <returns>Every position's outcome, and how many moves best play lasts from it, by the game's numbering.</returns>
    public static SolvedGame Solve<TGame, TPosition>(TGame game)
        where TGame : struct, IGameGraph<TPosition>
    {
        var clocked = new ClockedGame<TGame, TPosition>(game);
        var memo = new HashVertexMap<(int Position, int MovesLeft), int>();
        var outcomes = new GameOutcome[game.PositionCount];
        var movesToEnd = new int[game.PositionCount];
        var isAnyNew = true;

        for (var limit = 0; isAnyNew; limit++)
        {
            isAnyNew = false;

            for (var position = 0; position < outcomes.Length; position++)
            {
                if (outcomes[position] != GameOutcome.Draw)
                {
                    continue;
                }

                var value = Negamax.Value<
                    ClockedGame<TGame, TPosition>, (int Position, int MovesLeft), int,
                    HashVertexMap<(int Position, int MovesLeft), int>>(clocked, (position, limit), memo);

                if (value != 0)
                {
                    (outcomes[position], movesToEnd[position]) = ((GameOutcome)value, limit);
                    isAnyNew = true;
                }
            }
        }

        return new SolvedGame(outcomes, movesToEnd);
    }
}
