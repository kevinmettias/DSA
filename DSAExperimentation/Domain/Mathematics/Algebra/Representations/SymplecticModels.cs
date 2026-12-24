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

        // p v − L(v) is concave, so it rises on at most one side of rest: face that side.
        var direction = Along(1) > Along(-1) ? 1.0 : -1.0;
        return MaximumOfConcave(speed => Along(direction * speed));
    }

    // The maximum of a concave function that does not rise from 0 towards -1. Doubling finds
    // low < middle < high with the middle value at least both ends, and each golden-section probe of
    // the longer side keeps that property, so the maximum stays inside the shrinking bracket.
    private static double MaximumOfConcave(Func<double, double> function)
    {
        const double LargestArgument = 1e150;
        const int Refinements = 200;
        var goldenFraction = (3 - Math.Sqrt(5)) / 2;
        var (low, middle, high) = (-1.0, 0.0, 1.0);
        var best = function(middle);

        for (var ahead = function(high); ahead > best; ahead = function(high))
        {
            if (high > LargestArgument)
            {
                return double.PositiveInfinity;
            }

            best = ahead;
            (low, middle, high) = (middle, high, 2 * high);
        }

        for (var refinement = 0; refinement < Refinements; refinement++)
        {
            var probe = high - middle > middle - low
                ? middle + (goldenFraction * (high - middle))
                : middle - (goldenFraction * (middle - low));
            var value = function(probe);
            var isBetter = value > best;

            if (probe > middle == isBetter)
            {
                low = isBetter ? middle : probe;
            }
            else
            {
                high = isBetter ? middle : probe;
            }

            if (isBetter)
            {
                (middle, best) = (probe, value);
            }
        }

        return best;
    }
}
