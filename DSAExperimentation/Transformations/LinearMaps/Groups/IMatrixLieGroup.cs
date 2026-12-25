using DSAExperimentation.Operations.Semirings.Rings.Fields;

namespace DSAExperimentation.Transformations.LinearMaps.Groups;

// A group of invertible matrices cut out by equations, and its Lie algebra: the matrices X for which I + tX satisfies the
// equations to first order in t. The two are tied by the exponential, which takes the algebra into the group; over any
// field that can be computed for the nilpotent elements, whose series ends. The structure constants follow from the
// basis (FiniteLieAlgebra.Spanned), so a group does not state them. The smooth group over a manifold is ILieGroup.
/// <summary>A group of matrices and a basis of its Lie algebra.</summary>
/// <typeparam name="TElement">The entries.</typeparam>
/// <typeparam name="TField">Their field.</typeparam>
public interface IMatrixLieGroup<TElement, TField>
    where TField : struct, IField<TElement>
{
    /// <summary>The number of rows of the matrices.</summary>
    static abstract int MatrixSize { get; }

    /// <summary>The basis matrices of the Lie algebra, each held row after row.</summary>
    static abstract TElement[][] Basis { get; }

    /// <summary>Decides whether a matrix belongs to the group.</summary>
    /// <param name="matrix">A square matrix of the group's size, held row after row.</param>
    /// <returns>True for a member.</returns>
    static abstract bool Contains(TElement[] matrix);
}

/// <summary>A number of rows as a type, so that matrices of different sizes have different types.</summary>
public interface IMatrixSize
{
    /// <summary>The number of rows, at least 1.</summary>
    static abstract int Size { get; }
}
