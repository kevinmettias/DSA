namespace DSAExperimentation.Domain.Mathematics.Relation.Preference;

/// <summary>Social choice facts: majority preference and the Condorcet cycle behind Arrow's theorem.</summary>
public static class SocialChoice
{
    /// <summary>Builds the pairwise majority relation over alternatives.</summary>
    /// <param name="voters">Each voter's ranking from most to least preferred.</param>
    /// <param name="alternativeCount">The number of alternatives.</param>
    /// <returns>Beats[a, b] is true when a is majority-preferred to b.</returns>
    public static bool[,] MajorityRelation(IReadOnlyList<int[]> voters, int alternativeCount)
    {
        ArgumentNullException.ThrowIfNull(voters);
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(alternativeCount);
        var beats = new bool[alternativeCount, alternativeCount];

        for (var first = 0; first < alternativeCount; first++)
        {
            for (var second = 0; second < alternativeCount; second++)
            {
                if (first == second)
                {
                    continue;
                }

                var votes = 0;
                foreach (var ranking in voters)
                {
                    if (Array.IndexOf(ranking, first) < Array.IndexOf(ranking, second))
                    {
                        votes++;
                    }
                }

                beats[first, second] = votes > voters.Count / 2;
            }
        }

        return beats;
    }

    /// <summary>Whether the majority relation has a directed cycle.</summary>
    /// <param name="relation">The majority relation.</param>
    /// <returns>True when at least one cycle exists.</returns>
    public static bool HasCycle(bool[,] relation)
    {
        ArgumentNullException.ThrowIfNull(relation);
        var count = relation.GetLength(0);

        for (var start = 0; start < count; start++)
        {
            var visited = new bool[count];
            visited[start] = true;
            if (Reaches(relation, start, start, visited))
            {
                return true;
            }
        }

        return false;
    }

    private static bool Reaches(bool[,] relation, int current, int target, bool[] visited)
    {
        for (var next = 0; next < relation.GetLength(0); next++)
        {
            if (!relation[current, next])
            {
                continue;
            }

            if (next == target)
            {
                return true;
            }

            if (visited[next])
            {
                continue;
            }

            visited[next] = true;
            if (Reaches(relation, next, target, visited))
            {
                return true;
            }
        }

        return false;
    }
}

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

/// <summary>Revealed preference consistency (WARP).</summary>
public static class RevealedPreference
{
    /// <summary>Observed choice of one element from a budget set.</summary>
    /// <param name="Budget">The available alternatives.</param>
    /// <param name="Choice">The selected alternative.</param>
    public readonly record struct Observation(IReadOnlySet<int> Budget, int Choice);

    /// <summary>Checks the weak axiom of revealed preference over observations.</summary>
    /// <param name="observations">The observed budget/choice pairs.</param>
    /// <returns>True when no pair violates WARP.</returns>
    public static bool SatisfiesWarp(IReadOnlyList<Observation> observations)
    {
        ArgumentNullException.ThrowIfNull(observations);

        for (var first = 0; first < observations.Count; first++)
        {
            for (var second = first + 1; second < observations.Count; second++)
            {
                var left = observations[first];
                var right = observations[second];

                if (left.Budget.Contains(right.Choice) && right.Budget.Contains(left.Choice)
                    && left.Choice != right.Choice)
                {
                    return false;
                }
            }
        }

        return true;
    }

    /// <summary>Checks the strong axiom of revealed preference: the revealed relation has no cycle.</summary>
    /// <param name="observations">The observed budget/choice pairs.</param>
    /// <returns>True when the direct revealed-preference relation is acyclic.</returns>
    public static bool SatisfiesSarp(IReadOnlyList<Observation> observations)
    {
        ArgumentNullException.ThrowIfNull(observations);
        var edges = new Dictionary<int, HashSet<int>>();

        foreach (var observation in observations)
        {
            if (!edges.TryGetValue(observation.Choice, out var targets))
            {
                targets = [];
                edges[observation.Choice] = targets;
            }

            foreach (var alternative in observation.Budget)
            {
                if (alternative != observation.Choice)
                {
                    targets.Add(alternative);
                }
            }
        }

        foreach (var start in edges.Keys)
        {
            var visited = new HashSet<int>();
            if (ReachesCycle(edges, start, start, visited))
            {
                return false;
            }
        }

        return true;
    }

    private static bool ReachesCycle(Dictionary<int, HashSet<int>> edges, int current, int target, HashSet<int> visited)
    {
        if (!edges.TryGetValue(current, out var targets))
        {
            return false;
        }

        foreach (var next in targets)
        {
            if (next == target)
            {
                return true;
            }

            if (visited.Add(next) && ReachesCycle(edges, next, target, visited))
            {
                return true;
            }
        }

        return false;
    }
}

/// <summary>Pareto efficiency over a finite list of allocations.</summary>
public static class ParetoEfficiency
{
    /// <summary>Returns the allocations not Pareto dominated by another allocation.</summary>
    /// <param name="allocations">One utility vector per allocation, one entry per agent.</param>
    /// <returns>The indices of Pareto-efficient allocations.</returns>
    public static int[] Frontier(IReadOnlyList<double[]> allocations)
    {
        ArgumentNullException.ThrowIfNull(allocations);
        var efficient = new List<int>();

        for (var candidate = 0; candidate < allocations.Count; candidate++)
        {
            var dominated = false;
            for (var other = 0; other < allocations.Count && !dominated; other++)
            {
                if (candidate == other)
                {
                    continue;
                }

                var weaklyBetter = true;
                var strictlyBetter = false;
                for (var agent = 0; agent < allocations[candidate].Length; agent++)
                {
                    if (allocations[other][agent] < allocations[candidate][agent])
                    {
                        weaklyBetter = false;
                        break;
                    }

                    strictlyBetter |= allocations[other][agent] > allocations[candidate][agent];
                }

                dominated = weaklyBetter && strictlyBetter;
            }

            if (!dominated)
            {
                efficient.Add(candidate);
            }
        }

        return [.. efficient];
    }
}

/// <summary>Documented microeconomic theorems.</summary>
public static class MicroeconomicTheorems
{
    /// <summary>Arrow's impossibility theorem.</summary>
    public const string Arrow = "No non-dictatorial social welfare rule satisfies unanimity and IIA over three or more alternatives.";

    /// <summary>The first welfare theorem: every competitive equilibrium is Pareto efficient.</summary>
    public const string FirstWelfare = "Every competitive equilibrium is Pareto efficient.";
}
