namespace DSAExperimentation.Domain.Mathematics.Probability;

// The finite information-geometry core: KL divergence between two finite distributions, the
// Bernoulli exponential family's log-partition and Fisher information matrix, and the Shannon and
// Ingleton linear inequalities over an entropy/conditional-mutual-information tuple. These are
// algebraic finite statements; smooth statistical manifolds and dual connections remain modeled.
/// <summary>Finite KL divergence and the Bernoulli exponential family.</summary>
public static class InformationGeometry
{
    /// <summary>Computes KL(reference || other) in bits over matching finite distributions.</summary>
    /// <typeparam name="TOutcome">The outcome type.</typeparam>
    /// <param name="reference">The reference distribution.</param>
    /// <param name="other">The comparison distribution.</param>
    /// <returns>The divergence in bits, or positive infinity when other has zero mass where reference has positive mass.</returns>
    public static double KullbackLeibler<TOutcome>(IDistribution<TOutcome> reference, IDistribution<TOutcome> other)
    {
        ArgumentNullException.ThrowIfNull(reference);
        ArgumentNullException.ThrowIfNull(other);

        if (reference.Count != other.Count)
        {
            throw new ArgumentException("KL divergence needs matching finite support sizes.", nameof(other));
        }

        var sum = 0.0;

        for (var index = 0; index < reference.Count; index++)
        {
            if (!EqualityComparer<TOutcome>.Default.Equals(reference.OutcomeAt(index), other.OutcomeAt(index)))
            {
                throw new ArgumentException("KL divergence needs matching ordered outcomes.", nameof(other));
            }

            var left = reference.ProbabilityOf(index);
            var right = other.ProbabilityOf(index);

            if (left == 0)
            {
                continue;
            }

            if (right == 0)
            {
                return double.PositiveInfinity;
            }

            sum += left * Math.Log2(left / right);
        }

        return sum;
    }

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

/// <summary>Shannon and Ingleton linear information inequalities over entropy values.</summary>
public static class InformationInequalities
{
    private const double Tolerance = 1e-9;

    /// <summary>Checks nonnegativity, monotonicity and submodularity for H(X), H(Y), H(X,Y).</summary>
    /// <param name="entropyX">H(X).</param>
    /// <param name="entropyY">H(Y).</param>
    /// <param name="entropyXY">H(X,Y).</param>
    /// <returns>True when all basic Shannon inequalities hold.</returns>
    public static bool Shannon(double entropyX, double entropyY, double entropyXY) =>
        entropyX >= -Tolerance
        && entropyY >= -Tolerance
        && entropyXY >= entropyX - Tolerance
        && entropyXY >= entropyY - Tolerance
        && entropyX + entropyY >= entropyXY - Tolerance;

    /// <summary>Checks the Ingleton inequality I(A;B|C) ≤ I(A;B|D) + I(A;B|C,D).</summary>
    /// <param name="conditionalMutualInformationABC">I(A;B|C).</param>
    /// <param name="conditionalMutualInformationABD">I(A;B|D).</param>
    /// <param name="conditionalMutualInformationABCD">I(A;B|C,D).</param>
    /// <returns>True when the Ingleton inequality holds.</returns>
    public static bool Ingleton(
        double conditionalMutualInformationABC,
        double conditionalMutualInformationABD,
        double conditionalMutualInformationABCD) =>
        conditionalMutualInformationABC <= conditionalMutualInformationABD + conditionalMutualInformationABCD + Tolerance;
}
