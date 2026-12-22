using DSAExperimentation.Domain.Mathematics.Algebra.Rings;

namespace DSAExperimentation.Domain.Mathematics.Algebra.Lie;

// A Lie algebra over a field witness: a vector space with a bilinear bracket that is alternating
// ([x,x] = 0) and satisfies the Jacobi identity [x,[y,z]] + [y,[z,x]] + [z,[x,y]] = 0. The interface
// states the bracket; the law suite verifies alternating/antisymmetric and Jacobi laws on every basis
// triple for small known algebras such as sl_2 and gl_2. Only finite-dimensional computable shadows are
// represented here; classical matrix Lie groups and Dynkin diagrams sit beside it.
/// <summary>A Lie algebra's bracket over a finite field vector space.</summary>
/// <typeparam name="TField">The coefficient field witness.</typeparam>
/// <typeparam name="TVector">The vector representation.</typeparam>
public interface ILieAlgebra<TField, TVector>
    where TField : struct, IField<long>
    where TVector : notnull
{
    /// <summary>The Lie bracket of two vectors.</summary>
    /// <param name="left">The first vector.</param>
    /// <param name="right">The second vector.</param>
    /// <returns>[left, right].</returns>
    static abstract TVector Bracket(TVector left, TVector right);
}
