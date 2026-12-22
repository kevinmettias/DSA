namespace DSAExperimentation.Domain.Mathematics.Algebra.LinearCode;

// A law-bearing entropy function over finite probability distributions: for a normalized list of
// nonnegative probabilities p_i with sum 1, Of(p) is nonnegative, zero for a deterministic
// distribution (one probability 1 and the rest 0), maximal at the uniform distribution over n
// outcomes with value log(n), and additive over independent distributions. The interface states the
// function's shape and expected laws; an implementation is a witness held to them by the law suite.
/// <summary>A finite-distribution entropy function and its stated laws.</summary>
/// <typeparam name="TProbability">The probability value type.</typeparam>
public interface IEntropy<TProbability>
{
    /// <summary>Computes the entropy of a normalized finite distribution.</summary>
    /// <param name="distribution">Nonnegative probabilities summing to one.</param>
    /// <returns>The entropy in bits.</returns>
    static abstract double Of(IReadOnlyList<TProbability> distribution);
}
