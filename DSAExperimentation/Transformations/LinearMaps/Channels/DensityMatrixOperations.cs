using DSAExperimentation.Transformations.LinearMaps.Spectra;
using DSAExperimentation.Values.Numbers.ComplexNumbers;

namespace DSAExperimentation.Transformations.LinearMaps.Channels;

/// <summary>The entropy of quantum states and the channel that replaces a state by noise.</summary>
public static class DensityMatrixOperations
{
    private const double Rounding = 1e-9;

    /// <summary>The von Neumann entropy S(ρ) = −Tr(ρ log₂ ρ) of a density matrix.</summary>
    /// <param name="density">The density matrix.</param>
    /// <returns>The entropy in bits, from 0 to the logarithm of the number of levels.</returns>
    /// <exception cref="ArgumentException">The matrix is no state: not Hermitian, of a trace other than 1, or negative in some direction.</exception>
    public static double VonNeumannEntropy(Complex[][] density)
    {
        DensityMatrix.RequireSquare(density);
        var shares = HermitianSpectrum.Of(density);

        return shares[0] < -Rounding || Math.Abs(shares.Sum() - 1) > Rounding
            ? throw new ArgumentException("The eigenvalues of a state are nonnegative and add up to 1.", nameof(density))
            : shares.Where(share => share > 0).Sum(share => -share * Math.Log2(share));
    }

    /// <summary>The depolarizing channel ρ ↦ (1 − p)ρ + p·I/d, for a system of d levels.</summary>
    /// <param name="density">The density matrix.</param>
    /// <param name="probability">The depolarizing probability in [0, 1].</param>
    /// <returns>The output density matrix.</returns>
    public static Complex[][] Depolarizing(Complex[][] density, double probability)
    {
        DensityMatrix.RequireSquare(density);

        if (!(probability >= 0.0 && probability <= 1.0))
        {
            throw new ArgumentOutOfRangeException(nameof(probability), probability, "Probability must be in [0, 1].");
        }

        var share = probability * density.Select((row, index) => row[index].Real).Sum() / density.Length;

        return [.. density.Select((row, first) => row.Select((entry, second) =>
            ((1 - probability) * entry) + (first == second ? share : 0)).ToArray())];
    }

    /// <summary>The state I/2 of one qubit about which nothing is known.</summary>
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
