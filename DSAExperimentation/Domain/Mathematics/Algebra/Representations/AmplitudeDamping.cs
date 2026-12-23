using DSAExperimentation.Domain.Mathematics.Algebra.Rings;

namespace DSAExperimentation.Domain.Mathematics.Algebra.Representations;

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
