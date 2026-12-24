using DSAExperimentation.Domain.Mathematics.Algebra.Rings;

namespace DSAExperimentation.Domain.Mathematics.Algebra.Representations;

// Every map that takes states to states, also when the system is only part of a larger one, is a sum ρ ↦ Σ KρK† with Σ K†K = I
// (Kraus, 1971). The operators need not be square: a channel may forget a part of the system, or add one.
/// <summary>Quantum channels given by their Kraus operators.</summary>
public static class KrausChannel
{
    private const double Tolerance = 1e-9;

    /// <summary>Applies the completely positive trace-preserving map Σ KρK†.</summary>
    /// <param name="density">The input density matrix.</param>
    /// <param name="operators">The Kraus operators, all of one shape and with a column for each level of the input, satisfying Σ K†K = I.</param>
    /// <returns>The output density matrix.</returns>
    /// <exception cref="ArgumentException">The operators do not fit the state, or do not keep the trace.</exception>
    public static Complex[][] Apply(Complex[][] density, IReadOnlyList<Complex[][]> operators)
    {
        DensityMatrix.RequireSquare(density);
        ArgumentNullException.ThrowIfNull(operators);

        if (operators.Count == 0 || operators[0].Length == 0
            || operators.Any(given => given.Length != operators[0].Length || given.Any(row => row.Length != density.Length)))
        {
            throw new ArgumentException("A channel needs Kraus operators of one shape that fit the state.", nameof(operators));
        }

        var kept = Sum(operators.Select(given => Multiply(Adjoint(given), given)));

        if (kept.Where((row, first) => row.Where((entry, second) => (entry - (first == second ? 1 : 0)).Magnitude > Tolerance).Any()).Any())
        {
            throw new ArgumentException("Kraus operators must satisfy Σ K†K = I.", nameof(operators));
        }

        return Sum(operators.Select(given => Multiply(Multiply(given, density), Adjoint(given))));
    }

    private static Complex[][] Sum(IEnumerable<Complex[][]> matrices) =>
        matrices.Aggregate((left, right) => [.. left.Zip(right, (one, other) => one.Zip(other, (first, second) => first + second).ToArray())]);

    private static Complex[][] Adjoint(Complex[][] matrix) =>
        [.. matrix[0].Select((_, column) => matrix.Select(row => Complex.Conjugate(row[column])).ToArray())];

    private static Complex[][] Multiply(Complex[][] left, Complex[][] right) =>
        [.. left.Select(row => right[0].Select((_, column) =>
            row.Select((entry, middle) => entry * right[middle][column]).Aggregate(Complex.Zero, (sum, part) => sum + part)).ToArray())];
}
