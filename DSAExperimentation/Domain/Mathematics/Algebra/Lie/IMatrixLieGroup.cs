using DSAExperimentation.Domain.Mathematics.Algebra.Rings;

namespace DSAExperimentation.Domain.Mathematics.Algebra.Lie;

// A matrix Lie group's finite classical shadow over a field witness: the matrix size, a basis of its
// Lie algebra as flattened square matrices, and the structure constants c^k_ij with
// [basis_i, basis_j] = sum_k c^k_ij basis_k. The witnesses GL2, SO2, SU2 and Sp2 state their classical
// Lie algebras; the exponential map for nilpotent matrices is the algebraic shadow of the Lie
// correspondence. The abstract smooth Lie group over a manifold remains modeled outside this folder.
/// <summary>A matrix Lie group's Lie algebra basis and structure constants.</summary>
/// <typeparam name="TField">The coefficient field witness.</typeparam>
public interface IMatrixLieGroup<TField>
    where TField : struct, IField<long>
{
    /// <summary>The matrix size n for n by n matrices.</summary>
    static abstract int MatrixSize { get; }

    /// <summary>The flattened basis matrices of the Lie algebra.</summary>
    static abstract long[][] Basis { get; }

    /// <summary>The structure constants indexed [left basis][right basis][result basis].</summary>
    static abstract long[][][] StructureConstants { get; }
}
