namespace DSAExperimentation.Domain.Mathematics.Relation;

/// <summary>Bayesian credence update by conditionalization.</summary>
public static class BayesianEpistemology
{
    /// <summary>Updates a prior credence distribution by likelihoods on finite worlds.</summary>
    /// <param name="prior">The prior probabilities, summing to one.</param>
    /// <param name="likelihood">The likelihood of the observation in each world.</param>
    /// <returns>The normalized posterior distribution.</returns>
    public static double[] Condition(double[] prior, double[] likelihood)
    {
        ArgumentNullException.ThrowIfNull(prior);
        ArgumentNullException.ThrowIfNull(likelihood);
        if (prior.Length == 0 || prior.Length != likelihood.Length)
        {
            throw new ArgumentException("Prior and likelihood must be nonempty and equally sized.");
        }

        var unnormalized = new double[prior.Length];
        var total = 0.0;
        for (var world = 0; world < prior.Length; world++)
        {
            if (prior[world] < 0 || likelihood[world] < 0)
            {
                throw new ArgumentException("Probabilities and likelihoods must be nonnegative.");
            }

            unnormalized[world] = prior[world] * likelihood[world];
            total += unnormalized[world];
        }

        if (total <= 0)
        {
            throw new ArgumentException("The observation must have positive probability.");
        }

        for (var world = 0; world < prior.Length; world++)
        {
            unnormalized[world] /= total;
        }

        return unnormalized;
    }
}

/// <summary>Finite Bayesian confirmation measures for hypothesis/evidence pairs.</summary>
public static class ConfirmationMeasures
{
    /// <summary>The posterior probability P(H|E) from prior and likelihoods.</summary>
    /// <param name="priorH">The prior P(H) in [0, 1].</param>
    /// <param name="likelihoodH">P(E|H) in [0, 1].</param>
    /// <param name="likelihoodNotH">P(E|¬H) in [0, 1].</param>
    /// <returns>The posterior P(H|E).</returns>
    public static double Posterior(double priorH, double likelihoodH, double likelihoodNotH)
    {
        ValidateProbability(priorH, nameof(priorH));
        ValidateProbability(likelihoodH, nameof(likelihoodH));
        ValidateProbability(likelihoodNotH, nameof(likelihoodNotH));
        var denominator = (priorH * likelihoodH) + ((1 - priorH) * likelihoodNotH);
        if (denominator <= 0)
        {
            throw new ArgumentException("Evidence must have positive probability.");
        }

        return (priorH * likelihoodH) / denominator;
    }

    /// <summary>The difference confirmation measure P(H|E) − P(H).</summary>
    /// <param name="priorH">The prior P(H).</param>
    /// <param name="likelihoodH">P(E|H).</param>
    /// <param name="likelihoodNotH">P(E|¬H).</param>
    /// <returns>The confirmation increment.</returns>
    public static double Difference(double priorH, double likelihoodH, double likelihoodNotH) =>
        Posterior(priorH, likelihoodH, likelihoodNotH) - priorH;

    /// <summary>The log-likelihood ratio log(P(E|H)/P(E|¬H)).</summary>
    /// <param name="likelihoodH">P(E|H), positive.</param>
    /// <param name="likelihoodNotH">P(E|¬H), positive.</param>
    /// <returns>The log-likelihood ratio.</returns>
    public static double LogLikelihoodRatio(double likelihoodH, double likelihoodNotH)
    {
        if (likelihoodH <= 0 || likelihoodNotH <= 0)
        {
            throw new ArgumentOutOfRangeException(nameof(likelihoodH));
        }

        return Math.Log(likelihoodH / likelihoodNotH);
    }

    private static void ValidateProbability(double value, string name)
    {
        if (double.IsNaN(value) || value < 0 || value > 1)
        {
            throw new ArgumentOutOfRangeException(name);
        }
    }
}

/// <summary>Finite model-selection criteria (AIC and BIC).</summary>
public static class ModelSelection
{
    /// <summary>The Akaike information criterion AIC = 2k − 2 ln L.</summary>
    /// <param name="parameterCount">The number of free parameters, nonnegative.</param>
    /// <param name="logLikelihood">The maximized log-likelihood.</param>
    /// <returns>The AIC value; lower is better.</returns>
    public static double Akaike(int parameterCount, double logLikelihood)
    {
        ArgumentOutOfRangeException.ThrowIfNegative(parameterCount);
        return (2 * parameterCount) - (2 * logLikelihood);
    }

