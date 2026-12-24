using DSAExperimentation.Algorithms.Matrices.Spectra;

namespace DSAExperimentation.Domain.Mathematics.Algebra.Representations;

// An adversary matrix weighs pairs of inputs on which the function differs. One query to input bit i can only make
// progress on the pairs that differ in bit i, so the number of queries is at least about the norm of the whole matrix
// over the greatest norm of the parts that a single bit can tell apart.
/// <summary>The spectral adversary lower bound on quantum query complexity.</summary>
public static class AdversaryMethod
{
    private const double Tolerance = 1e-12;

    /// <summary>Computes ‖Γ‖ / max_i ‖Γ∘D_i‖, where D_i keeps the pairs of inputs that differ in bit i.</summary>
    /// <param name="function">The function to compute, on inputs given as bit masks.</param>
    /// <param name="inputs">The inputs that the rows and columns of the matrix stand for.</param>
    /// <param name="adversary">The symmetric matrix Γ, zero where the function is equal.</param>
    /// <returns>
    /// The bound B. An algorithm that errs with chance at most ε makes at least (1 − 2√(ε(1−ε)))·B/2 queries.
    /// </returns>
    public static double QueryBound(
        Func<int, bool> function, IReadOnlyList<int> inputs, IReadOnlyList<double[]> adversary)
    {
        ArgumentNullException.ThrowIfNull(function);
        ArgumentNullException.ThrowIfNull(inputs);
        ArgumentNullException.ThrowIfNull(adversary);

        if (inputs.Count != adversary.Count || inputs.Distinct().Count() != inputs.Count)
        {
            throw new ArgumentException("The matrix needs one row per distinct input.", nameof(adversary));
        }

        for (var row = 0; row < inputs.Count; row++)
        {
            for (var column = 0; column < inputs.Count; column++)
            {
                if (Math.Abs(adversary[row][column]) > Tolerance && function(inputs[row]) == function(inputs[column]))
                {
                    throw new ArgumentException("A pair with equal values must have no weight.", nameof(adversary));
                }
            }
        }

        var bits = 32 - int.LeadingZeroCount(inputs.Aggregate(0, (all, input) => all | input));
        var perBit = Enumerable.Range(0, bits).Select(bit => SpectralNorm(
        [
            .. adversary.Select((row, first) => row.Select((weight, second) =>
                (((inputs[first] ^ inputs[second]) >> bit) & 1) == 1 ? weight : 0.0).ToArray()),
        ])).DefaultIfEmpty().Max();

        return perBit > 0 ? SpectralNorm(adversary) / perBit : 0.0;
    }

    /// <summary>The bound for the OR of n bits, from the inputs with at most one bit set: √n, Grover's scaling.</summary>
    /// <param name="inputBits">The number of bits n, from 1 to 30.</param>
    /// <returns>The adversary bound.</returns>
    public static double OrBound(int inputBits)
    {
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(inputBits);
        ArgumentOutOfRangeException.ThrowIfGreaterThan(inputBits, 30);
        int[] inputs = [0, .. Enumerable.Range(0, inputBits).Select(bit => 1 << bit)];
        return QueryBound(input => input != 0, inputs, [.. inputs.Select(first =>
            inputs.Select(second => (first == 0) != (second == 0) ? 1.0 : 0.0).ToArray())]);
    }

    /// <summary>The spectral norm of a symmetric matrix.</summary>
    /// <param name="matrix">The rows of the matrix.</param>
    /// <returns>The largest absolute eigenvalue.</returns>
    public static double SpectralNorm(IReadOnlyList<double[]> matrix)
    {
        var spectrum = SymmetricEigenbasis.Of(matrix).Values;
        return spectrum.Count == 0
            ? throw new ArgumentException("The matrix must not be empty.", nameof(matrix))
            : Math.Max(Math.Abs(spectrum[0]), Math.Abs(spectrum[^1]));
    }
}
