using DSAExperimentation.Operations.Semirings.Rings;

namespace DSAExperimentation.Operations.Modules;

/// <summary>A commutative ring as a module over itself: an element acts by multiplying.</summary>
/// <typeparam name="Element">The elements, which are also the scalars.</typeparam>
/// <typeparam name="TRing">The ring.</typeparam>
public readonly struct RingModule<Element, TRing> : IModule<Element, Element>
    where TRing : struct, ICommutativeRing<Element>
{
    /// <summary>The ring's zero.</summary>
    public static Element Identity => TRing.Identity;

    /// <summary>The sum of two elements.</summary>
    /// <param name="left">The first element.</param>
    /// <param name="right">The second element.</param>
    /// <returns>Their sum.</returns>
    public static Element Combine(Element left, Element right) => TRing.Combine(left, right);

    /// <summary>The negative of an element.</summary>
    /// <param name="value">The element.</param>
    /// <returns>What gives zero together with it.</returns>
    public static Element Invert(Element value) => TRing.Invert(value);

    /// <summary>The product with a scalar.</summary>
    /// <param name="value">The element.</param>
    /// <param name="scalar">The scalar.</param>
    /// <returns>Their product.</returns>
    public static Element Scale(Element value, Element scalar) => TRing.Multiply(scalar, value);
}
