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

    // Whatever two players reach by their plans, they also reach by telling a mediator their types and letting it act for them by
    // the same plans. A lie then has the same effect as acting like another type, and at an equilibrium that does not pay. So
    // whoever designs the rules loses nothing by asking for the types and making the truth the best answer (Myerson 1979).
    /// <summary>The game in which each player only names a type, and the plans then choose the actions.</summary>
    /// <param name="playerOneStrategy">The action that the plan of player one chooses for each type.</param>
    /// <param name="playerTwoStrategy">The action that the plan of player two chooses for each type.</param>
    /// <returns>A game whose actions are the types. Naming the own type gives everyone what the plans gave.</returns>
    public BayesianGame Revealing(int[] playerOneStrategy, int[] playerTwoStrategy)
    {
        ArgumentNullException.ThrowIfNull(playerOneStrategy);
        ArgumentNullException.ThrowIfNull(playerTwoStrategy);

        return new(playerOnePriors, playerTwoPriors, Through(playerOnePayoffs), Through(playerTwoPayoffs));

        double[][][][] Through(double[][][][] payoffs) =>
        [
            .. payoffs.Select(row => row.Select(table =>
                playerOneStrategy.Select(one => playerTwoStrategy.Select(two => table[one][two]).ToArray()).ToArray()).ToArray()),
        ];
    }

    /// <summary>What the players expect before their types are drawn.</summary>
    /// <param name="playerOneStrategy">The action chosen for each of player one's types.</param>
    /// <param name="playerTwoStrategy">The action chosen for each of player two's types.</param>
    /// <returns>The mean payoff of each player.</returns>
    public (double PlayerOne, double PlayerTwo) ExpectedPayoffs(int[] playerOneStrategy, int[] playerTwoStrategy)
    {
        ArgumentNullException.ThrowIfNull(playerOneStrategy);
        ArgumentNullException.ThrowIfNull(playerTwoStrategy);

        return (
            playerOneStrategy.Select((action, type) => playerOnePriors[type] * ExpectedPayoffOne(action, playerTwoStrategy, type)).Sum(),
            playerTwoStrategy.Select((action, type) => playerTwoPriors[type] * ExpectedPayoffTwo(playerOneStrategy, action, type)).Sum());
    }

    /// <summary>Lists the equilibria in which no player mixes.</summary>
    /// <returns>For each, the action of each type of player one and of player two.</returns>
    public IReadOnlyList<(int[] PlayerOne, int[] PlayerTwo)> PureEquilibria() =>
    [
        .. from first in Plans(playerOnePriors.Length, playerOnePayoffs[0][0].Length)
           from second in Plans(playerTwoPriors.Length, playerOnePayoffs[0][0][0].Length)
           where IsPureEquilibrium(first, second)
           select (first, second),
    ];

    // Before the types are drawn a player can only choose a plan, which has an action for each type. As a game of plans this is an
    // ordinary one, and its equilibria are those of this game, also the mixed ones (Harsanyi 1967).
    /// <summary>The game in which each player chooses an action for every type at once.</summary>
    /// <returns>The game of the mean payoffs. The plans are counted like numbers whose first digit is the first type's action.</returns>
    public MatrixGame ToNormalForm()
    {
        int[][] first = [.. Plans(playerOnePriors.Length, playerOnePayoffs[0][0].Length)];
        int[][] second = [.. Plans(playerTwoPriors.Length, playerOnePayoffs[0][0][0].Length)];

        return new MatrixGame(
            [.. first.Select(own => second.Select(other => own.Select((action, type) => playerOnePriors[type] * ExpectedPayoffOne(action, other, type)).Sum()).ToArray())],
            [.. first.Select(other => second.Select(own => own.Select((action, type) => playerTwoPriors[type] * ExpectedPayoffTwo(other, action, type)).Sum()).ToArray())]);
    }

    private static IEnumerable<int[]> Plans(int types, int actions) => Enumerable.Range(0, types).Aggregate(
        (IEnumerable<int[]>)[[]], (plans, _) => plans.SelectMany(_ => Enumerable.Range(0, actions), (plan, action) => (int[])[.. plan, action]));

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
