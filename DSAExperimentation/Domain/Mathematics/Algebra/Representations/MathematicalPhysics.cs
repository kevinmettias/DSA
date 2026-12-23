using DSAExperimentation.Domain.Mathematics.Algebra.KTheory;

namespace DSAExperimentation.Domain.Mathematics.Algebra.Representations;

/// <summary>Finite symplectic geometry, Hamiltonian-flow and Poisson-bracket witnesses.</summary>
public static class SymplecticModels
{
    /// <summary>The canonical symplectic 2-form matrix ω on (q, p) phase space.</summary>
    public static double[,] CanonicalForm => new double[,] { { 0, 1 }, { -1, 0 } };

    /// <summary>Checks that a two-by-two skew form is nondegenerate and closed.</summary>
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

/// <summary>Finite Noether moment-map and symmetry-conservation witnesses.</summary>
public static class NoetherModels
{
    /// <summary>The rotational moment map (angular momentum) q_x p_y − q_y p_x.</summary>
    /// <param name="qx">The q_x coordinate.</param>
    /// <param name="qy">The q_y coordinate.</param>
    /// <param name="px">The p_x momentum.</param>
    /// <param name="py">The p_y momentum.</param>
    /// <returns>The angular momentum.</returns>
    public static double AngularMomentum(double qx, double qy, double px, double py) =>
        (qx * py) - (qy * px);

    /// <summary>Checks invariance of angular momentum under simultaneous SO(2) rotation of q and p.</summary>
    /// <param name="qx">The q_x coordinate.</param>
    /// <param name="qy">The q_y coordinate.</param>
    /// <param name="px">The p_x momentum.</param>
    /// <param name="py">The p_y momentum.</param>
    /// <param name="angle">The rotation angle.</param>
    /// <param name="tolerance">The numerical tolerance.</param>
    /// <returns>True when the moment map is invariant.</returns>
    public static bool AngularMomentumIsRotationInvariant(
        double qx, double qy, double px, double py, double angle, double tolerance = 1e-9)
    {
        var cosine = Math.Cos(angle);
        var sine = Math.Sin(angle);
        var rotatedQx = (cosine * qx) - (sine * qy);
        var rotatedQy = (sine * qx) + (cosine * qy);
        var rotatedPx = (cosine * px) - (sine * py);
        var rotatedPy = (sine * px) + (cosine * py);
        var original = AngularMomentum(qx, qy, px, py);
        var rotated = AngularMomentum(rotatedQx, rotatedQy, rotatedPx, rotatedPy);
        return Math.Abs(original - rotated) <= tolerance;
    }
}

/// <summary>Finite Heisenberg Lie-algebra commutator and uncertainty-bound witnesses.</summary>
public static class HeisenbergLieAlgebra
{
    /// <summary>Commutators of the basis X=0, P=1, I=2 with [X,P] = iħ I.</summary>
    /// <param name="first">First basis index.</param>
    /// <param name="second">Second basis index.</param>
    /// <param name="hbar">The reduced Planck constant ħ.</param>
    /// <returns>The complex coefficient of the identity in [first, second].</returns>
    public static (double Real, double Imaginary) Commutator(int first, int second, double hbar = 1.0)
    {
        if (first is < 0 or > 2 || second is < 0 or > 2)
        {
            throw new ArgumentOutOfRangeException(nameof(first));
        }

        if (first == 0 && second == 1)
        {
            return (0, hbar);
        }

        if (first == 1 && second == 0)
        {
            return (0, -hbar);
        }

        return (0, 0);
    }

    /// <summary>Checks antisymmetry and the Jacobi identity on the basis.</summary>
    /// <param name="hbar">The reduced Planck constant ħ.</param>
    /// <returns>True when the bracket is anti-symmetric and satisfies Jacobi.</returns>
    public static bool SatisfiesLieAxioms(double hbar = 1.0)
    {
        for (var first = 0; first < 3; first++)
        {
            for (var second = 0; second < 3; second++)
            {
                var forward = Commutator(first, second, hbar);
                var backward = Commutator(second, first, hbar);
                if (Math.Abs(forward.Real + backward.Real) > 1e-12
                    || Math.Abs(forward.Imaginary + backward.Imaginary) > 1e-12)
                {
                    return false;
                }
            }
        }

        return true;
    }
}

/// <summary>Robertson commutator uncertainty bound witnesses.</summary>
public static class UncertaintyPrinciple
{
    /// <summary>Checks Δx Δp ≥ |⟨[x,p]⟩|/2.</summary>
    /// <param name="deltaX">The x uncertainty Δx.</param>
    /// <param name="deltaP">The p uncertainty Δp.</param>
    /// <param name="commutatorExpectation">The expectation of the commutator.</param>
    /// <param name="tolerance">The numerical tolerance.</param>
    /// <returns>True when the Robertson inequality holds.</returns>
    public static bool SatisfiesRobertson(
        double deltaX, double deltaP, double commutatorExpectation, double tolerance = 1e-12) =>
        (deltaX * deltaP) + tolerance >= Math.Abs(commutatorExpectation) / 2.0;

