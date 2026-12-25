using DSAExperimentation.Domain.Mathematics.Algebra.Homology;
using DSAExperimentation.Domain.Mathematics.Algebra.Modules;
using DSAExperimentation.Operations.Semirings.Rings.Residues;
using DSAExperimentation.Tests.Domain.Mathematics.Algebra.Homology.Fixtures;
using DSAExperimentation.Values.Numbers.Fractions;

namespace DSAExperimentation.Tests.Domain.Mathematics.Algebra.Modules;

public sealed class FieldEliminationTests
{
    // The inverse of the Hilbert matrix of order 4 has whole entries, and its first column is 16, −120, 240, −140.
    [Fact]
    public void Solve_InvertsAHilbertMatrixExactly()
    {
        Rational[][] hilbert =
            [.. Enumerable.Range(1, 4).Select(row => Enumerable.Range(0, 4).Select(column => new Rational(1, row + column)).ToArray())];

        Assert.Equal([16, -120, 240, -140], FieldElimination<Rational, Rational>.Solve(hilbert, [1, 0, 0, 0], 4)!);
        Assert.Equal(new Rational(1, 1), hilbert[0][0]);
    }

    [Fact]
    public void Solve_FindsNoSolutionOfContradictingEquations()
    {
        Rational[][] rows = [[1, 2], [2, 4]];

        Assert.Null(FieldElimination<Rational, Rational>.Solve(rows, [1, 3], 2));
        Assert.Equal([1, 0], FieldElimination<Rational, Rational>.Solve(rows, [1, 2], 2)!);
        Assert.Equal([0, 0, 0], FieldElimination<Rational, Rational>.Solve([], [], 3)!);
    }

    [Fact]
    public void Residues_AgreeWithTheModularSystem()
    {
        var random = new Random(8);
        for (var trial = 0; trial < 60; trial++)
        {
            var (height, width) = (random.Next(1, 6), random.Next(1, 6));
            long[][] rows = [.. Enumerable.Range(0, height).Select(_ => Enumerable.Range(0, width).Select(_ => (long)random.Next(3)).ToArray())];

            Assert.Equal(ModularLinearSystem<ModuloThree>.Rank(rows), FieldElimination<long, PrimeField<ModuloThree>>.Rank(rows));
            Assert.Equal(
                ModularLinearSystem<ModuloThree>.NullSpace(rows), FieldElimination<long, PrimeField<ModuloThree>>.NullSpace(rows, width));
        }
    }

    [Fact]
    public void NullSpace_OfNoEquationsIsEverything()
    {
        Assert.Equal([[1, 0], [0, 1]], FieldElimination<Rational, Rational>.NullSpace([], 2));
        Assert.Equal(0, FieldElimination<Rational, Rational>.Rank([]));
    }
}
