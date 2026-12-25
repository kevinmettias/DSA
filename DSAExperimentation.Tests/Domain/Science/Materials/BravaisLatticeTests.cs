using DSAExperimentation.Domain.Science.Materials;
using DSAExperimentation.Relations.Spaces.LatticeBases;

namespace DSAExperimentation.Tests.Domain.Science.Materials;

// Bravais's theorem checked rather than quoted: the lattices are built from cells of general shape and
// their symmetries counted by search. Each of the fourteen has the whole symmetry of its system, no two of
// one system are the same, and each of the other fourteen pairs of cell and centering is one of those
// already listed in another cell, or is less symmetric than its cell.
public sealed partial class BravaisLatticeTests
{
    [Fact]
    public void All_ThePearsonSymbols_AreTheFourteen() =>
        Assert.Equal("aP mP mS oP oS oI oF tP tI hR hP cP cI cF", string.Join(' ', BravaisLattice.All));

    [Fact]
    public void PointSymmetries_EachLattice_AreThoseASearchCounts() =>
        Assert.All(BravaisLattice.All, lattice => Assert.Equal(lattice.PointSymmetries, LatticeIsometries.SymmetryCount(Generic(lattice.System, lattice.Centering))));

    [Fact]
    public void PointsPerCell_EachCentering_IsTheCellsVolumeOverTheLattices()
    {
        foreach (var lattice in BravaisLattice.All)
        {
            var edges = LatticeCell.PrimitiveEdges(lattice.Centering);
            var volume = DSAExperimentation.Transitions.Machines.Reductions.CountingComplexity.Determinant(edges);

            Assert.Equal(8, lattice.PointsPerCell * Math.Abs(volume));
        }
    }

    [Fact]
    public void Metric_ACubicCellsLattices_HaveSixEightAndTwelveNeighbors()
    {
        Assert.Equal((6, 400), Neighbors(LatticeCentering.Primitive));
        Assert.Equal((8, 300), Neighbors(LatticeCentering.BodyCentered));
        Assert.Equal((12, 200), Neighbors(LatticeCentering.FaceCentered));

        static (int Count, long FourfoldSquare) Neighbors(LatticeCentering centering)
        {
            var gram = LatticeCell.FourfoldMetric(LatticeCell.Metric(LatticeSystem.Cubic, 100), centering);
            var square = Enumerable.Range(1, 400).First(length => ShortVectors.OfSquaredLength(gram, length).Count > 0);

            return (ShortVectors.OfSquaredLength(gram, square).Count, square);
        }
    }

    [Fact]
    public void FourfoldMetric_ATetragonalCellTurned_IsAListedLattice()
    {
        // Turned by 45 degrees about the square's axis, a base of twice the area holds the same points.
        var based = LatticeCell.FourfoldMetric(LatticeCell.Metric(LatticeSystem.Tetragonal, 20, 34), LatticeCentering.BaseCentered);
        var primitive = LatticeCell.FourfoldMetric(LatticeCell.Metric(LatticeSystem.Tetragonal, 10, 34), LatticeCentering.Primitive);
        Assert.Equal(16, LatticeIsometries.Between(based, primitive).Count());

        var faced = LatticeCell.FourfoldMetric(LatticeCell.Metric(LatticeSystem.Tetragonal, 20, 34), LatticeCentering.FaceCentered);
        var bodied = LatticeCell.FourfoldMetric(LatticeCell.Metric(LatticeSystem.Tetragonal, 10, 34), LatticeCentering.BodyCentered);
        Assert.Equal(16, LatticeIsometries.Between(faced, bodied).Count());
        Assert.Empty(LatticeIsometries.Between(faced, primitive));
    }

