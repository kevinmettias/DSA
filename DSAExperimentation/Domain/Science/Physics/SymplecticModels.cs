using DSAExperimentation.Transformations.RealFunctions.Extrema;
using DSAExperimentation.Transformations.RealFunctions.Smooth;

namespace DSAExperimentation.Domain.Science.Physics;

/// <summary>Finite symplectic geometry, Hamiltonian-flow and Poisson-bracket witnesses.</summary>
public static class SymplecticModels
{
    /// <summary>The canonical symplectic 2-form matrix ω on (q, p) phase space.</summary>
    public static double[,] CanonicalForm => new double[,] { { 0, 1 }, { -1, 0 } };

    /// <summary>Checks that a constant two-by-two skew form is nondegenerate (automatically closed in two dimensions).</summary>
    /// <param name="form">The two-by-two 2-form matrix.</param>
    /// <returns>True when the matrix is skew-symmetric with nonzero determinant.</returns>
    public static bool IsClosedNondegenerate(double[,] form)
    {
        ArgumentNullException.ThrowIfNull(form);
        if (form.GetLength(0) != 2 || form.GetLength(1) != 2)
        {
            return false;
        }

        var skew = Math.Abs(form[0, 0]) <= 1e-9 && Math.Abs(form[1, 1]) <= 1e-9
            && Math.Abs(form[0, 1] + form[1, 0]) <= 1e-9;
        var determinant = (form[0, 0] * form[1, 1]) - (form[0, 1] * form[1, 0]);
        return skew && Math.Abs(determinant) > 1e-9;
    }

    /// <summary>The determinant of the harmonic-oscillator Hamiltonian flow (Liouville area preservation).</summary>
    /// <param name="timeStep">The flow time.</param>
    /// <param name="frequency">The oscillator frequency.</param>
    /// <returns>The flow matrix determinant, equal to one.</returns>
    public static double FlowDeterminant(double timeStep, double frequency = 1.0)
    {
        var cosine = Math.Cos(frequency * timeStep);
        var sine = Math.Sin(frequency * timeStep);
        var a = cosine;
        var b = sine / frequency;
        var c = -frequency * sine;
        var d = cosine;
        return (a * d) - (b * c);
    }

    /// <summary>The canonical Poisson bracket {f,g} = ∂_q f ∂_p g − ∂_p f ∂_q g.</summary>
    /// <typeparam name="TFirst">The type of the first observable.</typeparam>
    /// <typeparam name="TSecond">The type of the second observable.</typeparam>
    /// <param name="first">The first observable f(q,p).</param>
    /// <param name="second">The second observable g(q,p).</param>
    /// <returns>The bracket, which is again a function of (q,p).</returns>
    public static PoissonBracket<TFirst, TSecond> PoissonBracket<TFirst, TSecond>(TFirst first, TSecond second)
        where TFirst : ISmoothFunction
        where TSecond : ISmoothFunction => new(first, second);

    /// <summary>Computes the Legendre transform H(p) = sup_v (p v − L(v)) of a convex Lagrangian.</summary>
    /// <param name="lagrangian">
    /// The convex Lagrangian L(v), finite at rest; NaN or positive infinity marks a velocity outside its domain.
    /// </param>
    /// <param name="momentum">The momentum p.</param>
    /// <returns>The Hamiltonian value, positive infinity when the supremum is unbounded.</returns>
    public static double LegendreHamiltonian(Func<double, double> lagrangian, double momentum)
    {
        ArgumentNullException.ThrowIfNull(lagrangian);

        double Along(double velocity)
        {
            var value = (momentum * velocity) - lagrangian(velocity);
            return double.IsNaN(value) ? double.NegativeInfinity : value;
        }

        if (double.IsNegativeInfinity(Along(0)))
        {
            throw new ArgumentException("The Lagrangian must be finite at zero velocity.", nameof(lagrangian));
        }

        return GoldenSection.OfConcave(Along).Value;
    }
}
