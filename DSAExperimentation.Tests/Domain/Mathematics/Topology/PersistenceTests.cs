using DSAExperimentation.Domain.Mathematics.Algebra.Homology;
using DSAExperimentation.Domain.Mathematics.Topology;
using DSAExperimentation.Tests.Domain.Mathematics.Algebra.Homology.Fixtures;

namespace DSAExperimentation.Tests.Domain.Mathematics.Topology;

// The triangle boundary filtered with vertices at 0, edges at 1,2,3 has barcode dim0
// [0,1), [0,2), [0,∞) and dim1 [3,∞); filling the triangle at 4 replaces the dim1 essential
// interval with [3,4). The filled triangle's greedy Morse matching leaves one critical vertex and
// preserves Betti numbers [1,0,0].
public sealed class PersistenceTests
{
    [Fact]
    public void CircleFiltration_MatchesKnownBarcode()
    {
        var complex = CircleFiltration();
        var intervals = PersistenceEngine.Compute<ModuloTwo>(complex);

        AssertInterval(intervals, 0, 0, 1);
        AssertInterval(intervals, 0, 0, 2);
        AssertEssential(intervals, 0, 0);
        AssertEssential(intervals, 1, 3);
    }

    [Fact]
    public void FilledTriangle_KillsTheOneCycleAtFour()
    {
        var complex = CircleFiltration();
        var face = complex.AddCell(
            2,
            4,
            (3, 1),
            (4, 1),
            (5, 1));
        var intervals = PersistenceEngine.Compute<ModuloTwo>(complex);

        Assert.DoesNotContain(intervals, interval => interval.Dimension == 1 && interval.Death is null);
        AssertInterval(intervals, 1, 3, 4);
        Assert.Equal(6, face);
    }

    [Fact]
    public void DiscreteMorse_CollapsesFilledTriangleToCriticalVertex()
    {
        var disk = FiniteSimplicialComplex.FromMaximalFaces([[0, 1, 2]]);
        var matching = DiscreteMorse.GreedyMatching(disk);
        var critical = DiscreteMorse.CriticalCells(disk, matching);

        Assert.Single(critical);
        Assert.Single(disk.Faces[critical[0]]);
        Assert.True(DiscreteMorse.IsAcyclic(disk, matching));
        Assert.Equal([1, 0, 0], SimplicialHomology.BettiNumbers<ModuloTwo>(disk));
    }

    private static FilteredComplex CircleFiltration()
    {
        var complex = new FilteredComplex();
        var v0 = complex.AddCell(0, 0);
        var v1 = complex.AddCell(0, 0);
        var v2 = complex.AddCell(0, 0);
        complex.AddCell(1, 1, (v0, 1), (v1, 1));
        complex.AddCell(1, 2, (v1, 1), (v2, 1));
        complex.AddCell(1, 3, (v2, 1), (v0, 1));
        return complex;
    }

    private static void AssertInterval(IReadOnlyList<PersistenceInterval> intervals, int dimension, double birth, double death)
    {
        Assert.Contains(intervals, interval =>
            interval.Dimension == dimension
            && Math.Abs(interval.Birth - birth) < 1e-9
            && interval.Death is not null
            && Math.Abs(interval.Death.Value - death) < 1e-9);
    }

    private static void AssertEssential(IReadOnlyList<PersistenceInterval> intervals, int dimension, double birth)
    {
        Assert.Contains(intervals, interval =>
            interval.Dimension == dimension
            && Math.Abs(interval.Birth - birth) < 1e-9
            && interval.Death is null);
    }

    // An edge from a point to itself has the boundary p − p = 0, so it closes a loop and joins nothing.
    [Fact]
    public void Loops_AtOnePointHaveNoBoundary()
    {
        var circle = new FilteredComplex();
        circle.AddCell(0, 0);
        circle.AddCell(1, 1, (0, 1), (0, -1));

        Assert.Equal(
            [new PersistenceInterval(0, 0, null), new PersistenceInterval(1, 1, null)],
            PersistenceEngine.Compute<ModuloThree>(circle));

        circle.AddCell(1, 2, (0, 1), (0, -1));
        Assert.Equal(
            [new PersistenceInterval(0, 0, null), new PersistenceInterval(1, 1, null), new PersistenceInterval(1, 2, null)],
            PersistenceEngine.Compute<ModuloThree>(circle));
    }

    // A matching without closed paths leaves at least as many cells of each dimension as there is homology in it.
    [Fact]
    public void DiscreteMorse_KeepsTheInequalitiesOfMorse()
    {
        int[][] projectivePlane =
            [[0, 1, 2], [0, 2, 3], [0, 3, 4], [0, 4, 5], [0, 1, 5], [1, 2, 4], [2, 4, 5], [2, 3, 5], [1, 3, 5], [1, 3, 4]];
        FiniteSimplicialComplex[] complexes =
        [
            FiniteSimplicialComplex.FromMaximalFaces([[0, 1], [1, 2], [0, 2]]),
            FiniteSimplicialComplex.FromMaximalFaces([[0, 1, 2], [0, 1, 3], [0, 2, 3], [1, 2, 3]]),
            FiniteSimplicialComplex.FromMaximalFaces(projectivePlane),
        ];

        foreach (var complex in complexes)
        {
            var matching = DiscreteMorse.GreedyMatching(complex);
            var critical = DiscreteMorse.CriticalCells(complex, matching);
            var betti = SimplicialHomology.BettiNumbers<ModuloTwo>(complex);
            var counts = betti.Select((_, dimension) => critical.Count(cell => complex.Faces[cell].Length == dimension + 1)).ToArray();

            Assert.True(DiscreteMorse.IsAcyclic(complex, matching));
            Assert.All(counts.Zip(betti), pair => Assert.True(pair.First >= pair.Second));
            Assert.Equal(
                betti.Select((count, dimension) => dimension % 2 == 0 ? count : -count).Sum(),
                counts.Select((count, dimension) => dimension % 2 == 0 ? count : -count).Sum());
        }

        Assert.Equal(2, DiscreteMorse.CriticalCells(complexes[0], DiscreteMorse.GreedyMatching(complexes[0])).Count);
    }
}
