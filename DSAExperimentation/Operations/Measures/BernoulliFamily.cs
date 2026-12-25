using DSAExperimentation.Values.Numbers;

namespace DSAExperimentation.Operations.Measures;

// The Bernoulli exponential family's log-partition and Fisher information matrix. These are algebraic
// finite statements; smooth statistical manifolds and dual connections remain modeled.
/// <summary>The Bernoulli exponential family: its probability, log-partition and Fisher information in the natural parameter.</summary>
public static class BernoulliFamily
{
    /// <summary>The Bernoulli family's probability at natural parameter theta.</summary>
    /// <param name="theta">The natural parameter.</param>
    /// <returns>p = 1 / (1 + e^-theta).</returns>
    public static UnitInterval BernoulliProbability(double theta) => new(1.0 / (1.0 + Math.Exp(-theta)));

    /// <summary>The Bernoulli log-partition function A(theta) = log(1 + e^theta).</summary>
    /// <param name="theta">The natural parameter.</param>
    /// <returns>The log partition.</returns>
    public static double BernoulliLogPartition(double theta)
    {
        // log(1 + e^x) = x + log(1 + e^-x), so the exponential is never larger than 1. When it is so small that adding
        // it to 1 changes nothing, the logarithm is the exponential itself.
        var smaller = Math.Exp(-Math.Abs(theta));
        var sum = 1.0 + smaller;

        return Math.Max(theta, 0.0) + (sum > 1.0 ? Math.Log(sum) : smaller);
    }

    /// <summary>The Bernoulli Fisher information matrix in the natural parameter: [[p(1-p)]].</summary>
    /// <param name="theta">The natural parameter.</param>
    /// <returns>The one-by-one Fisher matrix.</returns>
    public static double[][] BernoulliFisherInformation(double theta) =>
        [[BernoulliProbability(theta) * BernoulliProbability(-theta)]];
}
