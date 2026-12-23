using DSAExperimentation.Domain.Mathematics.Algebra.Rings;

namespace DSAExperimentation.Domain.Mathematics.Algebra.Representations;

/// <summary>Density-matrix, partial-trace and distinguishability operations for finite qubit states.</summary>
public static class DensityMatrix
{
    /// <summary>Builds the rank-one density matrix |ψ⟩⟨ψ|.</summary>
    /// <param name="pureState">The state vector.</param>
    /// <returns>The density matrix.</returns>
    public static Complex[][] FromPure(IReadOnlyList<Complex> pureState)
    {
        ArgumentNullException.ThrowIfNull(pureState);
        if (pureState.Count == 0)
        {
            throw new ArgumentException("A state vector must be nonempty.", nameof(pureState));
        }

        var size = pureState.Count;
        var density = new Complex[size][];
        for (var row = 0; row < size; row++)
        {
            density[row] = new Complex[size];
            for (var column = 0; column < size; column++)
            {
                density[row][column] = pureState[row] * Complex.Conjugate(pureState[column]);
            }
        }

        return density;
    }

    /// <summary>Traces out the second qubit of a two-qubit density matrix.</summary>
    /// <param name="density">The four-by-four density matrix in |q0 q1⟩ order.</param>
    /// <returns>The two-by-two reduced density matrix of the first qubit.</returns>
    public static Complex[][] PartialTraceSecondQubit(Complex[][] density)
    {
        ValidateSquare(density, 4);
        return
        [
            [density[0][0] + density[1][1], density[0][2] + density[1][3]],
            [density[2][0] + density[3][1], density[2][2] + density[3][3]],
        ];
    }

    /// <summary>The purity Tr(ρ²) of a density matrix.</summary>
    /// <param name="density">The density matrix.</param>
    /// <returns>The purity, one for pure states and less than one for mixed states.</returns>
    public static double Purity(Complex[][] density)
    {
        ArgumentNullException.ThrowIfNull(density);
        var size = density.Length;
        if (size == 0 || density.Any(row => row.Length != size))
        {
            throw new ArgumentException("The density matrix must be nonempty and square.", nameof(density));
        }

        var purity = 0.0;
        for (var row = 0; row < size; row++)
        {
            for (var column = 0; column < size; column++)
            {
                purity += (density[row][column] * density[column][row]).Real;
            }
        }

        return purity;
    }

    /// <summary>The trace distance 1/2 ||ρ − σ||_1 of two two-level density matrices.</summary>
    /// <param name="first">The first density matrix.</param>
    /// <param name="second">The second density matrix.</param>
    /// <returns>The trace distance in [0, 1].</returns>
    public static double TraceDistance(Complex[][] first, Complex[][] second)
    {
        ValidateSquare(first, 2);
        ValidateSquare(second, 2);
        var difference = new Complex[2][];
        for (var row = 0; row < 2; row++)
        {
            difference[row] = new Complex[2];
            for (var column = 0; column < 2; column++)
            {
                difference[row][column] = first[row][column] - second[row][column];
            }
        }

        var trace = (difference[0][0] + difference[1][1]).Real;
        var determinant = (difference[0][0].Real * difference[1][1].Real) - difference[0][1].SquaredMagnitude;
        var discriminant = Math.Max(0.0, (trace * trace) - (4.0 * determinant));
        var root = Math.Sqrt(discriminant);
        return 0.5 * (Math.Abs((trace + root) / 2.0) + Math.Abs((trace - root) / 2.0));
    }

    /// <summary>The squared overlap |⟨a|b⟩|² of two normalized pure states.</summary>
    /// <param name="first">The first pure state.</param>
    /// <param name="second">The second pure state.</param>
    /// <returns>The pure-state fidelity.</returns>
    public static double PureFidelity(IReadOnlyList<Complex> first, IReadOnlyList<Complex> second)
    {
        ArgumentNullException.ThrowIfNull(first);
        ArgumentNullException.ThrowIfNull(second);
        if (first.Count == 0 || first.Count != second.Count)
        {
            throw new ArgumentException("Pure states must be nonempty and equally sized.");
        }

        var overlap = Complex.Zero;
        for (var index = 0; index < first.Count; index++)
        {
            overlap += Complex.Conjugate(first[index]) * second[index];
        }

        return overlap.SquaredMagnitude;
    }

    private static void ValidateSquare(Complex[][] matrix, int size)
    {
        ArgumentNullException.ThrowIfNull(matrix);
        if (matrix.Length != size || matrix.Any(row => row.Length != size))
        {
            throw new ArgumentException($"Expected a {size}-by-{size} matrix.", nameof(matrix));
        }
    }
}

/// <summary>Pure-state entanglement measures for finite qubit states.</summary>
public static class Entanglement
{
    /// <summary>The two-qubit pure-state concurrence C = 2|ad − bc|.</summary>
    /// <param name="state">The four-component state in |00⟩, |01⟩, |10⟩, |11⟩ order.</param>
    /// <returns>The concurrence in [0, 1].</returns>
    public static double PureConcurrence(IReadOnlyList<Complex> state)
    {
        ArgumentNullException.ThrowIfNull(state);
        if (state.Count != 4)
        {
            throw new ArgumentException("Concurrence needs a two-qubit state vector.", nameof(state));
        }

        return 2.0 * (state[0] * state[3] - state[1] * state[2]).Magnitude;
    }
}

/// <summary>The amplitude-damping channel as a Kraus map.</summary>
public static class AmplitudeDamping
{
    /// <summary>Applies amplitude damping with decay probability gamma.</summary>
    /// <param name="density">The two-level density matrix.</param>
    /// <param name="gamma">The decay probability in [0, 1].</param>
    /// <returns>The damped density matrix.</returns>
    public static Complex[][] Apply(Complex[][] density, double gamma)
    {
        ArgumentNullException.ThrowIfNull(density);
        if (double.IsNaN(gamma) || gamma < 0 || gamma > 1)
        {
            throw new ArgumentOutOfRangeException(nameof(gamma));
        }

        var root = Math.Sqrt(1 - gamma);
        var decay = Math.Sqrt(gamma);
        return KrausChannel.Apply(density,
        [
            [
                [Complex.One, Complex.Zero],
                [Complex.Zero, new Complex(root, 0)],
            ],
            [
                [Complex.Zero, new Complex(decay, 0)],
                [Complex.Zero, Complex.Zero],
            ],
        ]);
    }
}
