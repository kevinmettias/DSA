namespace DSAExperimentation.Domain.Mathematics.Measure;

// The Bernoulli exponential family's log-partition and Fisher information matrix. These are algebraic
// finite statements; smooth statistical manifolds and dual connections remain modeled.
/// <summary>The Bernoulli exponential family: its probability, log-partition and Fisher information in the natural parameter.</summary>
public static class BernoulliFamily
{
    /// <summary>The Bernoulli family's probability at natural parameter theta.</summary>
    /// <param name="theta">The natural parameter.</param>
    /// <returns>p = 1 / (1 + e^-theta).</returns>
    public static double BernoulliProbability(double theta) => 1.0 / (1.0 + Math.Exp(-theta));

    /// <summary>The Bernoulli log-partition function A(theta) = log(1 + e^theta).</summary>
    /// <param name="theta">The natural parameter.</param>
    /// <returns>The log partition.</returns>
    public static double BernoulliLogPartition(double theta) => Math.Log(1.0 + Math.Exp(theta));

    /// <summary>The Bernoulli Fisher information matrix in the natural parameter: [[p(1-p)]].</summary>
    /// <param name="theta">The natural parameter.</param>
    /// <returns>The one-by-one Fisher matrix.</returns>
    public static double[][] BernoulliFisherInformation(double theta)
    {
        var probability = BernoulliProbability(theta);
        return [[probability * (1.0 - probability)]];
    }
}
