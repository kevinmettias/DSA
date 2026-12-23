using DSAExperimentation.Domain.Mathematics.Algebra.Rings;

namespace DSAExperimentation.Domain.Mathematics.Algebra.Representations;

/// <summary>ZYZ Euler angles plus the global phase of a single-qubit unitary.</summary>
/// <param name="Alpha">The first Z rotation angle.</param>
/// <param name="Beta">The Y rotation angle.</param>
/// <param name="Gamma">The second Z rotation angle.</param>
/// <param name="GlobalPhase">The global phase offset.</param>
public readonly record struct EulerAngles(double Alpha, double Beta, double Gamma, double GlobalPhase);

/// <summary>Single-qubit unitary synthesis and finite Clifford+T gate approximation.</summary>
public static class SingleQubitSynthesis
{
    private static readonly Complex[][] HadamardMatrix =
    [
        [new Complex(1.0 / Math.Sqrt(2.0), 0), new Complex(1.0 / Math.Sqrt(2.0), 0)],
        [new Complex(1.0 / Math.Sqrt(2.0), 0), new Complex(-1.0 / Math.Sqrt(2.0), 0)],
    ];

    private static readonly Complex[][] TMatrix =
    [
        [Complex.One, Complex.Zero],
        [Complex.Zero, new Complex(Math.Cos(Math.PI / 4), Math.Sin(Math.PI / 4))],
    ];

    /// <summary>Builds the Z-rotation matrix exp(-i α Z / 2).</summary>
    /// <param name="angle">The rotation angle in radians.</param>
    /// <returns>The two-by-two unitary matrix.</returns>
    public static Complex[][] RotationZ(double angle) =>
    [
        [new Complex(Math.Cos(-angle / 2), Math.Sin(-angle / 2)), Complex.Zero],
        [Complex.Zero, new Complex(Math.Cos(angle / 2), Math.Sin(angle / 2))],
    ];

    /// <summary>Builds the Y-rotation matrix exp(-i β Y / 2).</summary>
    /// <param name="angle">The rotation angle in radians.</param>
    /// <returns>The two-by-two unitary matrix.</returns>
    public static Complex[][] RotationY(double angle)
    {
        var cosine = Math.Cos(angle / 2);
        var sine = Math.Sin(angle / 2);
        return
        [
            [new Complex(cosine, 0), new Complex(-sine, 0)],
            [new Complex(sine, 0), new Complex(cosine, 0)],
        ];
    }

    /// <summary>Reconstructs U = e^{i phase} Rz(α) Ry(β) Rz(γ).</summary>
    /// <param name="angles">The Euler angles and global phase.</param>
    /// <returns>The reconstructed unitary matrix.</returns>
    public static Complex[][] FromAngles(EulerAngles angles)
    {
        var matrix = Multiply(RotationZ(angles.Alpha), Multiply(RotationY(angles.Beta), RotationZ(angles.Gamma)));
        var phase = new Complex(Math.Cos(angles.GlobalPhase), Math.Sin(angles.GlobalPhase));
        for (var row = 0; row < 2; row++)
        {
            for (var column = 0; column < 2; column++)
            {
                matrix[row][column] *= phase;
            }
        }

        return matrix;
    }

    /// <summary>Decomposes a two-by-two unitary into ZYZ angles and global phase.</summary>
    /// <param name="unitary">The unitary matrix.</param>
    /// <returns>The Euler decomposition.</returns>
    public static EulerAngles Decompose(Complex[][] unitary)
    {
        ValidateUnitary(unitary);
        var determinant = (unitary[0][0] * unitary[1][1]) - (unitary[0][1] * unitary[1][0]);
        var phase = 0.5 * Math.Atan2(determinant.Imaginary, determinant.Real);
        var phaseFactor = new Complex(Math.Cos(phase), Math.Sin(phase));
        Complex[][] normalized =
        [
            [unitary[0][0] / phaseFactor, unitary[0][1] / phaseFactor],
            [unitary[1][0] / phaseFactor, unitary[1][1] / phaseFactor],
        ];
        var entry00 = normalized[0][0];
        var entry10 = normalized[1][0];
        var magnitude00 = entry00.Magnitude;
        var magnitude10 = entry10.Magnitude;
        var beta = 2.0 * Math.Atan2(magnitude10, magnitude00);
        double alpha;
        double gamma;
        if (magnitude10 > 1e-10 && magnitude00 > 1e-10)
        {
            var sum = -2.0 * Math.Atan2(entry00.Imaginary, entry00.Real);
            var difference = 2.0 * Math.Atan2(entry10.Imaginary, entry10.Real);
            alpha = 0.5 * (sum + difference);
            gamma = 0.5 * (sum - difference);
        }
        else if (magnitude10 <= 1e-10)
        {
            alpha = -2.0 * Math.Atan2(entry00.Imaginary, entry00.Real);
            gamma = 0;
        }
        else
        {
            alpha = 2.0 * Math.Atan2(entry10.Imaginary, entry10.Real);
            gamma = 0;
        }

        return new EulerAngles(alpha, beta, gamma, phase);
    }

