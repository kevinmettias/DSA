namespace DSAExperimentation.Domain.Mathematics.Relation;

/// <summary>Dutch-book coherence checks for finite bets at stated prices.</summary>
public static class DutchBook
{
    /// <summary>Searches for a finite stake combination with a sure strict loss.</summary>
    /// <param name="events">For each bet, whether each world pays one unit.</param>
    /// <param name="prices">The price paid for each unit bet.</param>
    /// <returns>True when some nonzero bounded integer stakes lose in every world.</returns>
    public static bool HasSureLoss(IReadOnlyList<bool[]> events, IReadOnlyList<double> prices)
    {
        ArgumentNullException.ThrowIfNull(events);
        ArgumentNullException.ThrowIfNull(prices);
        if (events.Count == 0 || events.Count != prices.Count)
        {
            throw new ArgumentException("Events and prices must be nonempty and equally sized.");
        }

        var worlds = events[0].Length;
        if (worlds == 0 || events.Any(item => item.Length != worlds))
        {
            throw new ArgumentException("Events must cover the same nonempty world set.", nameof(events));
        }

        var bets = events.Count;
        var totalCombinations = (int)Math.Pow(5, bets);
        var stakes = new int[bets];
        for (var combination = 0; combination < totalCombinations; combination++)
        {
            var value = combination;
            var any = false;
            for (var bet = 0; bet < bets; bet++)
            {
                stakes[bet] = (value % 5) - 2;
                value /= 5;
                any |= stakes[bet] != 0;
            }

            if (!any)
            {
                continue;
            }

            var sureLoss = true;
            for (var world = 0; world < worlds; world++)
            {
                var payoff = 0.0;
                for (var bet = 0; bet < bets; bet++)
                {
                    payoff += stakes[bet] * ((events[bet][world] ? 1.0 : 0.0) - prices[bet]);
                }

                if (payoff >= -1e-9)
                {
                    sureLoss = false;
                    break;
                }
            }

            if (sureLoss)
            {
                return true;
            }
        }

        return false;
    }
}
