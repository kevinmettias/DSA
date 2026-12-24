using DSAExperimentation.Algorithms.Matrices.Factorizations;
using DSAExperimentation.Domain.Mathematics.Algebra.Representations;

namespace DSAExperimentation.Domain.Mathematics.Topology;

// A character of a lattice is a map to the unit circle that turns addition into multiplication, so it is given by a vector k
// with the value exp(i k·x) at the point x, and two such vectors give the same character exactly when they differ by a vector
// whose product with every lattice point is a whole number of turns. Those vectors are themselves a lattice, the dual one,
// and the characters of the lattice are the points of space modulo it. With the lattice's basis as the rows of a matrix, the
// dual basis is 2π times the transpose of its inverse, so the dual of a lattice stretched one way is squeezed that way.
/// <summary>The lattice of the vectors whose product with every point of a lattice is a whole number of turns.</summary>
public static class DualLattice
{
    private const double Tolerance = 1e-9;

    /// <summary>The basis of the dual lattice.</summary>
    /// <param name="basis">The basis of the lattice, one vector a row, as many as the dimension.</param>
    /// <param name="turn">What a whole turn counts as: 2π for a dual in which a character is exp(i k·x), or 1 for whole numbers.</param>
    /// <returns>The dual basis, one vector a row.</returns>
    /// <exception cref="ArgumentException">The basis is not square, or its vectors lie in fewer dimensions.</exception>
    public static double[][] Of(IReadOnlyList<double[]> basis, double turn = 2 * Math.PI)
    {
        ArgumentNullException.ThrowIfNull(basis);
        var dimension = basis.Count;

        if (dimension == 0 || basis.Any(vector => vector.Length != dimension))
        {
            throw new ArgumentException("A basis has one vector for each dimension, each as long.", nameof(basis));
        }

        var factored = LuFactorization.Of(RealMatrix.Tabulate(dimension, dimension, (row, column) => basis[row][column]));

        if (factored.IsSingular)
        {
            throw new ArgumentException("The vectors of a basis span every dimension.", nameof(basis));
        }

        // The dual basis solves B Dᵀ = turn·I, so each dual vector is a column of the solution.
        var solution = RealMatrix.Solve(factored, RealMatrix.Tabulate(dimension, dimension, (row, column) => row == column ? turn : 0));

        return [.. Enumerable.Range(0, dimension).Select(dual => Enumerable.Range(0, dimension).Select(axis => solution[axis, dual]).ToArray())];
    }

    /// <summary>Whether a vector is a point of the dual lattice: its product with every lattice point is a whole turn.</summary>
    /// <param name="basis">The basis of the lattice, one vector a row.</param>
    /// <param name="vector">The vector to test.</param>
    /// <param name="turn">What a whole turn counts as, as in <see cref="Of"/>.</param>
    /// <returns>True when the character that the vector gives is 1 at every point of the lattice.</returns>
    public static bool Contains(IReadOnlyList<double[]> basis, IReadOnlyList<double> vector, double turn = 2 * Math.PI)
    {
        ArgumentNullException.ThrowIfNull(basis);
        ArgumentNullException.ThrowIfNull(vector);

        if (basis.Any(step => step.Length != vector.Count))
        {
            throw new ArgumentException("The vector must have a coordinate for each dimension.", nameof(vector));
        }

        return basis.Select(step => step.Zip(vector, (own, other) => own * other).Sum() / turn)
            .All(turns => Math.Abs(turns - Math.Round(turns)) <= Tolerance);
    }
}
