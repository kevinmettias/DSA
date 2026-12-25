using DSAExperimentation.Relations.Constraints.Linear;

namespace DSAExperimentation.Domain.Science.Economics;

// A portfolio that costs nothing or less, never loses and sometimes wins is an arbitrage. There is none exactly when each state
// of the future has a price above 0, so that every asset costs the sum of its payoffs at these prices; divided by their sum they
// are probabilities under which all assets have the same mean return (Harrison and Kreps 1979). Both come from one linear program:
// it looks for the portfolio that wins the most, counting what it costs less than nothing, and if that is 0, the prices of its
// constraints give those of the states.
/// <summary>Assets with a price now and a payoff in each of finitely many states later.</summary>
public sealed class FiniteMarket
{
    private const double Tolerance = 1e-9;

    private readonly double[] _prices;
    private readonly double[][] _payoffs;
    private readonly double[] _sizes;

    /// <summary>Creates a market.</summary>
    /// <param name="prices">The price of each asset.</param>
    /// <param name="payoffs">For each state, what each asset pays in it.</param>
    public FiniteMarket(IReadOnlyList<double> prices, IReadOnlyList<double[]> payoffs)
    {
        ArgumentNullException.ThrowIfNull(prices);
        ArgumentNullException.ThrowIfNull(payoffs);

        if (prices.Count == 0 || payoffs.Count == 0 || payoffs.Any(row => row.Length != prices.Count))
        {
            throw new ArgumentException("There must be assets and states, and a payoff for each asset in each state.", nameof(payoffs));
        }

        (_prices, _payoffs) = ([.. prices], [.. payoffs]);

        // An asset can be counted in any unit, so each is measured by its largest number.
        _sizes = [.. prices.Select((price, asset) => Math.Max(Math.Abs(price), payoffs.Max(row => Math.Abs(row[asset])))).Select(size => size > 0 ? size : 1)];
    }

    /// <summary>Finds a portfolio that can win without a chance to lose.</summary>
    /// <returns>How much of each asset to hold, below 0 for what is sold short; null when there is no such portfolio.</returns>
    public double[]? Arbitrage()
    {
        var best = Solve();
        return best.Objective <= Tolerance
            ? null
            : [.. _sizes.Select((size, asset) => (best.Primal[asset] - best.Primal[_sizes.Length + asset]) / size)];
    }

    /// <summary>Finds prices of the states that explain the prices of all assets.</summary>
    /// <returns>For each state the price of 1 paid in it only, above 0; null when there is an arbitrage. Other such prices can exist.</returns>
    public double[]? StatePrices()
    {
        var best = Solve();
        return best.Objective <= Tolerance ? [.. _payoffs.Select((_, state) => (1 + best.Dual[state]) / (1 + best.Dual[_payoffs.Length]))] : null;
    }

    // The unknowns are what is bought and what is sold of each asset. The last constraint only keeps the gain from growing without
    // end.
    private LinearProgramResult Solve()
    {
        double[] Both(IEnumerable<double> row) => [.. row, .. row.Select(value => -value)];
        double[][] gains = [.. _payoffs.Select(row => Both([.. row.Zip(_sizes, (pays, size) => pays / size)]))];
        var cost = Both([.. _prices.Zip(_sizes, (price, size) => price / size)]);
        double[] total = [.. cost.Select((price, place) => gains.Sum(row => row[place]) - price)];

        return SimplexSolver.Maximize(
            [.. gains.Select(row => Array.ConvertAll(row, value => -value)), cost, total],
            [.. new double[gains.Length + 1], 1],
            total);
    }
}
