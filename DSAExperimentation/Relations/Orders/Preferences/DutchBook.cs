using DSAExperimentation.Relations.Constraints.Linear;

namespace DSAExperimentation.Relations.Orders.Preferences;

// A bet on an event E at price p pays 1 where E holds and 0 elsewhere, so a stake s on it is worth
// s (E(w) - p) in world w, and a negative stake sells the bet. The prices are coherent when no choice of
// stakes loses in every world, which is the case exactly when they come from a probability over the
// worlds (de Finetti). Stakes may be any real numbers and scaling them scales the loss, so the search is a
// linear program: stakes between -1 and 1, and the largest m with a loss of at least m in every world. A
// stake is written as what is bought less what is sold, to keep every variable of the program nonnegative.
/// <summary>Dutch-book coherence checks for finite bets at stated prices.</summary>
public static class DutchBook
{
    private const double Tolerance = 1e-9;

    /// <summary>Whether some combination of stakes loses in every world.</summary>
    /// <param name="events">For each bet, whether each world pays one unit.</param>
    /// <param name="prices">The price paid for each unit bet.</param>
    /// <returns>True when some stakes, bought or sold, lose for sure.</returns>
    public static bool HasSureLoss(IReadOnlyList<bool[]> events, IReadOnlyList<double> prices) =>
        LargestSureLoss(events, prices) > Tolerance;

    /// <summary>Finds the largest loss that stakes of at most one unit a bet make certain.</summary>
    /// <param name="events">For each bet, whether each world pays one unit.</param>
    /// <param name="prices">The price paid for each unit bet.</param>
    /// <returns>The loss in the best world for the bettor; zero when the prices are coherent.</returns>
    public static double LargestSureLoss(IReadOnlyList<bool[]> events, IReadOnlyList<double> prices)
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

        if (prices.Any(price => !double.IsFinite(price)))
        {
            throw new ArgumentException("Every price must be a finite number.", nameof(prices));
        }

        var bets = events.Count;
        var loss = 2 * bets;
        var constraints = new double[worlds + loss][];
        var bounds = new double[worlds + loss];
        var objective = new double[loss + 1];
        objective[loss] = 1.0;

        for (var world = 0; world < worlds; world++)
        {
            constraints[world] = new double[loss + 1];
            constraints[world][loss] = 1.0;

            for (var bet = 0; bet < bets; bet++)
            {
                var worth = (events[bet][world] ? 1.0 : 0.0) - prices[bet];
                constraints[world][2 * bet] = worth;
                constraints[world][(2 * bet) + 1] = -worth;
            }
        }

        for (var stake = 0; stake < loss; stake++)
        {
            constraints[worlds + stake] = new double[loss + 1];
            constraints[worlds + stake][stake] = 1.0;
            bounds[worlds + stake] = 1.0;
        }

        return SimplexSolver.Maximize(constraints, bounds, objective).Objective;
    }
}
