using DSAExperimentation.Domain.Mathematics.Algebra.Rings;

namespace DSAExperimentation.Domain.Mathematics.Category;

// The verifier tosses a private coin, sends the prover one of two known pure states, and accepts when the prover says
// which. If the states differ enough, a good prover convinces the verifier; if they are the same state, no prover does
// better than a guess. It is the quantum form of the proof that two graphs are not isomorphic.
/// <summary>A two-message quantum interactive proof that two pure states are far apart.</summary>
public static class QuantumInteractiveProof
{
    /// <summary>The chance that the verifier accepts a prover who measures the state it is sent.</summary>
    /// <param name="first">The normalized state sent when the coin shows heads.</param>
    /// <param name="second">The normalized state sent when the coin shows tails.</param>
    /// <param name="answerSecond">The prover's measurement: the operator of its answer "the second state".</param>
    /// <returns>The acceptance probability over the coin and the measurement.</returns>
    public static double AcceptanceProbability(
        IReadOnlyList<Complex> first, IReadOnlyList<Complex> second, Complex[][] answerSecond)
    {
        var wronglySecond = QmaVerifier.AcceptanceProbability(first, answerSecond);
        var rightlySecond = QmaVerifier.AcceptanceProbability(second, answerSecond);
        return ((1.0 - wronglySecond) + rightlySecond) / 2.0;
    }

    /// <summary>The best measurement a prover can make: the projector onto where the second state weighs more.</summary>
    /// <param name="first">The normalized state sent when the coin shows heads.</param>
    /// <param name="second">The normalized state sent when the coin shows tails.</param>
    /// <returns>The operator of the answer "the second state".</returns>
    public static Complex[][] BestMeasurement(IReadOnlyList<Complex> first, IReadOnlyList<Complex> second)
    {
        var difference = Difference(first, second);
        var distance = Distance(difference);
        var size = difference.Length;
        var projector = new Complex[size][];

        // The difference D has eigenvalues ±distance on the span of the two states and 0 elsewhere, so
        // (D² + distance·D) / (2·distance²) is the projector onto its positive part.
        for (var row = 0; row < size; row++)
        {
            projector[row] = new Complex[size];

            for (var column = 0; column < size && distance > 0; column++)
            {
                var square = Complex.Zero;

                for (var inner = 0; inner < size; inner++)
                {
                    square += difference[row][inner] * difference[inner][column];
                }

                projector[row][column] = (square + (distance * difference[row][column])) / (2.0 * distance * distance);
            }
        }

        return projector;
    }

    /// <summary>The greatest acceptance probability of any prover, (1 + trace distance) / 2.</summary>
    /// <param name="first">The normalized state sent when the coin shows heads.</param>
    /// <param name="second">The normalized state sent when the coin shows tails.</param>
    /// <returns>The Helstrom bound: 1/2 for equal states and 1 for orthogonal ones.</returns>
    public static double BestAcceptance(IReadOnlyList<Complex> first, IReadOnlyList<Complex> second) =>
        (1.0 + Distance(Difference(first, second))) / 2.0;

    // The projector onto the second state less the projector onto the first.
    private static Complex[][] Difference(IReadOnlyList<Complex> first, IReadOnlyList<Complex> second)
    {
        ArgumentNullException.ThrowIfNull(first);
        ArgumentNullException.ThrowIfNull(second);

        if (first.Count == 0 || first.Count != second.Count)
        {
            throw new ArgumentException("The two states must have the same dimension.", nameof(second));
        }

        var indices = Enumerable.Range(0, first.Count).ToArray();
        return
        [
            .. indices.Select(row => indices.Select(column =>
                (second[row] * Complex.Conjugate(second[column])) - (first[row] * Complex.Conjugate(first[column]))).ToArray()),
        ];
    }

    // Its squared entries add up to the sum of its squared eigenvalues, which is twice the squared distance.
    private static double Distance(Complex[][] difference) =>
        Math.Sqrt(difference.Sum(row => row.Sum(entry => entry.SquaredMagnitude)) / 2.0);
}