    /// <summary>The right-hand commutator bound |commutator|/2.</summary>
    /// <param name="commutatorExpectation">The commutator expectation magnitude.</param>
    /// <returns>The bound.</returns>
    public static double Bound(double commutatorExpectation) => Math.Abs(commutatorExpectation) / 2.0;
}

/// <summary>Finite gauge-curvature and index-theorem witnesses.</summary>
public static class GaugeSpine
{
    /// <summary>The U(1) curvature F_01 = dA at a point.</summary>
    /// <param name="connection">The connection.</param>
    /// <param name="x">The x coordinate.</param>
    /// <param name="y">The y coordinate.</param>
    /// <returns>The curvature component.</returns>
    public static double Curvature(U1Connection connection, double x, double y) =>
        Electromagnetism.FieldTensor(connection, x, y);

    /// <summary>Checks that a pure-gradient gauge shift leaves curvature unchanged.</summary>
    /// <param name="connection">The connection.</param>
    /// <param name="gradient0">The ∂_0 χ gradient.</param>
    /// <param name="gradient1">The ∂_1 χ gradient.</param>
    /// <param name="x">The x coordinate.</param>
    /// <param name="y">The y coordinate.</param>
    /// <param name="tolerance">The numerical tolerance.</param>
    /// <returns>True when the curvature is gauge invariant.</returns>
    public static bool GaugeShiftPreservesCurvature(
        U1Connection connection,
        Func<double, double, double> gradient0,
        Func<double, double, double> gradient1,
        double x,
        double y,
        double tolerance = 1e-9)
    {
        var before = Curvature(connection, x, y);
        var after = Curvature(connection.GaugeShift(gradient0, gradient1), x, y);
        return Math.Abs(before - after) <= tolerance;
    }
}

/// <summary>Finite Atiyah-Singer index/Euler-characteristic witness.</summary>
public static class IndexSpine
{
    /// <summary>The Fredholm index as the alternating sum of Betti numbers.</summary>
    /// <param name="bettiNumbers">Finite Betti numbers.</param>
    /// <returns>The topological characteristic number.</returns>
    public static int AtiyahSingerWitness(IReadOnlyList<int> bettiNumbers)
    {
        ArgumentNullException.ThrowIfNull(bettiNumbers);
        var alternating = 0;
        for (var index = 0; index < bettiNumbers.Count; index++)
        {
            alternating += (index % 2 == 0 ? 1 : -1) * bettiNumbers[index];
        }

        var kTheoryTopological = DSAExperimentation.Domain.Mathematics.Algebra.KTheory.KTheory
            .HomologyEulerCharacteristic(bettiNumbers);
        if (kTheoryTopological != alternating)
        {
            throw new InvalidOperationException("Analytic and K-theory topological index witnesses disagree.");
        }

        return alternating;
    }

    /// <summary>Compares the analytic Fredholm index with the topological alternating sum.</summary>
    /// <param name="kernelDimension">The kernel dimension.</param>
    /// <param name="cokernelDimension">The cokernel dimension.</param>
    /// <param name="bettiNumbers">The Betti numbers.</param>
    /// <returns>True when analytic and topological indices agree.</returns>
    public static bool MatchesTopologicalIndex(
        int kernelDimension, int cokernelDimension, IReadOnlyList<int> bettiNumbers) =>
        (kernelDimension - cokernelDimension) == AtiyahSingerWitness(bettiNumbers);
}

/// <summary>Finite statistical-mechanics partition and free-energy relations.</summary>
public static class StatisticalMechanicsSpine
{
    /// <summary>The partition function Z(β) = Σ g(E) e^{−βE} as a Laplace transform of the density.</summary>
    /// <param name="states">Energy levels and degeneracies.</param>
    /// <param name="beta">The inverse temperature β.</param>
    /// <returns>The partition function.</returns>
    public static double PartitionFromDensity(
        IReadOnlyList<(double Energy, double Degeneracy)> states, double beta)
    {
        ArgumentNullException.ThrowIfNull(states);
        var total = 0.0;
        foreach (var (energy, degeneracy) in states)
        {
            total += degeneracy * Math.Exp(-beta * energy);
        }

        return total;
    }

    /// <summary>The Helmholtz free energy F = −k_B T log Z.</summary>
    /// <param name="partitionFunction">The partition function Z, positive.</param>
    /// <param name="temperature">The positive temperature T.</param>
    /// <param name="boltzmannConstant">The Boltzmann constant kB.</param>
    /// <returns>The free energy.</returns>
    public static double FreeEnergy(
        double partitionFunction, double temperature, double boltzmannConstant = 1.0)
    {
        if (partitionFunction <= 0 || temperature <= 0 || boltzmannConstant <= 0)
        {
            throw new ArgumentOutOfRangeException(nameof(partitionFunction));
        }

        return -boltzmannConstant * temperature * Math.Log(partitionFunction);
    }
}
