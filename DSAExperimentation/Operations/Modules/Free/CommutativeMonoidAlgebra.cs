using DSAExperimentation.Operations.Monoids;
using DSAExperimentation.Operations.Semirings.Rings;

namespace DSAExperimentation.Operations.Modules.Free;

// MonoidAlgebra over a monoid that commutes. The products then commute as well, and that is all this type adds: it may stand
// where a commutative ring is asked for, as the coefficients of another MonoidAlgebra have to be.
/// <summary>The commutative ring of finite sums of elements of a commutative monoid.</summary>
/// <typeparam name="Basis">The elements of the monoid.</typeparam>
/// <typeparam name="Element">The coefficients.</typeparam>
/// <typeparam name="TMonoid">The commutative monoid.</typeparam>
/// <typeparam name="TRing">The ring of the coefficients.</typeparam>
public readonly struct CommutativeMonoidAlgebra<Basis, Element, TMonoid, TRing> : ICommutativeRing<FormalSum<Basis, Element>>
    where Basis : notnull
    where TMonoid : struct, ICommutativeMonoid<Basis>
    where TRing : struct, ICommutativeRing<Element>
{
    /// <summary>The sum without terms.</summary>
    public static FormalSum<Basis, Element> Identity => MonoidAlgebra<Basis, Element, TMonoid, TRing>.Identity;

    /// <summary>The monoid's identity, taken once.</summary>
    public static FormalSum<Basis, Element> One => MonoidAlgebra<Basis, Element, TMonoid, TRing>.One;

    /// <summary>The sum of two elements.</summary>
    /// <param name="left">The first element.</param>
    /// <param name="right">The second element.</param>
    /// <returns>Their sum.</returns>
    public static FormalSum<Basis, Element> Combine(FormalSum<Basis, Element> left, FormalSum<Basis, Element> right) =>
        MonoidAlgebra<Basis, Element, TMonoid, TRing>.Combine(left, right);

    /// <summary>The element with every coefficient negated.</summary>
    /// <param name="value">The element.</param>
    /// <returns>What gives zero together with it.</returns>
    public static FormalSum<Basis, Element> Invert(FormalSum<Basis, Element> value) =>
        MonoidAlgebra<Basis, Element, TMonoid, TRing>.Invert(value);

    /// <summary>The product, in either order.</summary>
    /// <param name="left">One factor.</param>
    /// <param name="right">The other factor.</param>
    /// <returns>The product.</returns>
    public static FormalSum<Basis, Element> Multiply(FormalSum<Basis, Element> left, FormalSum<Basis, Element> right) =>
        MonoidAlgebra<Basis, Element, TMonoid, TRing>.Multiply(left, right);
}
