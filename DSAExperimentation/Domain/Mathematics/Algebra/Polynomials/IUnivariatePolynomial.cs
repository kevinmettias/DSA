using DSAExperimentation.Operations.Semirings.Rings.Fields;

namespace DSAExperimentation.Domain.Mathematics.Algebra.Polynomials;

// A univariate polynomial over a field witness: a finite coefficient sequence with a degree, indexed
// coefficient access, evaluation, addition and multiplication. PolynomialRing below is the
// ICommutativeRing witness over the same values; the ring laws are associativity, commutativity,
// distributivity, identity and additive inverse. This contract is the value view; the factorization
// engine lives in Algorithms/Algebra/Polynomials.
/// <summary>A univariate polynomial over a field, with degree, coefficients, evaluation, add and multiply.</summary>
/// <typeparam name="TField">The coefficient field witness.</typeparam>
public interface IUnivariatePolynomial<TField>
    where TField : struct, IField<long>
{
    /// <summary>The highest nonzero degree, or -1 for the zero polynomial.</summary>
    int Degree { get; }

    /// <summary>The coefficient at a degree, zero beyond the degree.</summary>
    /// <param name="degree">The coefficient's degree.</param>
    /// <returns>The coefficient.</returns>
    long CoefficientAt(int degree);

    /// <summary>Evaluates the polynomial at a field element.</summary>
    /// <param name="value">The point to evaluate at.</param>
    /// <returns>The polynomial value.</returns>
    long Evaluate(long value);

    /// <summary>Adds another polynomial.</summary>
    /// <param name="other">The polynomial to add.</param>
    /// <returns>The sum.</returns>
    IUnivariatePolynomial<TField> Add(IUnivariatePolynomial<TField> other);

    /// <summary>Multiplies by another polynomial.</summary>
    /// <param name="other">The polynomial to multiply by.</param>
    /// <returns>The product.</returns>
    IUnivariatePolynomial<TField> Multiply(IUnivariatePolynomial<TField> other);
}
