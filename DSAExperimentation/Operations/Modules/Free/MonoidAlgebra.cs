using DSAExperimentation.Operations.Monoids;
using DSAExperimentation.Operations.Semirings.Rings;

namespace DSAExperimentation.Operations.Modules.Free;

// Finite sums over a monoid, multiplied by multiplying the basis elements and distributing. Many rings with a name of their
// own are this one over some monoid:
//
//     whole numbers under addition         polynomials in one variable, with negative powers when negative numbers occur
//     monomials                            polynomials in as many variables as one likes
//     positive numbers under multiplication    arithmetic functions with Dirichlet's product
//     words under concatenation            polynomials whose variables do not commute
//     the elements of a group              the group algebra, whose modules are the representations of the group
//
// What maps the monoid into an algebra and keeps products extends in one way to the whole ring, by FreeModule.Extend. For
// polynomials that is putting in a value for each variable.
/// <summary>The ring of finite sums of elements of a monoid, with coefficients in a commutative ring.</summary>
/// <typeparam name="Basis">The elements of the monoid.</typeparam>
/// <typeparam name="Element">The coefficients.</typeparam>
/// <typeparam name="TMonoid">The monoid.</typeparam>
/// <typeparam name="TRing">The ring of the coefficients.</typeparam>
public readonly struct MonoidAlgebra<Basis, Element, TMonoid, TRing> : IRing<FormalSum<Basis, Element>>
    where Basis : notnull
    where TMonoid : struct, IMonoid<Basis>
    where TRing : struct, ICommutativeRing<Element>
{
    /// <summary>The sum without terms.</summary>
    public static FormalSum<Basis, Element> Identity => FreeModule<Basis, Element, TRing>.Identity;

    /// <summary>The monoid's identity, taken once.</summary>
    public static FormalSum<Basis, Element> One { get; } = FreeModule<Basis, Element, TRing>.Of(TMonoid.Identity);

    /// <summary>The sum of two elements.</summary>
    /// <param name="left">The first element.</param>
    /// <param name="right">The second element.</param>
    /// <returns>Their sum.</returns>
    public static FormalSum<Basis, Element> Combine(FormalSum<Basis, Element> left, FormalSum<Basis, Element> right) =>
        FreeModule<Basis, Element, TRing>.Combine(left, right);

    /// <summary>The element with every coefficient negated.</summary>
    /// <param name="value">The element.</param>
    /// <returns>What gives zero together with it.</returns>
    public static FormalSum<Basis, Element> Invert(FormalSum<Basis, Element> value) =>
        FreeModule<Basis, Element, TRing>.Invert(value);

    /// <summary>The product that multiplies each term of one element by each term of the other.</summary>
    /// <param name="left">The first factor.</param>
    /// <param name="right">The second factor.</param>
    /// <returns>The product.</returns>
    public static FormalSum<Basis, Element> Multiply(FormalSum<Basis, Element> left, FormalSum<Basis, Element> right) =>
        FreeModule<Basis, Element, TRing>.ExtendBilinearly(
            left, right, (first, second) => (TRing.One, TMonoid.Combine(first, second)));
}