    [Fact]
    public void FourfoldMetric_AMonoclinicCellCenteredInItsBodyOrFaces_IsTheBaseCenteredLattice()
    {
        const long A = 104, B = 143, C = 200, AByC = 24;
        var cell = LatticeCell.Metric(LatticeSystem.Monoclinic, A, B, C, AByC);

        // The edges a + c, b and c have the body's center on their base.
        var sheared = LatticeCell.Metric(LatticeSystem.Monoclinic, A + AByC + AByC + C, B, C, AByC + C);
        var bodied = LatticeCell.FourfoldMetric(cell, LatticeCentering.BodyCentered);
        Assert.Equal(4, LatticeIsometries.Between(bodied, LatticeCell.FourfoldMetric(sheared, LatticeCentering.BaseCentered)).Count());

        // So have a, b and the half of a + c, which the faces' centers make an edge.
        var halved = LatticeCell.Metric(LatticeSystem.Monoclinic, A, B, (A + AByC + AByC + C) / 4, (A + AByC) / 2);
        var faced = LatticeCell.FourfoldMetric(cell, LatticeCentering.FaceCentered);
        Assert.Equal(4, LatticeIsometries.Between(faced, LatticeCell.FourfoldMetric(halved, LatticeCentering.BaseCentered)).Count());
        Assert.Empty(LatticeIsometries.Between(faced, bodied));
    }

    [Theory]
    [InlineData(LatticeSystem.Cubic, LatticeCentering.BaseCentered, 16)]
    [InlineData(LatticeSystem.Hexagonal, LatticeCentering.BaseCentered, 8)]
    [InlineData(LatticeSystem.Hexagonal, LatticeCentering.BodyCentered, 8)]
    [InlineData(LatticeSystem.Hexagonal, LatticeCentering.FaceCentered, 8)]
    [InlineData(LatticeSystem.Rhombohedral, LatticeCentering.BaseCentered, 4)]
    public void FourfoldMetric_ACenteringTheCellCannotCarry_LosesItsSymmetry(LatticeSystem system, LatticeCentering centering, int symmetries)
    {
        Assert.DoesNotContain(new BravaisLattice(system, centering), BravaisLattice.All);
        Assert.Equal(symmetries, LatticeIsometries.SymmetryCount(Generic(system, centering)));
    }

    // One lattice has these systems' symmetry, so what keeps the symmetry is that lattice.
    [Theory]
    [InlineData(LatticeSystem.Triclinic, LatticeCentering.BaseCentered)]
    [InlineData(LatticeSystem.Triclinic, LatticeCentering.BodyCentered)]
    [InlineData(LatticeSystem.Triclinic, LatticeCentering.FaceCentered)]
    [InlineData(LatticeSystem.Rhombohedral, LatticeCentering.BodyCentered)]
    [InlineData(LatticeSystem.Rhombohedral, LatticeCentering.FaceCentered)]
    public void FourfoldMetric_ACenteringThatKeepsAllSymmetry_IsTheSystemsOneLattice(LatticeSystem system, LatticeCentering centering)
    {
        var only = Assert.Single(BravaisLattice.All, lattice => lattice.System == system);
        Assert.Equal(only.PointSymmetries, LatticeIsometries.SymmetryCount(Generic(system, centering)));
    }

    [Fact]
    public void Metric_WrongNumbers_Throws()
    {
        Assert.Throws<ArgumentOutOfRangeException>(() => LatticeCell.Metric(LatticeSystem.Cubic, 1, 2));
        Assert.Throws<ArgumentException>(() => LatticeCell.Metric(LatticeSystem.Hexagonal, 5, 2));
    }

    // Cells with no chance equality among their edges and angles.
    private static long[,] Generic(LatticeSystem system, LatticeCentering centering) => LatticeCell.FourfoldMetric(
        system switch
        {
            LatticeSystem.Triclinic => LatticeCell.Metric(system, 101, 143, 197, 17, 23, 31),
            LatticeSystem.Monoclinic => LatticeCell.Metric(system, 101, 143, 197, 23),
            LatticeSystem.Orthorhombic => LatticeCell.Metric(system, 101, 143, 197),
            LatticeSystem.Tetragonal => LatticeCell.Metric(system, 101, 143),
            LatticeSystem.Rhombohedral => LatticeCell.Metric(system, 101, 23),
            LatticeSystem.Hexagonal => LatticeCell.Metric(system, 102, 143),
            _ => LatticeCell.Metric(system, 101),
        },
        centering);
}
