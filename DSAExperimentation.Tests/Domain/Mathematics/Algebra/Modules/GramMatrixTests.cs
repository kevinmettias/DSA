using DSAExperimentation.Domain.Mathematics.Algebra.Modules;

namespace DSAExperimentation.Tests.Domain.Mathematics.Algebra.Modules;

// The hexagonal lattice, whose basis vectors have length root 2 and stand 120 degrees apart.
public sealed partial class GramMatrixTests
{
    private static readonly long[,] Hexagonal = { { 2, -1 }, { -1, 2 } };

    [Fact]
    public void Product_TwoVectors_IsTheirCoordinatesThroughTheMatrix()
    {
        // The basis vectors are (root 2, 0) and (-1/root 2, root 3/root 2), so 3a + b is (5, root 3)/root 2.
        Assert.Equal(14, GramMatrix.Product(Hexagonal, [3, 1], [3, 1]));
        Assert.Equal(-1, GramMatrix.Product(Hexagonal, [3, 1], [0, 1]));
        Assert.Equal(5, GramMatrix.Product(Hexagonal, [1, 0], [3, 1]));
    }

    [Fact]
    public void Of_TheRectangleInAHexagonalLattice_HasSidesInTheRatioOfRootThree()
    {
        Assert.Equal(new long[,] { { 2, 0 }, { 0, 6 } }, GramMatrix.Of(Hexagonal, [[1, 1], [1, -1]]));
        Assert.Equal(Hexagonal, GramMatrix.Of(Hexagonal, [[1, 0], [0, 1]]));
    }
}
