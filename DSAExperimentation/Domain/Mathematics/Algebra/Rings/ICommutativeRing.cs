namespace DSAExperimentation.Domain.Mathematics.Algebra.Rings;

// A ring whose multiplication commutes: Multiply(a, b) = Multiply(b, a). It adds only that law to
// IRing and no member; additive commutativity is already part of the abelian group IRing inherits.
/// <summary>A ring whose multiplication gives the same result in either order.</summary>
/// <typeparam name="Element">The ring's value type.</typeparam>
public interface ICommutativeRing<Element> : IRing<Element>;
