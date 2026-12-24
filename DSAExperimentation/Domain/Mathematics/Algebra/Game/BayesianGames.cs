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

        var hasTypes = playerOneStrategy.Length > 0 && playerTwoStrategy.Length > 0;
        var firstActionCount = hasTypes ? playerOnePayoffs[0][0].Length : 0;
        var secondActionCount = firstActionCount > 0 ? playerOnePayoffs[0][0][0].Length : 0;

        for (var typeOne = 0; typeOne < playerOnePriors.Length; typeOne++)
        {
            var chosen = ExpectedPayoffOne(playerOneStrategy[typeOne], playerTwoStrategy, typeOne);
            for (var alternative = 0; alternative < firstActionCount; alternative++)
            {
                if (ExpectedPayoffOne(alternative, playerTwoStrategy, typeOne) > chosen + tolerance)
                {
                    return false;
                }
            }
        }

        for (var typeTwo = 0; typeTwo < playerTwoPriors.Length; typeTwo++)
        {
            var chosen = ExpectedPayoffTwo(playerOneStrategy, playerTwoStrategy[typeTwo], typeTwo);
            for (var alternative = 0; alternative < secondActionCount; alternative++)
            {
                if (ExpectedPayoffTwo(playerOneStrategy, alternative, typeTwo) > chosen + tolerance)
                {
                    return false;
                }
            }
        }

        return true;
    }

    private double ExpectedPayoffOne(int actionOne, int[] playerTwoStrategy, int typeOne)
    {
        var total = 0.0;
        for (var typeTwo = 0; typeTwo < playerTwoPriors.Length; typeTwo++)
        {
            total += playerTwoPriors[typeTwo] * playerOnePayoffs[typeOne][typeTwo][actionOne][playerTwoStrategy[typeTwo]];
        }

        return total;
    }

    private double ExpectedPayoffTwo(int[] playerOneStrategy, int actionTwo, int typeTwo)
    {
        var total = 0.0;
        for (var typeOne = 0; typeOne < playerOnePriors.Length; typeOne++)
        {
            total += playerOnePriors[typeOne] * playerTwoPayoffs[typeOne][typeTwo][playerOneStrategy[typeOne]][actionTwo];
        }

        return total;
    }
}
