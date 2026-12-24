using DSAExperimentation.Algorithms.Geometry;

namespace DSAExperimentation.Domain.Mathematics.Relation.Preference;

// The second welfare theorem says that every efficient allocation is what some prices lead to, if everyone starts with what it
// gives them. For linear utilities the prices come from a linear program: weigh the utility of agent i by λ_i and let the price
// of a good be at least what one more unit of it is worth to any agent. The goods then cost at least as much as the weighted
// utilities add up to, and the two are equal, for suitable weights, exactly when nobody can gain without a loss to another. At
// such prices no agent gets more utility for its money than from what it holds.
/// <summary>Prices at which nobody wants to trade, for agents whose utility is linear.</summary>
public static class SupportingPrices
{
    private const double Tolerance = 1e-9;

    // The least weight is 1. With all weights 1 and each price the highest worth of its good, the conditions hold; the program
    // looks for the best change from there, which makes all its bounds nonnegative. A price may go up or down.
    /// <summary>Finds prices that make an allocation a competitive equilibrium when each agent owns what it gives it.</summary>
    /// <param name="utilities">The utility of one unit of each good to each agent, at least 0.</param>
    /// <param name="allocation">How much of each good each agent holds, at least 0.</param>
    /// <returns>The prices, or null when some other allocation is better for one agent and worse for none.</returns>
    public static double[]? Of(IReadOnlyList<double[]> utilities, IReadOnlyList<double[]> allocation)
    {
        ArgumentNullException.ThrowIfNull(utilities);
        ArgumentNullException.ThrowIfNull(allocation);
        var (agents, goods) = (utilities.Count, utilities[0].Length);

        if (allocation.Count != agents || utilities.Concat(allocation).Any(row => row.Length != goods || row.Any(entry => !(entry >= 0))))
        {
            throw new ArgumentException("Every agent needs a utility and an amount, at least 0, for every good.", nameof(allocation));
        }

        double[] highest = [.. Enumerable.Range(0, goods).Select(good => utilities.Max(row => row[good]))];
        double[] totals = [.. Enumerable.Range(0, goods).Select(good => allocation.Sum(row => row[good]))];
        double[] held = [.. utilities.Zip(allocation, (worth, amounts) => worth.Zip(amounts, (unit, amount) => unit * amount).Sum())];

        // The unknowns are what is added to each weight, what is added to each price and what is taken from it.
        double[] Unit(int count, int place, double value) => [.. Enumerable.Range(0, count).Select(own => own == place ? value : 0)];
        var pairs = Enumerable.Range(0, agents * goods).Select(pair => (Agent: pair / goods, Good: pair % goods)).ToArray();
        var change = SimplexSolver.Maximize(
            [.. pairs.Select(pair => (double[])
                [.. Unit(agents, pair.Agent, utilities[pair.Agent][pair.Good]), .. Unit(goods, pair.Good, -1), .. Unit(goods, pair.Good, 1)])],
            [.. pairs.Select(pair => highest[pair.Good] - utilities[pair.Agent][pair.Good])],
            [.. held, .. totals.Select(total => -total), .. totals]);
        var excess = highest.Zip(totals, (price, total) => price * total).Sum();

        return excess - held.Sum() - change.Objective > Tolerance * (1 + excess)
            ? null
            : [.. highest.Select((price, good) => price + change.Primal[agents + good] - change.Primal[agents + goods + good])];
    }
}
