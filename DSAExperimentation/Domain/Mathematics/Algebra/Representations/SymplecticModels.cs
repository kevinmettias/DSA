namespace DSAExperimentation.Domain.Mathematics.Algebra.Representations;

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
    /// <param name="first">The first observable f(q,p).</param>
    /// <param name="second">The second observable g(q,p).</param>
    /// <param name="q">The position coordinate.</param>
    /// <param name="p">The momentum coordinate.</param>
    /// <param name="step">The finite-difference step.</param>
    /// <returns>The bracket value.</returns>
    public static double PoissonBracket(
        Func<double, double, double> first,
        Func<double, double, double> second,
        double q,
        double p,
        double step = 1e-5)
    {
        ArgumentNullException.ThrowIfNull(first);
        ArgumentNullException.ThrowIfNull(second);
        if (step <= 0)
        {
            throw new ArgumentOutOfRangeException(nameof(step));
        }

        var dqFirst = (first(q + step, p) - first(q - step, p)) / (2 * step);
        var dpFirst = (first(q, p + step) - first(q, p - step)) / (2 * step);
        var dqSecond = (second(q + step, p) - second(q - step, p)) / (2 * step);
        var dpSecond = (second(q, p + step) - second(q, p - step)) / (2 * step);
        return (dqFirst * dpSecond) - (dpFirst * dqSecond);
    }

    /// <summary>Computes the Legendre transform H(p) = sup_v (p v − L(v)) on a finite velocity grid.</summary>
    /// <param name="lagrangian">The Lagrangian L(v).</param>
    /// <param name="momentum">The momentum p.</param>
    /// <returns>The Hamiltonian value.</returns>
    public static double LegendreHamiltonian(Func<double, double> lagrangian, double momentum)
    {
        ArgumentNullException.ThrowIfNull(lagrangian);
        var best = double.NegativeInfinity;
        for (var step = -4000; step <= 4000; step++)
        {
            var velocity = step / 1000.0;
            best = Math.Max(best, (momentum * velocity) - lagrangian(velocity));
        }

        return best;
    }
}
