using DSAExperimentation.Domain.Mathematics.Algebra.Rings;

namespace DSAExperimentation.Domain.Mathematics.Algebra.Representations;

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
