using DSAExperimentation.Domain.Mathematics.Algebra.Rings;

namespace DSAExperimentation.Domain.Mathematics.Topology;

// Synthetic differential geometry takes infinitesimals as nilpotent elements of a ring: ε is not zero,
// but ε² = 0, the algebraic shadow of U4's d² = 0 chain-complex law (and the internal logic of the
// finite topos in Categories/FiniteSetTopos.cs). DualNumber is the ring R[ε]/(ε²), implementing U1's
// commutative-ring contract, and evaluating a function on a + ε computes its derivative as the
// infinitesimal coefficient without a limit.
/// <summary>The dual-number ring R[ε]/(ε²), where ε is a nonzero nilpotent.</summary>
/// <param name="Real">The real part.</param>
/// <param name="Infinitesimal">The coefficient of ε.</param>
public readonly record struct DualNumber(double Real, double Infinitesimal) : ICommutativeRing<DualNumber>
{
    /// <summary>The nonzero nilpotent ε.</summary>
    public static DualNumber Epsilon => new(0.0, 1.0);

    /// <inheritdoc/>
    public static DualNumber Identity => default;

    /// <inheritdoc/>
    public static DualNumber One => new(1.0, 0.0);

    /// <inheritdoc/>
    public static DualNumber Combine(DualNumber left, DualNumber right) =>
        new(left.Real + right.Real, left.Infinitesimal + right.Infinitesimal);

    /// <inheritdoc/>
    public static DualNumber Invert(DualNumber value) =>
        new(-value.Real, -value.Infinitesimal);

    /// <inheritdoc/>
    public static DualNumber Multiply(DualNumber left, DualNumber right) =>
        new(
            left.Real * right.Real,
            (left.Real * right.Infinitesimal) + (left.Infinitesimal * right.Real));
}

/// <summary>The nilpotent infinitesimal law and automatic differentiation by dual numbers.</summary>
public static class SyntheticDifferentialGeometry
{
    /// <summary>The infinitesimal ε with ε² = 0.</summary>
    public static DualNumber Infinitesimal => DualNumber.Epsilon;

    /// <summary>Says whether a dual number squares to zero.</summary>
    /// <param name="value">The dual number.</param>
    /// <returns>True when value·value is the additive identity.</returns>
    public static bool IsNilpotent(DualNumber value) =>
        DualNumber.Multiply(value, value) == DualNumber.Identity;

    /// <summary>Says whether the infinitesimal satisfies the synthetic axiom ε² = 0.</summary>
    /// <returns>True when ε is nonzero and squares to zero.</returns>
    public static bool SatisfiesNilpotentAxiom =>
        Infinitesimal != DualNumber.Identity && IsNilpotent(Infinitesimal);

    /// <summary>Evaluates a function on a dual point, returning value and derivative together.</summary>
    /// <param name="function">The function on dual numbers.</param>
    /// <param name="point">The real evaluation point.</param>
    /// <returns>The dual number f(point + ε).</returns>
    public static DualNumber Evaluate(Func<DualNumber, DualNumber> function, double point)
    {
        ArgumentNullException.ThrowIfNull(function);
        return function(new DualNumber(point, 1.0));
    }

    /// <summary>Computes the derivative of a function at a point using ε² = 0.</summary>
    /// <param name="function">The function on dual numbers.</param>
    /// <param name="point">The real evaluation point.</param>
    /// <returns>The coefficient of ε in f(point + ε).</returns>
    public static double Derivative(Func<DualNumber, DualNumber> function, double point) =>
        Evaluate(function, point).Infinitesimal;
}
