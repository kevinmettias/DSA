using DSAExperimentation.Domain.Mathematics.Algebra.Rings;

namespace DSAExperimentation.Domain.Mathematics.Algebra.Representations;

/// <summary>The Holevo capacity bound of an ensemble of quantum states.</summary>
public static class HolevoBound
{
    /// <summary>Computes χ = S(Σ p_i ρ_i) − Σ p_i S(ρ_i) for two-level states.</summary>
    /// <param name="probabilities">The ensemble probabilities summing to one.</param>
    /// <param name="states">The corresponding two-by-two density matrices.</param>
    /// <returns>The Holevo quantity in bits.</returns>
    public static double Of(IReadOnlyList<double> probabilities, IReadOnlyList<Complex[][]> states)
    {
        ArgumentNullException.ThrowIfNull(probabilities);
        ArgumentNullException.ThrowIfNull(states);
        if (probabilities.Count != states.Count || probabilities.Count == 0)
        {
            throw new ArgumentException("Probabilities and states must be nonempty and equally sized.");
        }

        var average = new Complex[2][];
        for (var row = 0; row < 2; row++)
        {
            average[row] = [Complex.Zero, Complex.Zero];
        }

        var conditional = 0.0;
        for (var index = 0; index < probabilities.Count; index++)
        {
            for (var row = 0; row < 2; row++)
            {
                for (var column = 0; column < 2; column++)
                {
                    average[row][column] += states[index][row][column] * probabilities[index];
                }
            }

            conditional += probabilities[index] * DensityMatrixOperations.VonNeumannEntropy(states[index]);
        }

        return DensityMatrixOperations.VonNeumannEntropy(average) - conditional;
    }
}
