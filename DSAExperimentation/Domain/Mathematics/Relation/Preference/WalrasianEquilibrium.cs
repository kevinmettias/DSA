using DSAExperimentation.Domain.Mathematics.Algebra.Modules;
using DSAExperimentation.Domain.Mathematics.Algebra.Rings;

namespace DSAExperimentation.Domain.Mathematics.Relation.Preference;

// Traders come to a market with goods, sell them all at the going prices and spend the income. One with Cobb-Douglas
// tastes spends a fixed share a_j of it on each good j, so all together spend Σ_i a_ij·(p·e_i) on good j. Raising or
// lowering each price until that buys exactly what there is, with the last good as the unit of account, is an increasing
// map of the other prices, linear in them, and a market clears at its fixed points. From prices of 0 its repeated
// application climbs to the least one (U9), which the linear equations give at once and exactly.
/// <summary>A trader who spends fixed shares of its income on the goods.</summary>
/// <param name="Endowment">What it brings to the market, as an amount of each good.</param>
/// <param name="Shares">The share of its income it spends on each good; they are not negative and add up to 1.</param>
public sealed record CobbDouglasTrader(Rational[] Endowment, Rational[] Shares);

/// <summary>Prices at which every market of an exchange economy clears.</summary>
public static class WalrasianEquilibrium
{
    /// <summary>The prices, in units of the last good, at which demand equals supply for every good.</summary>
    /// <param name="traders">The traders.</param>
    /// <returns>A positive price for each good, 1 for the last.</returns>
    /// <exception cref="InvalidOperationException">
    /// The economy falls into parts that do not trade with each other, so that no such prices exist or more than one ratio does.
    /// </exception>
    public static Rational[] Prices(IReadOnlyList<CobbDouglasTrader> traders)
    {
        var supply = Supply(traders);
        var others = supply.Length - 1;

        // Σ_k p_k·(what the sellers of good k spend on good j) − p_j·supply_j = 0, with p = 1 for the last good.
        Rational Spent(int on, int from) => Sum(traders.Select(trader => trader.Endowment[from] * trader.Shares[on]));
        Rational[][] rows = [.. Enumerable.Range(0, others).Select(on => Enumerable.Range(0, others)
            .Select(from => Spent(on, from) - (from == on ? supply[on] : Rational.Identity)).ToArray())];
        Rational[] right = [.. Enumerable.Range(0, others).Select(on => -Spent(on, others))];
        var prices = FieldElimination<Rational, Rational>.Rank(rows) == others
            ? FieldElimination<Rational, Rational>.Solve(rows, right, others)
            : null;

        return prices is not null && prices.All(price => price.Sign > 0)
            ? [.. prices, Rational.One]
            : throw new InvalidOperationException("Some goods are never exchanged for the others, so nothing sets their price.");
    }

    /// <summary>One adjustment of the prices: each becomes what is spent on the good divided by how much of it there is.</summary>
    /// <param name="traders">The traders.</param>
    /// <param name="prices">The price of each good.</param>
    /// <returns>The new prices, with the last one unchanged.</returns>
    public static Rational[] Adjust(IReadOnlyList<CobbDouglasTrader> traders, IReadOnlyList<Rational> prices)
    {
        ArgumentNullException.ThrowIfNull(prices);
        var supply = Supply(traders);
        return
        [
            .. supply.SkipLast(1).Select((amount, good) =>
                Sum(traders.Select(trader => trader.Shares[good] * Income(trader, prices))) / amount),
            prices[^1],
        ];
    }

    /// <summary>What each trader buys at given prices.</summary>
    /// <param name="traders">The traders.</param>
    /// <param name="prices">The positive price of each good.</param>
    /// <returns>An amount of each good for each trader.</returns>
    public static Rational[][] Demand(IReadOnlyList<CobbDouglasTrader> traders, IReadOnlyList<Rational> prices)
    {
        ArgumentNullException.ThrowIfNull(traders);
        ArgumentNullException.ThrowIfNull(prices);
        return [.. traders.Select(trader => trader.Shares.Zip(prices, (share, price) => share * Income(trader, prices) / price).ToArray())];
    }

    /// <summary>By how much the demand for each good is above its supply.</summary>
    /// <param name="traders">The traders.</param>
    /// <param name="prices">The positive price of each good.</param>
    /// <returns>The excess demands, whose value at the prices is always 0.</returns>
    public static Rational[] ExcessDemand(IReadOnlyList<CobbDouglasTrader> traders, IReadOnlyList<Rational> prices)
    {
        var demand = Demand(traders, prices);
        return [.. Supply(traders).Select((amount, good) => Sum(demand.Select(bundle => bundle[good])) - amount)];
    }

    private static Rational Income(CobbDouglasTrader trader, IReadOnlyList<Rational> prices) =>
        Sum(trader.Endowment.Zip(prices, (amount, price) => amount * price));

    private static Rational[] Supply(IReadOnlyList<CobbDouglasTrader> traders)
    {
        ArgumentNullException.ThrowIfNull(traders);
        var goods = traders.Count == 0 ? 0 : traders[0].Endowment.Length;

        if (goods == 0 || traders.Any(trader => trader.Endowment.Length != goods || trader.Shares.Length != goods
            || trader.Endowment.Any(amount => amount.Sign < 0) || trader.Shares.Any(share => share.Sign < 0)
            || Sum(trader.Shares) != Rational.One))
        {
            throw new ArgumentException("Every trader needs amounts of the same goods, and shares of them that add up to 1.", nameof(traders));
        }

        Rational[] supply = [.. Enumerable.Range(0, goods).Select(good => Sum(traders.Select(trader => trader.Endowment[good])))];
        return supply.All(amount => amount.Sign > 0)
            ? supply
            : throw new ArgumentException("Every good must be brought by some trader.", nameof(traders));
    }

    private static Rational Sum(IEnumerable<Rational> values) => values.Aggregate(Rational.Identity, (sum, value) => sum + value);
}
