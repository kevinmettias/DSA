using DSAExperimentation.Domain.Mathematics.Algebra.Rings;

namespace DSAExperimentation.Domain.Mathematics.Algebra.Representations;

/// <summary>Quantum information facts: von Neumann entropy, depolarizing channel, CHSH and bit-flip QEC.</summary>
public static class QuantumInformation
{
    /// <summary>The von Neumann entropy S(ρ) = −Tr(ρ log₂ ρ) of a two-level density matrix.</summary>
    /// <param name="density">The two-by-two density matrix.</param>
    /// <returns>The entropy in bits.</returns>
    public static double VonNeumannEntropy(Complex[][] density)
    {
        ArgumentNullException.ThrowIfNull(density);
        if (density.Length != 2 || density[0].Length != 2 || density[1].Length != 2)
        {
            throw new ArgumentException("This finite witness evaluates a two-by-two density matrix.", nameof(density));
        }

        var diagonal = density[0][0].Real + density[1][1].Real;
        var determinant = (density[0][0].Real * density[1][1].Real) - density[0][1].SquaredMagnitude;
        var discriminant = Math.Max(0.0, (diagonal * diagonal) - (4.0 * determinant));
        var root = Math.Sqrt(discriminant);
        var first = Math.Max(0.0, (diagonal + root) / 2.0);
        var second = Math.Max(0.0, (diagonal - root) / 2.0);
        var entropy = 0.0;

        foreach (var eigenvalue in new[] { first, second })
        {
            if (eigenvalue > 1e-15)
            {
                entropy -= eigenvalue * Math.Log2(eigenvalue);
            }
        }

        return entropy;
    }

    /// <summary>The depolarizing channel ρ ↦ (1 − p)ρ + p I/2.</summary>
    /// <param name="density">The input density matrix.</param>
    /// <param name="probability">The depolarizing probability in [0, 1].</param>
    /// <returns>The output density matrix.</returns>
    public static Complex[][] Depolarizing(Complex[][] density, double probability)
    {
        ArgumentNullException.ThrowIfNull(density);
        if (probability < 0.0 || probability > 1.0)
        {
            throw new ArgumentOutOfRangeException(nameof(probability), probability, "Probability must be in [0, 1].");
        }

        var scale = 1.0 - probability;
        var halfProbability = probability / 2.0;
        return
        [
            [new Complex((scale * density[0][0].Real) + halfProbability, 0.0), scale * density[0][1]],
            [scale * density[1][0], new Complex((scale * density[1][1].Real) + halfProbability, 0.0)],
        ];
    }

    /// <summary>The identity density matrix I/2.</summary>
    public static Complex[][] MaximallyMixed =>
    [
        [new Complex(0.5, 0.0), Complex.Zero],
        [Complex.Zero, new Complex(0.5, 0.0)],
    ];

    /// <summary>A pure computational-basis density matrix |0⟩⟨0|.</summary>
    public static Complex[][] PureZero =>
    [
        [Complex.One, Complex.Zero],
        [Complex.Zero, Complex.Zero],
    ];
}

/// <summary>The CHSH nonlocal game: classical value 3/4, quantum value cos²(π/8).</summary>
public static class ChshGame
{
    /// <summary>The best classical success probability, 3/4.</summary>
    public const double ClassicalValue = 0.75;

    /// <summary>The optimal quantum success probability, cos²(π/8) = (2 + √2)/4.</summary>
    public static double QuantumValue => (2.0 + Math.Sqrt(2.0)) / 4.0;
}

/// <summary>The three-qubit bit-flip repetition code.</summary>
public static class BitFlipCode
{
    /// <summary>Encodes one logical bit into three physical bits.</summary>
    /// <param name="logical">The logical bit.</param>
    /// <returns>The codeword.</returns>
    public static bool[] Encode(bool logical) => [logical, logical, logical];

    /// <summary>Decodes by majority vote, correcting one bit error.</summary>
    /// <param name="codeword">The three physical bits.</param>
    /// <returns>The logical bit.</returns>
    public static bool Decode(IReadOnlyList<bool> codeword)
    {
        ArgumentNullException.ThrowIfNull(codeword);
        if (codeword.Count != 3)
        {
            throw new ArgumentException("The repetition code has three physical bits.", nameof(codeword));
        }

        return codeword.Count(bit => bit) >= 2;
    }

    /// <summary>The two stabilizer syndrome bits Z₁Z₂ and Z₂Z₃.</summary>
    /// <param name="codeword">The three physical bits.</param>
    /// <returns>The syndrome bits; both zero on a valid codeword with at most one error.</returns>
    public static int[] Syndrome(IReadOnlyList<bool> codeword)
    {
        ArgumentNullException.ThrowIfNull(codeword);
        if (codeword.Count != 3)
        {
            throw new ArgumentException("The repetition code has three physical bits.", nameof(codeword));
        }

        return
        [
            (codeword[0] ^ codeword[1]) ? 1 : 0,
            (codeword[1] ^ codeword[2]) ? 1 : 0,
        ];
    }
}
