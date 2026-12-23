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

            conditional += probabilities[index] * QuantumInformation.VonNeumannEntropy(states[index]);
        }

        return QuantumInformation.VonNeumannEntropy(average) - conditional;
    }
}

/// <summary>Kraus-operator quantum channels on two-level density matrices.</summary>
public static class KrausChannel
{
    private const double Tolerance = 1e-9;

    /// <summary>Applies a completely positive trace-preserving map Σ K ρ K†.</summary>
    /// <param name="density">The input density matrix.</param>
    /// <param name="operators">The Kraus operators satisfying Σ K†K = I.</param>
    /// <returns>The output density matrix.</returns>
    public static Complex[][] Apply(Complex[][] density, IReadOnlyList<Complex[][]> operators)
    {
        ArgumentNullException.ThrowIfNull(density);
        ArgumentNullException.ThrowIfNull(operators);
        if (operators.Count == 0)
        {
            throw new ArgumentException("A channel needs at least one Kraus operator.", nameof(operators));
        }

        var completeness = new Complex[2][];
        for (var row = 0; row < 2; row++)
        {
            completeness[row] = [Complex.Zero, Complex.Zero];
        }

        foreach (var operatorMatrix in operators)
        {
            var product = Multiply(Adjoint(operatorMatrix), operatorMatrix);
            for (var row = 0; row < 2; row++)
            {
                for (var column = 0; column < 2; column++)
                {
                    completeness[row][column] += product[row][column];
                }
            }
        }

        for (var row = 0; row < 2; row++)
        {
            for (var column = 0; column < 2; column++)
            {
                var expected = row == column ? Complex.One : Complex.Zero;
                if ((completeness[row][column] - expected).Magnitude > Tolerance)
                {
                    throw new ArgumentException("Kraus operators must satisfy Σ K†K = I.", nameof(operators));
                }
            }
        }

        var result = new Complex[2][];
        for (var row = 0; row < 2; row++)
        {
            result[row] = [Complex.Zero, Complex.Zero];
        }

        foreach (var operatorMatrix in operators)
        {
            var term = Multiply(Multiply(operatorMatrix, density), Adjoint(operatorMatrix));
            for (var row = 0; row < 2; row++)
            {
                for (var column = 0; column < 2; column++)
                {
                    result[row][column] += term[row][column];
                }
            }
        }

        return result;
    }

    private static Complex[][] Adjoint(Complex[][] matrix) =>
    [
        [Complex.Conjugate(matrix[0][0]), Complex.Conjugate(matrix[1][0])],
        [Complex.Conjugate(matrix[0][1]), Complex.Conjugate(matrix[1][1])],
    ];

    private static Complex[][] Multiply(Complex[][] left, Complex[][] right) =>
    [
        [
            (left[0][0] * right[0][0]) + (left[0][1] * right[1][0]),
            (left[0][0] * right[0][1]) + (left[0][1] * right[1][1]),
        ],
        [
            (left[1][0] * right[0][0]) + (left[1][1] * right[1][0]),
            (left[1][0] * right[0][1]) + (left[1][1] * right[1][1]),
        ],
    ];
}
