namespace DSAExperimentation.Domain.Mathematics.Algebra.Game;

/// <summary>A finite two-player Bayesian game with independent private types.</summary>
/// <param name="playerOnePriors">Prior probabilities of player one's types.</param>
/// <param name="playerTwoPriors">Prior probabilities of player two's types.</param>
/// <param name="playerOnePayoffs">Payoffs[typeOne][typeTwo][actionOne][actionTwo].</param>
/// <param name="playerTwoPayoffs">Payoffs[typeOne][typeTwo][actionOne][actionTwo].</param>
public sealed class BayesianGame(
    double[] playerOnePriors,
    double[] playerTwoPriors,
    double[][][][] playerOnePayoffs,
    double[][][][] playerTwoPayoffs)
{
    /// <summary>Player one's prior distribution.</summary>
    public IReadOnlyList<double> PlayerOnePriors => playerOnePriors;

    /// <summary>Player two's prior distribution.</summary>
    public IReadOnlyList<double> PlayerTwoPriors => playerTwoPriors;

    /// <summary>Checks a pure type-contingent strategy profile for Bayesian Nash equilibrium.</summary>
    /// <param name="playerOneStrategy">The action chosen for each of player one's types.</param>
    /// <param name="playerTwoStrategy">The action chosen for each of player two's types.</param>
    /// <param name="tolerance">The dominance tolerance.</param>
    /// <returns>True when no player can profit by a unilateral type-wise deviation.</returns>
    public bool IsPureEquilibrium(
        int[] playerOneStrategy, int[] playerTwoStrategy, double tolerance = 1e-12)
    {
        ArgumentNullException.ThrowIfNull(playerOneStrategy);
        ArgumentNullException.ThrowIfNull(playerTwoStrategy);
        if (playerOneStrategy.Length != playerOnePriors.Length
            || playerTwoStrategy.Length != playerTwoPriors.Length)
        {
            return false;
        }

        var actionCount = playerOneStrategy.Length > 0 && playerTwoStrategy.Length > 0
            ? playerOnePayoffs[0][0].Length
            : 0;
        var secondActionCount = actionCount > 0 ? playerOnePayoffs[0][0][0].Length : 0;

        for (var typeOne = 0; typeOne < playerOnePriors.Length; typeOne++)
        {
            var chosen = ExpectedPayoffOne(playerOneStrategy[typeOne], playerOneStrategy.Length, playerTwoStrategy, playerOnePayoffs, 1);
            for (var alternative = 0; alternative < actionCount; alternative++)
            {
                if (ExpectedPayoffOne(alternative, playerOneStrategy.Length, playerTwoStrategy, playerOnePayoffs, typeOne) > chosen + tolerance)
                {
                    return false;
                }
            }
        }

        for (var typeTwo = 0; typeTwo < playerTwoPriors.Length; typeTwo++)
        {
            var chosen = ExpectedPayoffTwo(playerOneStrategy, playerTwoStrategy[typeTwo], playerTwoPayoffs, typeTwo);
            for (var alternative = 0; alternative < actionCount; alternative++)
            {
                if (ExpectedPayoffTwo(playerOneStrategy, alternative, playerTwoPayoffs, typeTwo) > chosen + tolerance)
                {
                    return false;
                }
            }
        }

        return true;
    }

    private double ExpectedPayoffOne(
        int actionOne, int playerOneTypeCount, int[] playerTwoStrategy, double[][][][] payoffs, int typeOne)
    {
        var total = 0.0;
        for (var typeTwo = 0; typeTwo < playerTwoPriors.Length; typeTwo++)
        {
            total += playerTwoPriors[typeTwo] * payoffs[typeOne][typeTwo][actionOne][playerTwoStrategy[typeTwo]];
        }

        return total;
    }

    private double ExpectedPayoffTwo(
        int[] playerOneStrategy, int actionTwo, double[][][][] payoffs, int typeTwo)
    {
        var total = 0.0;
        for (var typeOne = 0; typeOne < playerOnePriors.Length; typeOne++)
        {
            total += playerOnePriors[typeOne] * payoffs[typeOne][typeTwo][playerOneStrategy[typeOne]][actionTwo];
        }

        return total;
    }
}
