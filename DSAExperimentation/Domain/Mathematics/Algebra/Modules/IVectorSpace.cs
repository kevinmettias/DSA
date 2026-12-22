namespace DSAExperimentation.Domain.Mathematics.Algebra.Modules;

// A vector space is a module whose scalar ring is a field: every scalar-action law IModule states
// holds, and the scalar witness additionally satisfies IField. It adds only that refinement law and
// no member; a structure that needs only a ring of scalars asks for IModule.
/// <summary>A module over a field rather than a general ring.</summary>
/// <typeparam name="Element">The vector's element type.</typeparam>
/// <typeparam name="Scalar">The field's value type.</typeparam>
public interface IVectorSpace<Element, Scalar> : IModule<Element, Scalar>;
