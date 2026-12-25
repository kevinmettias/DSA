namespace DSAExperimentation.Domain.Science.Economics;

/// <summary>How much to order at once.</summary>
public static class OrderQuantity
{
    // Ordering costs the less, and storing the more, the larger the order. They cost the same at the best size.
    /// <summary>The size of the order that costs least over a year.</summary>
    /// <param name="annualDemand">How many are used in a year.</param>
    /// <param name="orderCost">What one order costs, however large it is.</param>
    /// <param name="holdingCost">What it costs to store one for a year.</param>
    /// <returns>The size.</returns>
    public static double Economic(double annualDemand, double orderCost, double holdingCost)
    {
        ArgumentOutOfRangeException.ThrowIfNegative(annualDemand);
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(orderCost);
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(holdingCost);

        return Math.Sqrt(2.0 * annualDemand * orderCost / holdingCost);
    }
}
