using DSAExperimentation.Transitions.Games.NormalForm;

namespace DSAExperimentation.Transitions.Games;

/// <summary>What a game over states is worth, and how both players can make sure of it.</summary>
/// <param name="Values">For each state, what the row player wins and the column player loses from there on.</param>
/// <param name="RowStrategies">For each state, the probability of each row.</param>
/// <param name="ColumnStrategies">For each state, the probability of each column.</param>
public sealed record StochasticGameSolution(double[] Values, double[][] RowStrategies, double[][] ColumnStrategies);

// Both players choose at the same time. The choice decides what the column player pays to the row player and the chances of the
// next state, and a payment one step later counts less by a constant factor. If the values of the states were known, each state
// would be a matrix game of the payment now and the discounted value of what follows. Replacing some values by those of these
// games brings any two guesses closer by the discount, so there is one solution, and starting anywhere leads to it. In it a
// player needs to know only the state, not what happened before (Shapley 1953).
/// <summary>A game of two opponents that goes on from state to state, with discounted payments.</summary>
public sealed class StochasticGame
{
    private readonly double[][][] _payments;
    private readonly double[][][][] _chances;
    private readonly double _discount;

    /// <summary>Creates a game.</summary>
    /// <param name="payments">For each state, what each row wins against each column.</param>
    /// <param name="chances">For each state, row and column, the probability of each next state.</param>
    /// <param name="discount">What a payment counts one step later, at least 0 and below 1.</param>
    public StochasticGame(IReadOnlyList<double[][]> payments, IReadOnlyList<double[][][]> chances, double discount)
    {
        ArgumentNullException.ThrowIfNull(payments);
        ArgumentNullException.ThrowIfNull(chances);

        if (!(discount >= 0 && discount < 1))
        {
            throw new ArgumentOutOfRangeException(nameof(discount), discount, "The discount must be at least 0 and below 1.");
        }

        if (chances.Count != payments.Count || payments.Where((game, state) => !Fits(game, chances[state], payments.Count)).Any())
        {
            throw new ArgumentException("Each choice in each state needs a payment and probabilities that add up to 1.", nameof(chances));
        }

        (_payments, _chances, _discount) = ([.. payments], [.. chances], discount);
    }

    /// <summary>Finds the values of the states and strategies that reach them.</summary>
    /// <param name="precision">How far the values may be off.</param>
    /// <returns>The solution.</returns>
    public StochasticGameSolution Solve(double precision = 1e-7)
    {
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(precision);
        var values = new double[_payments.Length];

        // At the start the error is at most the largest payment for ever, and each round multiplies it by the discount.
        for (var error = _payments.Max(game => game.Max(row => row.Max(Math.Abs))) / (1 - _discount); error > precision; error *= _discount)
        {
            values = [.. Enumerable.Range(0, values.Length).Select(state => NormalFormGames.Maximin(GameAt(state, values)))];
        }

        var games = Enumerable.Range(0, values.Length).Select(state => GameAt(state, values)).ToArray();
        return new StochasticGameSolution(
            values, [.. games.Select(NormalFormGames.MaximinStrategy)], [.. games.Select(NormalFormGames.MinimaxStrategy)]);
    }

    private MatrixGame GameAt(int state, double[] values)
    {
        double[][] gains = [.. _payments[state].Zip(_chances[state], (row, next) =>
            row.Zip(next, (payment, chances) => payment + (_discount * chances.Zip(values, (chance, value) => chance * value).Sum())).ToArray())];
        return new MatrixGame(gains, [.. gains.Select(row => Array.ConvertAll(row, gain => -gain))]);
    }

    private static bool Fits(double[][] payments, double[][][] chances, int states) =>
        payments.Length > 0 && payments[0].Length > 0 && chances.Length == payments.Length
        && payments.Zip(chances).All(row => row.First.Length == payments[0].Length && row.Second.Length == payments[0].Length
            && row.Second.All(next => next.Length == states && next.All(chance => chance >= 0) && Math.Abs(next.Sum() - 1) <= 1e-9));
}
