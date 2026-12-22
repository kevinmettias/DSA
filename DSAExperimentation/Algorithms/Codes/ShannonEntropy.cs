using DSAExperimentation.Domain.Mathematics.Codes;

namespace DSAExperimentation.Algorithms.Codes;

// Shannon entropy of a finite probability distribution, in bits: -sum p_i log2 p_i, with 0 log 0
// read as 0. The distribution must contain values in [0, 1] summing to 1; the method refuses a
// negative entry and returns the sum without a second normalization check beyond floating tolerance.
// The laws IEntropy states - nonnegative, zero for a deterministic distribution, log2(n) at the
// uniform distribution - follow from the formula and are checked by the entropy law suite.
/// <summary>Shannon entropy of a finite distribution over double probabilities.</summary>
public readonly struct ShannonEntropy : IEntropy<double>
{
    /// <summary>Computes the entropy of a finite distribution of double probabilities, in bits.</summary>
    /// <param name="distribution">Nonnegative probabilities summing to one.</param>
    /// <returns>The entropy in bits.</returns>
    /// <exception cref="ArgumentException">A probability is negative or not finite.</exception>
    public static double Of(IReadOnlyList<double> distribution)
    {
        var entropy = 0.0;

        foreach (var probability in distribution)
        {
            if (!double.IsFinite(probability) || probability < 0)
            {
                throw new ArgumentException("Probabilities must be finite and nonnegative.", nameof(distribution));
            }

            if (probability > 0)
            {
                entropy -= probability * Math.Log2(probability);
            }
        }

        return entropy;
    }
}
