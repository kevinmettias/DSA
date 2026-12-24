namespace DSAExperimentation.Domain.Mathematics.Relation.Preference;

/// <summary>Cost and profit, expenditure and utility, and a convex set and its support function.</summary>
public static class DualitySpine
{
    /// <summary>The greatest profit max_q (price·q − cost(q)) over the listed quantities.</summary>
    /// <param name="cost">The cost of a quantity.</param>
    /// <param name="price">The output price.</param>
    /// <param name="quantities">The quantities to choose from.</param>
    /// <returns>The profit.</returns>
    public static double ProfitFromCost(Func<double, double> cost, double price, IReadOnlyList<double> quantities) =>
        Conjugate(cost, price, quantities);

    /// <summary>
    /// The cost max_p (p·quantity − profit(p)) read back from the profits: the cost itself when it is convex, and
    /// otherwise the greatest convex function below it.
    /// </summary>
    /// <param name="profit">The greatest profit at a price.</param>
    /// <param name="quantity">The quantity.</param>
    /// <param name="prices">The prices to choose from.</param>
    /// <returns>The recovered cost.</returns>
    public static double CostFromProfit(Func<double, double> profit, double quantity, IReadOnlyList<double> prices) =>
        Conjugate(profit, quantity, prices);

    /// <summary>The least spending that reaches a utility.</summary>
    /// <param name="utility">The utility of a bundle.</param>
    /// <param name="target">The utility to reach.</param>
    /// <param name="prices">The price of each good.</param>
    /// <param name="bundles">The bundles to choose from.</param>
    /// <returns>The expenditure, or positive infinity when no bundle reaches the utility.</returns>
    public static double Expenditure(
        Func<double[], double> utility, double target, IReadOnlyList<double> prices, IReadOnlyList<double[]> bundles)
    {
        ArgumentNullException.ThrowIfNull(utility);
        ArgumentNullException.ThrowIfNull(bundles);
        return bundles.Where(bundle => utility(bundle) >= target)
            .Select(bundle => Dot(prices, bundle))
            .DefaultIfEmpty(double.PositiveInfinity)
            .Min();
    }

    /// <summary>The greatest utility that an income can buy.</summary>
    /// <param name="utility">The utility of a bundle.</param>
    /// <param name="income">The income.</param>
    /// <param name="prices">The price of each good.</param>
    /// <param name="bundles">The bundles to choose from.</param>
    /// <returns>The indirect utility, or negative infinity when no bundle is affordable.</returns>
    public static double IndirectUtility(
        Func<double[], double> utility, double income, IReadOnlyList<double> prices, IReadOnlyList<double[]> bundles)
    {
        ArgumentNullException.ThrowIfNull(utility);
        ArgumentNullException.ThrowIfNull(bundles);
        return bundles.Where(bundle => Dot(prices, bundle) <= income)
            .Select(utility)
            .DefaultIfEmpty(double.NegativeInfinity)
            .Max();
    }

    /// <summary>The support function max_{x∈S} x·d of a finite set, which is that of its convex hull.</summary>
    /// <param name="points">The points of the set.</param>
    /// <param name="directionX">The direction's x component.</param>
    /// <param name="directionY">The direction's y component.</param>
    /// <returns>The support value.</returns>
    public static double SupportFunction(
        IReadOnlyList<(double X, double Y)> points, double directionX, double directionY)
    {
        ArgumentNullException.ThrowIfNull(points);

        if (points.Count == 0)
        {
            throw new ArgumentException("At least one point is required.", nameof(points));
        }

        return points.Max(point => (point.X * directionX) + (point.Y * directionY));
    }

    private static double Conjugate(Func<double, double> function, double slope, IReadOnlyList<double> grid)
    {
        ArgumentNullException.ThrowIfNull(function);
        ArgumentNullException.ThrowIfNull(grid);

        if (grid.Count == 0)
        {
            throw new ArgumentException("At least one choice is required.", nameof(grid));
        }

        return grid.Max(point => (slope * point) - function(point));
    }

    private static double Dot(IReadOnlyList<double> prices, double[] bundle)
    {
        ArgumentNullException.ThrowIfNull(prices);

        if (bundle.Length != prices.Count)
        {
            throw new ArgumentException("Every bundle needs one amount per price.", nameof(bundle));
        }

        return bundle.Select((amount, good) => amount * prices[good]).Sum();
    }
}