    /// <summary>Computes the phase-invariant operator distance 1 − |Tr(A†B)|/2.</summary>
    /// <param name="first">The first two-by-two unitary.</param>
    /// <param name="second">The second two-by-two unitary.</param>
    /// <returns>The distance in [0, 1].</returns>
    public static double Distance(Complex[][] first, Complex[][] second)
    {
        ArgumentNullException.ThrowIfNull(first);
        ArgumentNullException.ThrowIfNull(second);
        ValidateUnitary(first);
        ValidateUnitary(second);
        var trace = Complex.Zero;
        for (var row = 0; row < 2; row++)
        {
            for (var column = 0; column < 2; column++)
            {
                trace += Complex.Conjugate(first[column][row]) * second[column][row];
            }
        }

        return 1.0 - Math.Min(1.0, trace.Magnitude / 2.0);
    }

    /// <summary>Applies a word over gates H and T to the identity matrix.</summary>
    /// <param name="word">A word over the characters H and T, applied left to right.</param>
    /// <returns>The resulting unitary matrix.</returns>
    public static Complex[][] ApplyWord(string word)
    {
        ArgumentNullException.ThrowIfNull(word);
        var matrix = Identity();
        foreach (var symbol in word)
        {
            matrix = symbol switch
            {
                'H' => Multiply(HadamardMatrix, matrix),
                'T' => Multiply(TMatrix, matrix),
                _ => throw new ArgumentException($"Unknown gate symbol '{symbol}'.", nameof(word)),
            };
        }

        return matrix;
    }

    /// <summary>Searches Clifford+T words up to a length for the closest approximation to a target.</summary>
    /// <param name="target">The target unitary.</param>
    /// <param name="maximumLength">The maximum word length, between 0 and 14.</param>
    /// <returns>The best word and its phase-invariant distance.</returns>
    public static (string Word, double Distance) ApproximateCliffordT(Complex[][] target, int maximumLength)
    {
        ValidateUnitary(target);
        if (maximumLength < 0 || maximumLength > 14)
        {
            throw new ArgumentOutOfRangeException(nameof(maximumLength));
        }

        var bestWord = string.Empty;
        var bestDistance = Distance(Identity(), target);
        if (bestDistance < 1e-12)
        {
            return (bestWord, 0);
        }

        for (var length = 1; length <= maximumLength; length++)
        {
            var total = 1 << length;
            for (var mask = 0; mask < total; mask++)
            {
                var buffer = new char[length];
                for (var index = 0; index < length; index++)
                {
                    buffer[index] = ((mask >> index) & 1) == 0 ? 'H' : 'T';
                }

                var word = new string(buffer);
                var distance = Distance(ApplyWord(word), target);
                if (distance < bestDistance)
                {
                    bestDistance = distance;
                    bestWord = word;
                }

                if (bestDistance < 1e-12)
                {
                    return (bestWord, bestDistance);
                }
            }
        }

        return (bestWord, bestDistance);
    }

    private static Complex[][] Identity() =>
    [
        [Complex.One, Complex.Zero],
        [Complex.Zero, Complex.One],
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

    private static void ValidateUnitary(Complex[][] matrix)
    {
        ArgumentNullException.ThrowIfNull(matrix);
        if (matrix.Length != 2 || matrix[0].Length != 2 || matrix[1].Length != 2)
        {
            throw new ArgumentException("Expected a two-by-two matrix.", nameof(matrix));
        }

        for (var row = 0; row < 2; row++)
        {
            for (var column = 0; column < 2; column++)
            {
                var inner = Complex.Zero;
                for (var index = 0; index < 2; index++)
                {
                    inner += Complex.Conjugate(matrix[index][row]) * matrix[index][column];
                }

                var expected = row == column ? Complex.One : Complex.Zero;
                if ((inner - expected).Magnitude > 1e-8)
                {
                    throw new ArgumentException("Matrix is not unitary.", nameof(matrix));
                }
            }
        }
    }
}
