using DSAExperimentation.Domain.Mathematics.Algebra.Rings;

namespace DSAExperimentation.Domain.Mathematics.Category;

/// <summary>A finite one-round quantum-message verification transcript.</summary>
/// <param name="AcceptanceProbability">The verifier's measured acceptance probability.</param>
/// <param name="Accepted">Whether the threshold accepts.</param>
public readonly record struct QuantumInteractiveTranscript(double AcceptanceProbability, bool Accepted);

/// <summary>Finite one-round quantum-message interactive verification witness.</summary>
public static class QuantumInteractiveProof
{
    /// <summary>Runs a one-round verifier measurement on a normalized quantum witness.</summary>
    /// <param name="witness">The normalized prover message state vector.</param>
    /// <param name="observable">The square Hermitian verifier observable.</param>
    /// <param name="threshold">The acceptance threshold, defaulting to 2/3.</param>
    /// <returns>The transcript.</returns>
    public static QuantumInteractiveTranscript RunOneRound(
        IReadOnlyList<Complex> witness, Complex[][] observable, double threshold = 2.0 / 3.0)
    {
        ArgumentNullException.ThrowIfNull(witness);
        ArgumentNullException.ThrowIfNull(observable);
        var size = witness.Count;
        if (size == 0 || observable.Length != size || observable.Any(row => row.Length != size))
        {
            throw new ArgumentException("Witness and observable dimensions must match.", nameof(observable));
        }

        var norm = 0.0;
        for (var index = 0; index < size; index++)
        {
            norm += witness[index].SquaredMagnitude;
        }

        if (Math.Abs(norm - 1.0) > 1e-8)
        {
            throw new ArgumentException("The prover witness must be normalized.", nameof(witness));
        }

        var expectation = Complex.Zero;
        for (var row = 0; row < size; row++)
        {
            for (var column = 0; column < size; column++)
            {
                expectation += Complex.Conjugate(witness[row]) * observable[row][column] * witness[column];
            }
        }

        var probability = expectation.Real;
        return new QuantumInteractiveTranscript(probability, probability >= threshold - 1e-12);
    }
}
