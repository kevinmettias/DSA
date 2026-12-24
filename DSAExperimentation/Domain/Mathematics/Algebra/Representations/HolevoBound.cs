using DSAExperimentation.Domain.Mathematics.Algebra.Rings;

namespace DSAExperimentation.Domain.Mathematics.Algebra.Representations;

/// <summary>The Holevo bound: how many bits a measurement can at most learn about which of several states was sent.</summary>
public static class HolevoBound
{
    private const double Rounding = 1e-9;

    /// <summary>Computes χ = S(Σ pᵢρᵢ) − Σ pᵢS(ρᵢ).</summary>
    /// <param name="probabilities">How likely each state is sent; they add up to 1.</param>
    /// <param name="states">The density matrices of the states, all of one system.</param>
    /// <returns>The Holevo quantity in bits, at most the logarithm of the number of levels.</returns>
    /// <exception cref="ArgumentException">The probabilities are none, or the states are not as many or not of one system.</exception>
    public static double Of(IReadOnlyList<double> probabilities, IReadOnlyList<Complex[][]> states)
    {
        ArgumentNullException.ThrowIfNull(probabilities);
        ArgumentNullException.ThrowIfNull(states);

        if (probabilities.Count != states.Count || probabilities.Count == 0
            || probabilities.Any(probability => !(probability >= 0)) || Math.Abs(probabilities.Sum() - 1) > Rounding)
        {
            throw new ArgumentException("There must be one probability for each state, and they must add up to 1.", nameof(probabilities));
        }

        var size = states[0].Length;

        if (states.Any(state => state.Length != size || state.Any(row => row.Length != size)))
        {
            throw new ArgumentException("The states must be of one system.", nameof(states));
        }

        Complex[][] average = [.. Enumerable.Range(0, size).Select(row => Enumerable.Range(0, size).Select(column =>
            states.Zip(probabilities, (state, probability) => state[row][column] * probability).Aggregate(Complex.Zero, (sum, part) => sum + part)).ToArray())];

        return DensityMatrixOperations.VonNeumannEntropy(average)
            - states.Zip(probabilities, (state, probability) => probability * DensityMatrixOperations.VonNeumannEntropy(state)).Sum();
    }
}
