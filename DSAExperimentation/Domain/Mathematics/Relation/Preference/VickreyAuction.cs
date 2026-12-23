namespace DSAExperimentation.Domain.Mathematics.Relation.Preference;

/// <summary>The second-price (Vickrey) sealed-bid auction.</summary>
public static class VickreyAuction
{
    /// <summary>Finds the winner (highest bid) and the price paid (second highest bid).</summary>
    /// <param name="bids">The bids in bidder order.</param>
    /// <returns>The winner index and the payment.</returns>
    public static (int Winner, double Payment) Award(IReadOnlyList<double> bids)
    {
        ArgumentNullException.ThrowIfNull(bids);
        if (bids.Count < 2)
        {
            throw new ArgumentException("At least two bidders are needed.", nameof(bids));
        }

        var winner = 0;
        var first = double.NegativeInfinity;
        var second = double.NegativeInfinity;

        for (var index = 0; index < bids.Count; index++)
        {
            if (bids[index] > first)
            {
                second = first;
                first = bids[index];
                winner = index;
            }
            else if (bids[index] > second)
            {
                second = bids[index];
            }
        }

        return (winner, second);
    }

    /// <summary>The utility of a bidder with the given valuation bidding bid against the highest other bid.</summary>
    /// <param name="valuation">The bidder's true valuation.</param>
    /// <param name="bid">The bidder's bid.</param>
    /// <param name="highestOtherBid">The highest bid among the rivals.</param>
    /// <returns>The auction utility.</returns>
    public static double Utility(double valuation, double bid, double highestOtherBid) =>
        bid >= highestOtherBid ? valuation - highestOtherBid : 0.0;

    /// <summary>Checks that truthful bidding is weakly dominant over the sampled alternative bids.</summary>
    /// <param name="valuation">The bidder's true valuation.</param>
    /// <param name="highestOtherBid">The highest rival bid.</param>
    /// <param name="alternativeBids">The deviating bids to compare against.</param>
    /// <returns>True when truthful bidding is at least as good as every alternative.</returns>
    public static bool IsTruthfulDominant(
        double valuation, double highestOtherBid, IEnumerable<double> alternativeBids)
    {
        ArgumentNullException.ThrowIfNull(alternativeBids);
        var truthful = Utility(valuation, valuation, highestOtherBid);
        return alternativeBids.All(bid => truthful >= Utility(valuation, bid, highestOtherBid) - 1e-12);
    }
}