    /// <summary>The Bayesian information criterion BIC = k ln n − 2 ln L.</summary>
    /// <param name="parameterCount">The number of free parameters, nonnegative.</param>
    /// <param name="sampleCount">The number of observations, positive.</param>
    /// <param name="logLikelihood">The maximized log-likelihood.</param>
    /// <returns>The BIC value; lower is better.</returns>
    public static double Bayesian(int parameterCount, int sampleCount, double logLikelihood)
    {
        ArgumentOutOfRangeException.ThrowIfNegative(parameterCount);
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(sampleCount);
        return (parameterCount * Math.Log(sampleCount)) - (2 * logLikelihood);
    }
}

/// <summary>Finite Aumann agreement and common-knowledge posterior checks.</summary>
public static class AumannAgreement
{
    /// <summary>Computes each agent's posterior probability of an event at every world.</summary>
    /// <param name="prior">The common prior over worlds.</param>
    /// <param name="partitions">One cell-id per world for each agent.</param>
    /// <param name="eventWorlds">Whether each world belongs to the event.</param>
    /// <returns>Posteriors indexed [agent][world].</returns>
    public static double[][] Posteriors(
        IReadOnlyList<double> prior,
        IReadOnlyList<int[]> partitions,
        IReadOnlyList<bool> eventWorlds)
    {
        ArgumentNullException.ThrowIfNull(prior);
        ArgumentNullException.ThrowIfNull(partitions);
        ArgumentNullException.ThrowIfNull(eventWorlds);
        var worlds = prior.Count;
        if (worlds == 0 || eventWorlds.Count != worlds || partitions.Count == 0
            || partitions.Any(partition => partition.Length != worlds))
        {
            throw new ArgumentException("Worlds, event and agent partitions must match.");
        }

        var result = new double[partitions.Count][];
        for (var agent = 0; agent < partitions.Count; agent++)
        {
            result[agent] = new double[worlds];
            var cellMass = new Dictionary<int, double>();
            var eventMass = new Dictionary<int, double>();
            for (var world = 0; world < worlds; world++)
            {
                var cell = partitions[agent][world];
                cellMass[cell] = cellMass.GetValueOrDefault(cell) + prior[world];
                if (eventWorlds[world])
                {
                    eventMass[cell] = eventMass.GetValueOrDefault(cell) + prior[world];
                }
            }

            for (var world = 0; world < worlds; world++)
            {
                var cell = partitions[agent][world];
                result[agent][world] = cellMass[cell] <= 0 ? 0 : eventMass.GetValueOrDefault(cell) / cellMass[cell];
            }
        }

        return result;
    }

    /// <summary>Computes the common-knowledge component (meet of partitions) containing a world.</summary>
    /// <param name="partitions">One cell-id per world for each agent.</param>
    /// <param name="world">The starting world.</param>
    /// <returns>The worlds reachable through any agent's information cell.</returns>
    public static int[] CommonKnowledgeComponent(IReadOnlyList<int[]> partitions, int world)
    {
        ArgumentNullException.ThrowIfNull(partitions);
        if (partitions.Count == 0)
        {
            throw new ArgumentException("At least one agent partition is required.", nameof(partitions));
        }

        var worlds = partitions[0].Length;
        if (world < 0 || world >= worlds)
        {
            throw new ArgumentOutOfRangeException(nameof(world));
        }

        var visited = new bool[worlds];
        var queue = new Queue<int>();
        visited[world] = true;
        queue.Enqueue(world);
        while (queue.Count > 0)
        {
            var current = queue.Dequeue();
            for (var target = 0; target < worlds; target++)
            {
                if (visited[target])
                {
                    continue;
                }

                foreach (var partition in partitions)
                {
                    if (partition[current] == partition[target])
                    {
                        visited[target] = true;
                        queue.Enqueue(target);
                        break;
                    }
                }
            }
        }

        return Enumerable.Range(0, worlds).Where(index => visited[index]).ToArray();
    }

    /// <summary>Checks whether an agent's posterior is constant on its information cell.</summary>
    /// <param name="posterior">The agent's posterior vector.</param>
    /// <param name="partition">The agent's cell ids.</param>
    /// <param name="world">The world to check.</param>
    /// <returns>True when every world in the same cell has the same posterior.</returns>
    public static bool PosteriorIsKnown(double[] posterior, int[] partition, int world)
    {
        ArgumentNullException.ThrowIfNull(posterior);
        ArgumentNullException.ThrowIfNull(partition);
        var cell = partition[world];
        for (var other = 0; other < posterior.Length; other++)
        {
            if (partition[other] == cell && Math.Abs(posterior[other] - posterior[world]) > 1e-12)
            {
                return false;
            }
        }

        return true;
    }

