using System.Diagnostics.CodeAnalysis;
using DSAExperimentation.Operations.Modules;
using DSAExperimentation.Operations.Modules.Free;

namespace DSAExperimentation.Operations.Semirings.Rings.Polynomials;

// Putting in values is the linear map that takes each monomial to its value. It keeps products as well, because taking a
// monomial to its value does.
/// <summary>Reading polynomials in several variables as functions.</summary>
/// <typeparam name="Element">The coefficients and the values.</typeparam>
/// <typeparam name="TRing">Their ring.</typeparam>
public static class PolynomialValues<Element, TRing>
    where TRing : struct, ICommutativeRing<Element>
{
    /// <summary>The value of a polynomial at a point.</summary>
    /// <param name="polynomial">The polynomial.</param>
    /// <param name="point">A value for each variable that occurs.</param>
    /// <returns>The value there.</returns>
    public static Element At(FormalSum<Monomial, Element> polynomial, IReadOnlyList<Element> point) =>
        FreeModule<Monomial, Element, TRing>.Extend<Element, RingModule<Element, TRing>>(
            polynomial, monomial => monomial.ValueAt<Element, MultiplicativeCommutativeMonoid<TRing, Element>>(point));

    /// <summary>Whether a polynomial has the same value everywhere because no variable occurs in it.</summary>
    /// <param name="polynomial">The polynomial.</param>
    /// <param name="value">That value.</param>
    /// <returns>Whether no variable occurs.</returns>
    public static bool IsConstant(FormalSum<Monomial, Element> polynomial, [MaybeNullWhen(false)] out Element value)
    {
        ArgumentNullException.ThrowIfNull(polynomial);
        var isConstant = polynomial.Terms.Keys.All(monomial => monomial.Degree == 0);
        value = isConstant ? FreeModule<Monomial, Element, TRing>.CoefficientOf(polynomial, Monomial.Identity) : default;
        return isConstant;
    }
}
