using DSAExperimentation.Operations.Semirings.Rings;
using DSAExperimentation.Relations.Graphs;
using DSAExperimentation.Transformations.LinearMaps;
using DSAExperimentation.Transformations.LinearMaps.Elimination;
using DSAExperimentation.Values.Numbers.Fractions;

namespace DSAExperimentation.Tests.Transformations.LinearMaps;

public sealed class CommutingEquationsTests
{
    // Every solution commutes when it is multiplied out, and there are as many as theory says: a matrix whose eigenvalues
    // all differ commutes only with its own polynomials (3 of them), the identity with everything, and one with an
    // eigenvalue twice with a block of 2 by 2 and one of 1.
    [Theory]
    [InlineData(new[] { 0, 1, 0, 0, 0, 1, 6, -11, 6 }, 3)]
    [InlineData(new[] { 1, 0, 0, 0, 1, 0, 0, 0, 1 }, 9)]
    [InlineData(new[] { 2, 0, 0, 0, 2, 0, 0, 0, 5 }, 5)]
    public void Solutions_AreTheMatricesThatCommute(int[] entries, int dimension)
    {
        var matrix = Rows(entries, 3);
        var solutions = Solutions(matrix, matrix);

        Assert.Equal(dimension, solutions.Count);
        Assert.All(solutions, solution => Assert.Equal(Product(Chunks(solution, 3), matrix), Product(matrix, Chunks(solution, 3))));
    }

    // Between spaces of 2 and 3 dimensions: X is 3 by 2, and the eigenvalue 2 that the two operators share leaves one map.
    [Fact]
    public void Solutions_BetweenDifferentSpaces_CarryOneOperatorToTheOther()
    {
        var (source, target) = (Rows([2, 1, 0, 3], 2), Rows([2, 0, 0, 1, 4, 0, 0, 1, 5], 3));
        var solution = Assert.Single(Solutions(source, target));
        var map = Chunks(solution, 2);

        Assert.Equal(3, map.Length);
        Assert.Equal(Product(map, source), Product(target, map));
    }

    [Fact]
    public void Solutions_WithoutACommonEigenvalue_AreOnlyZero() =>
        Assert.Empty(Solutions(Rows([1, 0, 0, 2], 2), Rows([3, 1, 0, 4], 2)));

    private static List<Rational[]> Solutions(Rational[][] source, Rational[][] target) =>
        FieldElimination<Rational, Rational>.NullSpace(
            WrittenWeights.AsRows<Rational, CommutingEquations<Rational, Rational>>(new(source, target)), source.Length * target.Length);

    private static Rational[][] Product(Rational[][] left, Rational[][] right) =>
        MatrixProduct.Of<RingSemiring<Rational, Rational>, Rational>(left, right);

    private static Rational[][] Rows(int[] entries, int columns) => Chunks([.. entries.Select(entry => new Rational(entry, 1))], columns);

    private static Rational[][] Chunks(Rational[] entries, int columns) => [.. entries.Chunk(columns)];
}
