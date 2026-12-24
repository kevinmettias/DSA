namespace DSAExperimentation.Domain.Mathematics.Relation.Preference;

// Goods come in whole units, so every allocation can be listed and both sides of the first welfare theorem can be
// decided instead of stated: whether prices make every agent content with what it holds, and whether some other
// allocation is better for one agent and worse for none.
/// <summary>A finite economy in which agents trade whole units of goods at given prices.</summary>
/// <param name="endowments">What each agent owns at first, as units of each good.</param>
/// <param name="utility">The utility of a bundle to an agent.</param>
public sealed class ExchangeEconomy(int[][] endowments, Func<int, IReadOnlyList<int>, double> utility)
{
    /// <summary>Every way to give out all units of all goods.</summary>
    /// <returns>The allocations, as a bundle for each agent.</returns>
    public IEnumerable<int[][]> Allocations()
    {
        var totals = Totals();
        return Divide(0, [.. endowments.Select(_ => new int[totals.Length])], totals);
    }

    /// <summary>Whether each agent holds a bundle it can pay for and likes no other affordable bundle better.</summary>
    /// <param name="prices">The price of a unit of each good, at least 0; of a free good, agents ask for up to one unit more than there is.</param>
    /// <param name="allocation">An allocation that gives out every unit.</param>
    /// <returns>True for a competitive equilibrium.</returns>
    public bool IsEquilibrium(int[] prices, int[][] allocation)
    {
        ArgumentNullException.ThrowIfNull(prices);
        if (prices.Length != endowments[0].Length || prices.Any(price => price < 0))
        {
            throw new ArgumentException("Every good needs a price, and no price may be negative.", nameof(prices));
        }

        RequireEveryUnitGivenOut(allocation);

        return Enumerable.Range(0, endowments.Length).All(agent =>
        {
            var wealth = Cost(prices, endowments[agent]);
            return Cost(prices, allocation[agent]) <= wealth
                && Bundles(prices, wealth).All(bundle => utility(agent, bundle) <= utility(agent, allocation[agent]));
        });
    }

    /// <summary>Whether no other allocation is better for some agent and worse for none.</summary>
    /// <param name="allocation">An allocation that gives out every unit.</param>
    /// <returns>True for a Pareto efficient allocation.</returns>
    public bool IsEfficient(int[][] allocation)
    {
        RequireEveryUnitGivenOut(allocation);
        var held = Utilities(allocation);

        return !Allocations().Any(other =>
        {
            var offered = Utilities(other);
            return offered.Zip(held, (now, before) => now >= before).All(kept => kept)
                && offered.Zip(held, (now, before) => now > before).Any(gained => gained);
        });
    }

    private void RequireEveryUnitGivenOut(int[][] allocation)
    {
        ArgumentNullException.ThrowIfNull(allocation);
        var totals = Totals();
        if (allocation.Length != endowments.Length
            || allocation.Any(bundle => bundle.Length != totals.Length || bundle.Any(units => units < 0))
            || totals.Where((total, good) => allocation.Sum(bundle => bundle[good]) != total).Any())
        {
            throw new ArgumentException("The allocation must give out every unit of every good, and no more.", nameof(allocation));
        }
    }

    private double[] Utilities(int[][] allocation) => [.. allocation.Select((bundle, agent) => utility(agent, bundle))];

    private int[] Totals() =>
        [.. Enumerable.Range(0, endowments[0].Length).Select(good => endowments.Sum(bundle => bundle[good]))];

    private static int Cost(int[] prices, int[] bundle) => prices.Zip(bundle, (price, units) => price * units).Sum();

    // An agent looks only at prices and wealth. It may ask for more of a free good than there is, up to one unit more.
    private IEnumerable<int[]> Bundles(int[] prices, int wealth)
    {
        IEnumerable<int[]> bundles = [[]];
        var totals = Totals();
        for (var good = 0; good < prices.Length; good++)
        {
            var most = prices[good] > 0 ? wealth / prices[good] : totals[good] + 1;
            bundles = bundles.SelectMany(bundle => Enumerable.Range(0, most + 1), (bundle, units) => (int[])[.. bundle, units]);
        }

        return bundles.Where(bundle => Cost(prices, bundle) <= wealth);
    }

    private static IEnumerable<int[][]> Divide(int position, int[][] given, int[] left)
    {
        var goods = left.Length;
        if (position == given.Length * goods)
        {
            if (left.All(units => units == 0))
            {
                yield return [.. given.Select(bundle => (int[])bundle.Clone())];
            }

            yield break;
        }

        var (agent, good) = (position / goods, position % goods);
        for (var units = left[good]; units >= 0; units--)
        {
            given[agent][good] = units;
            left[good] -= units;
            foreach (var allocation in Divide(position + 1, given, left))
            {
                yield return allocation;
            }

            left[good] += units;
        }

        given[agent][good] = 0;
    }
}
