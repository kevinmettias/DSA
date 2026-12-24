using DSAExperimentation.Domain.Mathematics.Algebra.Representations;

namespace DSAExperimentation.Domain.Mathematics.Algebra.Lie;

// O(n), the real matrices whose transpose is their inverse: the linear maps that keep lengths and angles. A finite set of
// them is a subgroup when it is not empty and holds the product of any two of its members. The identity and the inverses
// follow, because the powers of a member stay in the set and so must repeat.
/// <summary>The orthogonal group of real matrices, and its finite subgroups.</summary>
public static class OrthogonalGroup
{
    /// <summary>Tells whether a matrix is orthogonal.</summary>
    /// <param name="matrix">The matrix.</param>
    /// <param name="tolerance">How far an entry of the product with the transpose may be from the identity's.</param>
    /// <returns><see langword="true"/> when it is square and its transpose is its inverse.</returns>
    public static bool Contains(double[,] matrix, double tolerance = 1e-9)
    {
        ArgumentNullException.ThrowIfNull(matrix);
        var size = matrix.GetLength(0);

        return size == matrix.GetLength(1)
            && RealMatrix.AreClose(
                RealMatrix.Product(matrix, RealMatrix.Transpose(matrix)),
                RealMatrix.Tabulate(size, size, (row, column) => row == column ? 1 : 0),
                tolerance);
    }

    /// <summary>Tells whether a matrix is a rotation: orthogonal, and keeping left and right apart.</summary>
    /// <param name="matrix">The matrix.</param>
    /// <param name="tolerance">How far an entry of the product with the transpose may be from the identity's.</param>
    /// <returns><see langword="true"/> when it is orthogonal and its determinant is 1 rather than -1.</returns>
    public static bool IsRotation(double[,] matrix, double tolerance = 1e-9) =>
        Contains(matrix, tolerance) && RealMatrix.Determinant(matrix) > 0;

    /// <summary>Tells whether a finite set of matrices is a subgroup of the orthogonal group.</summary>
    /// <param name="elements">The matrices, all of one size.</param>
    /// <param name="tolerance">How far apart the entries of two equal matrices may be.</param>
    /// <returns>
    /// <see langword="true"/> when there is at least one, each is orthogonal, and every product is among them.
    /// </returns>
    public static bool IsFiniteSubgroup(IReadOnlyList<double[,]> elements, double tolerance = 1e-9)
    {
        ArgumentNullException.ThrowIfNull(elements);

        return elements.Count > 0
            && elements.All(element => element.GetLength(0) == elements[0].GetLength(0) && Contains(element, tolerance))
            && elements.All(left => elements.All(right => HoldsProduct(elements, left, right, tolerance)));
    }

    private static bool HoldsProduct(IReadOnlyList<double[,]> elements, double[,] left, double[,] right, double tolerance)
    {
        var product = RealMatrix.Product(left, right);

        return elements.Any(element => RealMatrix.AreClose(element, product, tolerance));
    }
}
