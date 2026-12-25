namespace DSAExperimentation.Transitions.Online;

/// <summary>Ski rental break-even and randomized threshold strategies.</summary>
public static class SkiRental
{
    /// <summary>The offline optimum paying min(days·rent, buy).</summary>
    /// <param name="rentalCost">The daily rental cost.</param>
    /// <param name="buyCost">The purchase cost.</param>
    /// <param name="days">The skiing days.</param>
    /// <returns>The offline optimum cost.</returns>
    public static int OfflineOptimal(int rentalCost, int buyCost, int days) =>
        Math.Min(days * rentalCost, buyCost);

    /// <summary>Break-even strategy: rent until the accumulated rent reaches the buy price, then buy.</summary>
    /// <param name="rentalCost">The daily rental cost.</param>
    /// <param name="buyCost">The purchase cost.</param>
    /// <param name="days">The skiing days.</param>
    /// <returns>The cost of the break-even strategy.</returns>
    public static int BreakEven(int rentalCost, int buyCost, int days)
    {
        var cost = 0;

        for (var day = 0; day < days; day++)
        {
            if (cost + rentalCost >= buyCost)
            {
                cost += buyCost;
                break;
            }

            cost += rentalCost;
        }

        return cost;
    }

    /// <summary>Randomized threshold strategy selecting a buy day uniformly in [1, buy/rent].</summary>
    /// <param name="rentalCost">The daily rental cost.</param>
    /// <param name="buyCost">The purchase cost.</param>
    /// <param name="days">The skiing days.</param>
    /// <param name="seed">The deterministic seed.</param>
    /// <returns>The realized cost.</returns>
    public static int Randomized(int rentalCost, int buyCost, int days, int seed)
    {
        var threshold = Math.Max(1, buyCost / Math.Max(1, rentalCost));
        var buyDay = new Random(seed).Next(1, threshold + 1);
        var cost = 0;

        for (var day = 0; day < days; day++)
        {
            if (day + 1 >= buyDay)
            {
                cost += buyCost;
                break;
            }

            cost += rentalCost;
        }

        return cost;
    }
}