    /// <summary>Checks whether all agents' posteriors are common knowledge at a world.</summary>
    /// <param name="posteriors">Posteriors indexed [agent][world].</param>
    /// <param name="partitions">One cell-id per world for each agent.</param>
    /// <param name="world">The world to check.</param>
    /// <returns>True when the posterior vector is constant on the common-knowledge component.</returns>
    public static bool PosteriorsAreCommonKnowledge(
        double[][] posteriors, IReadOnlyList<int[]> partitions, int world)
    {
        ArgumentNullException.ThrowIfNull(posteriors);
        ArgumentNullException.ThrowIfNull(partitions);
        var component = CommonKnowledgeComponent(partitions, world);
        var reference = Enumerable.Range(0, posteriors.Length).Select(agent => posteriors[agent][world]).ToArray();
        foreach (var other in component)
        {
            for (var agent = 0; agent < posteriors.Length; agent++)
            {
                if (Math.Abs(posteriors[agent][other] - reference[agent]) > 1e-12)
                {
                    return false;
                }
            }
        }

        return true;
    }
}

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

/// <summary>Finite S5 epistemic models: knowledge and common knowledge.</summary>
public static class EpistemicLogic
{
    /// <summary>Checks that an accessibility relation is an equivalence relation (S5).</summary>
    /// <param name="accessibility">The square accessibility matrix.</param>
    /// <returns>True when reflexive, symmetric and transitive.</returns>
    public static bool IsS5(bool[][] accessibility)
    {
        ArgumentNullException.ThrowIfNull(accessibility);
        var count = accessibility.Length;
        if (count == 0 || accessibility.Any(row => row.Length != count))
        {
            throw new ArgumentException("Accessibility must be a nonempty square matrix.", nameof(accessibility));
        }

        for (var first = 0; first < count; first++)
        {
            if (!accessibility[first][first])
            {
                return false;
            }

            for (var second = 0; second < count; second++)
            {
                if (accessibility[first][second] != accessibility[second][first])
                {
                    return false;
                }

                if (!accessibility[first][second])
                {
                    continue;
                }

                for (var third = 0; third < count; third++)
                {
                    if (accessibility[second][third] && !accessibility[first][third])
                    {
                        return false;
                    }
                }
            }
        }

        return true;
    }

    /// <summary>Evaluates knowledge of a proposition at a world.</summary>
    /// <param name="accessibility">The accessibility matrix.</param>
    /// <param name="proposition">The valuation of the proposition at each world.</param>
    /// <param name="world">The evaluation world.</param>
    /// <returns>True when the proposition holds at every accessible world.</returns>
    public static bool Knows(bool[][] accessibility, IReadOnlyList<bool> proposition, int world)
    {
        ArgumentNullException.ThrowIfNull(accessibility);
        ArgumentNullException.ThrowIfNull(proposition);
        if (accessibility.Length != proposition.Count || world < 0 || world >= proposition.Count)
        {
            throw new ArgumentException("Accessibility, valuation and world must agree.");
        }

        for (var other = 0; other < proposition.Count; other++)
        {
            if (accessibility[world][other] && !proposition[other])
            {
                return false;
            }
        }

        return true;
    }

    /// <summary>Evaluates common knowledge of a proposition at a world.</summary>
    /// <param name="accessibility">The accessibility matrix.</param>
    /// <param name="proposition">The proposition valuation.</param>
    /// <param name="world">The evaluation world.</param>
    /// <returns>True when the proposition holds throughout the reachable component.</returns>
    public static bool CommonKnowledge(bool[][] accessibility, IReadOnlyList<bool> proposition, int world)
    {
        ArgumentNullException.ThrowIfNull(accessibility);
        ArgumentNullException.ThrowIfNull(proposition);
        if (accessibility.Length != proposition.Count || world < 0 || world >= proposition.Count)
        {
            throw new ArgumentException("Accessibility, valuation and world must agree.");
        }

        var visited = new bool[proposition.Count];
        var queue = new Queue<int>();
        visited[world] = true;
        queue.Enqueue(world);
        while (queue.Count > 0)
        {
            var current = queue.Dequeue();
            if (!proposition[current])
            {
                return false;
            }

            for (var next = 0; next < proposition.Count; next++)
            {
                if (accessibility[current][next] && !visited[next])
                {
                    visited[next] = true;
                    queue.Enqueue(next);
                }
            }
        }

        return true;
    }
}
