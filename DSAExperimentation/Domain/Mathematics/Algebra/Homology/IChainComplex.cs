namespace DSAExperimentation.Domain.Mathematics.Algebra.Homology;

// A finite chain complex of free modules: for each degree in 0..DegreeCount-1, a module's rank and
// the boundary map from that degree to the one below it. BoundaryAt(0) is the map to the zero module
// and has no rows; for degree n > 0 it has RankAt(n - 1) rows and RankAt(n) columns, entries read in
// the coefficient ring TModule denotes. The defining law is Boundary ∘ Boundary = 0 in that ring;
// the complex contracts sit here and the homology engine over them lives in Algorithms/LinearAlgebra.
/// <summary>A finite chain complex of free modules with boundary maps satisfying the chain law.</summary>
/// <typeparam name="TModule">The coefficient module's ring/modulus witness type.</typeparam>
public interface IChainComplex<TModule>
{
    /// <summary>How many nonzero-degree chain modules the complex has, degrees 0 to DegreeCount - 1.</summary>
    int DegreeCount { get; }

    /// <summary>The number of generators of the chain module at a degree.</summary>
    /// <param name="degree">The degree, from 0 below <see cref="DegreeCount"/>.</param>
    /// <returns>The free module's rank at that degree.</returns>
    int RankAt(int degree);

    /// <summary>
    /// The boundary map from a degree to the degree below it, as rows by columns entries in the
    /// coefficient ring. Degree 0's map has no rows.
    /// </summary>
    /// <param name="degree">The degree, from 0 below <see cref="DegreeCount"/>.</param>
    /// <returns>The rows of the boundary matrix at <paramref name="degree"/>.</returns>
    long[][] BoundaryAt(int degree);
}
