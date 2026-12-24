using DSAExperimentation.Algorithms.Geometry;
using DSAExperimentation.Domain.Mathematics.Algebra.Modules;

namespace DSAExperimentation.Tests.Algorithms.Geometry;

// Lattices whose shortest vectors and symmetries are published (Conway and Sloane, "Sphere Packings,
// Lattices and Groups"): the square and cubic ones, the hexagonal A2, D4 and E8, whose 240 shortest
// vectors are the most any lattice in eight dimensions has.
public sealed partial class LatticeIsometriesTests
{
    [Theory]
    [InlineData(1, 2)]
    [InlineData(2, 8)]
    [InlineData(3, 48)]
    [InlineData(4, 384)]
    public void SymmetryCount_AGrid_IsTheHyperoctahedralGroups(int dimensions, int count) =>
        Assert.Equal(count, LatticeIsometries.SymmetryCount(Cartan(dimensions, 1, [])));

    [Fact]
    public void SymmetryCount_RootLattices_ArePublished()
    {
        Assert.Equal(12, LatticeIsometries.SymmetryCount(Cartan(2, 2, [(0, 1)])));
        Assert.Equal(48, LatticeIsometries.SymmetryCount(Cartan(3, 2, [(0, 1), (1, 2)])));
        Assert.Equal(240, LatticeIsometries.SymmetryCount(Cartan(4, 2, [(0, 1), (1, 2), (2, 3)])));
        Assert.Equal(1152, LatticeIsometries.SymmetryCount(Cartan(4, 2, [(0, 1), (0, 2), (0, 3)])));
    }

    [Fact]
    public void Between_AnotherBasisOfOneLattice_FindsTheTurn()
    {
        // The hexagonal lattice with its edges at 120 degrees and at 60.
        var wide = new long[,] { { 2, -1 }, { -1, 2 } };
        var narrow = new long[,] { { 2, 1 }, { 1, 2 } };
        var maps = LatticeIsometries.Between(wide, narrow).ToList();

        Assert.Equal(12, maps.Count);
        Assert.All(maps, map => Assert.Equal(-1, GramMatrix.Product(narrow, map[0], map[1])));
    }

    [Fact]
    public void Between_LatticesThatDiffer_FindsNothing()
    {
        Assert.Empty(LatticeIsometries.Between(new long[,] { { 1, 0 }, { 0, 1 } }, new long[,] { { 2, 1 }, { 1, 2 } }));

        // The grid of side two lies in the grid of side one, and is not it.
        Assert.Empty(LatticeIsometries.Between(new long[,] { { 4, 0 }, { 0, 4 } }, new long[,] { { 1, 0 }, { 0, 1 } }));
    }

    [Fact]
    public void OfSquaredLength_E8_HasItsTwoHundredAndFortyRoots()
    {
        var gram = Cartan(8, 2, [(0, 1), (1, 2), (2, 3), (3, 4), (4, 5), (5, 6), (2, 7)]);

        Assert.Single(ShortVectors.OfSquaredLength(gram, 0));
        Assert.Empty(ShortVectors.OfSquaredLength(gram, 1));
        Assert.Equal(240, ShortVectors.OfSquaredLength(gram, 2).Count);
        Assert.Equal(2160, ShortVectors.OfSquaredLength(gram, 4).Count);
    }

    [Fact]
    public void OfSquaredLength_ACube_CountsSumsOfThreeSquares()
    {
        var cube = Cartan(3, 1, []);

        for (var length = 0; length <= 30; length++)
        {
            var expected = (from x in Enumerable.Range(-5, 11)
                            from y in Enumerable.Range(-5, 11)
                            from z in Enumerable.Range(-5, 11)
                            where (x * x) + (y * y) + (z * z) == length
                            select 1).Count();
            Assert.Equal(expected, ShortVectors.OfSquaredLength(cube, length).Count);
        }
    }

    [Fact]
    public void OfSquaredLength_AMatrixOfNoBasis_Throws()
    {
        Assert.Throws<ArgumentException>(() => ShortVectors.OfSquaredLength(new long[,] { { 1, 1 }, { 1, 1 } }, 1));
        Assert.Throws<ArgumentException>(() => ShortVectors.OfSquaredLength(new long[,] { { 1, 0 } }, 1));
    }

    // Vectors of one squared length, square to one another but for the joined pairs, whose product is -1.
    private static long[,] Cartan(int dimensions, long squaredLength, (int One, int Other)[] joined)
    {
        var gram = new long[dimensions, dimensions];

        for (var index = 0; index < dimensions; index++)
        {
            gram[index, index] = squaredLength;
        }

        foreach (var (one, other) in joined)
        {
            (gram[one, other], gram[other, one]) = (-1, -1);
        }

        return gram;
    }
}
