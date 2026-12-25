using DSAExperimentation.Domain.Mathematics.Algebra.Deformations;
using DSAExperimentation.Operations.Semirings.Rings.Fields;
using DSAExperimentation.Operations.Semirings.Rings.Residues;
using DSAExperimentation.Tests.Domain.Mathematics.Algebra.Homology.Fixtures;
using DSAExperimentation.Values.Numbers.Fractions;

namespace DSAExperimentation.Tests.Domain.Mathematics.Algebra.Deformations;

public sealed class HochschildTests
{
    // The published dimensions for k[x]/(xᴺ): N in degree 0, and N − 1 in every other degree, or N there too when the
    // characteristic divides N.
    [Fact]
    public void TruncatedPolynomials_HaveTheirPublishedCohomology()
    {
        Assert.Equal([2, 1, 1, 1], Dimensions<long, PrimeField<ModuloSeven>>(TruncatedPolynomials<long, PrimeField<ModuloSeven>>.Product(2), 3));
        Assert.Equal([2, 2, 2, 2], Dimensions<long, PrimeField<ModuloTwo>>(TruncatedPolynomials<long, PrimeField<ModuloTwo>>.Product(2), 3));
        Assert.Equal([3, 2, 2], Dimensions<long, PrimeField<ModuloSeven>>(TruncatedPolynomials<long, PrimeField<ModuloSeven>>.Product(3), 2));
        Assert.Equal([3, 3, 3], Dimensions<long, PrimeField<ModuloThree>>(TruncatedPolynomials<long, PrimeField<ModuloThree>>.Product(3), 2));
        Assert.Equal([2, 1, 1], Dimensions<Rational, Rational>(TruncatedPolynomials<Rational, Rational>.Product(2), 2));
    }

    // All matrices, two copies of the field and the triangular matrices only have their centers, so none can be deformed.
    [Fact]
    public void RigidAlgebras_HaveNoCohomologyAboveDegreeZero()
    {
        var matrices = OfMatrixUnits([(0, 0), (0, 1), (1, 0), (1, 1)]);

        Assert.Equal([1, 0, 0], Dimensions<long, PrimeField<ModuloThree>>(matrices, 2));
        Assert.Equal([2, 0, 0, 0], Dimensions<long, PrimeField<ModuloThree>>(OfMatrixUnits([(0, 0), (1, 1)]), 3));
        Assert.Equal([1, 0, 0], Dimensions<long, PrimeField<ModuloThree>>(OfMatrixUnits([(0, 0), (0, 1), (1, 1)]), 2));
        Assert.Equal(0, HochschildCohomology<long, PrimeField<ModuloThree>>.FirstOrderDeformationDimension(matrices));
        Assert.Equal(1, HochschildCohomology<long, PrimeField<ModuloThree>>.FirstOrderDeformationDimension(
            TruncatedPolynomials<long, PrimeField<ModuloThree>>.Product(2)));
    }

    [Fact]
    public void Differential_AppliedTwiceIsZero()
    {
        var random = new Random(31);
        var product = OfMatrixUnits([(0, 0), (0, 1), (1, 1)]);

        for (var degree = 0; degree <= 2; degree++)
        {
            long[] cochain = [.. Enumerable.Range(0, (int)Math.Pow(3, degree + 1)).Select(_ => (long)random.Next(3))];
            var once = HochschildCohomology<long, PrimeField<ModuloThree>>.Differential(product, cochain, degree);

            Assert.All(HochschildCohomology<long, PrimeField<ModuloThree>>.Differential(product, once, degree + 1), entry => Assert.Equal(0, entry));
        }
    }

    // For all 256 changes of the dual numbers over F_2: associative exactly when the equation holds, and associative up to t²
    // exactly when the part with one factor t is.
    [Fact]
    public void MaurerCartan_DecidesWhichChangesStayAssociative()
    {
        var product = TruncatedPolynomials<long, PrimeField<ModuloTwo>>.Product(2);
        var solutions = 0;

        for (var bits = 0; bits < 256; bits++)
        {
            var change = Table(2, index => (bits >> index) & 1);
            var sum = Table(2, index => product[index / 4][index / 2 % 2][index % 2] + ((bits >> index) & 1));
            var isAssociative = IsAssociative([sum], 2, 1);

            Assert.Equal(isAssociative, HochschildCohomology<long, PrimeField<ModuloTwo>>.SolvesMaurerCartan(product, change));
            Assert.Equal(IsAssociative([product, change], 2, 2), HochschildCohomology<long, PrimeField<ModuloTwo>>.IsFirstOrderDeformation(product, change));
            solutions += isAssociative ? 1 : 0;
        }

        Assert.True(solutions is > 1 and < 256);
    }

    // x² = t is a deformation of x² = 0 to all orders. With all products of x and y zero, x·x = t·y with y·x = t·x cannot be
    // continued: (x·x)·x = t²·x is not x·(x·x) = 0, and no term with t² makes up for it.
    [Fact]
    public void Extend_ContinuesADeformationUnlessThereIsAnObstruction()
    {
        var dual = TruncatedPolynomials<long, PrimeField<ModuloThree>>.Product(2);
        var rootOfT = Table(2, index => index == 6 ? 1 : 0);
        long[][][] flat = [[[1, 0, 0], [0, 1, 0], [0, 0, 1]], [[0, 1, 0], [0, 0, 0], [0, 0, 0]], [[0, 0, 1], [0, 0, 0], [0, 0, 0]]];
        long[][][] obstructed = [[[0, 0, 0], [0, 0, 0], [0, 0, 0]], [[0, 0, 0], [0, 0, 1], [0, 0, 0]], [[0, 0, 0], [0, 1, 0], [0, 0, 0]]];

        var second = HochschildCohomology<long, PrimeField<ModuloThree>>.Extend(dual, rootOfT);
        Assert.NotNull(second);
        Assert.True(IsAssociative([dual, rootOfT, second], 3, 3));
        Assert.Null(HochschildCohomology<long, PrimeField<ModuloThree>>.Extend(flat, obstructed));
        Assert.Throws<ArgumentException>(() => HochschildCohomology<long, PrimeField<ModuloThree>>.Extend(dual, Table(2, index => index == 7 ? 0 : 1)));
    }

    // Every first-order deformation over F_3 of the polynomials up to x³ that can be continued is, up to t³.
    [Fact]
    public void Extend_GivesProductsThatAreAssociativeOneOrderFurther()
    {
        var product = TruncatedPolynomials<long, PrimeField<ModuloThree>>.Product(3);
        var random = new Random(5);
        var continued = 0;

        for (var trial = 0; trial < 20; trial++)
        {
            // A change of basis by 1 + t·g, and the deformation x³ = t·(a + bx + cx²).
            long[] map = [.. Enumerable.Range(0, 9).Select(_ => (long)random.Next(3))];
            var change = Chunked(HochschildCohomology<long, PrimeField<ModuloThree>>.Differential(product, map, 1), 3);
            var value = Enumerable.Range(0, 3).Select(_ => (long)random.Next(3)).ToArray();
            for (var target = 0; target < 3; target++)
            {
                change[1][2][target] = (change[1][2][target] + value[target]) % 3;
                change[2][1][target] = (change[2][1][target] + value[target]) % 3;
                change[2][2][target] = (change[2][2][target] + (target > 0 ? value[target - 1] : 0)) % 3;
            }

            Assert.True(IsAssociative([product, change], 3, 2));
            if (HochschildCohomology<long, PrimeField<ModuloThree>>.Extend(product, change) is { } second)
            {
                continued++;
                Assert.True(IsAssociative([product, change, second], 3, 3));
            }
        }

        Assert.Equal(20, continued);
    }

    [Fact]
    public void Cohomology_RefusesATableThatIsNotAssociative() =>
        Assert.Throws<ArgumentException>(() => HochschildCohomology<long, PrimeField<ModuloThree>>.Dimension(Table(2, index => index is 3 or 4 ? 1 : 0), 1));

    private static int[] Dimensions<TElement, TField>(TElement[][][] product, int highest)
        where TField : struct, IField<TElement> =>
        [.. Enumerable.Range(0, highest + 1).Select(degree => HochschildCohomology<TElement, TField>.Dimension(product, degree))];

    // The product Σ tⁱ·terms[i] on basis elements, compared up to a power of t.
    private static bool IsAssociative(long[][][][] terms, long modulus, int order)
    {
        var size = terms[0].Length;
        var indices = Enumerable.Range(0, size).ToArray();
        return Enumerable.Range(0, order).All(power => indices.All(a => indices.All(b => indices.All(c => indices.All(target =>
            Enumerable.Range(0, power + 1).Where(first => first < terms.Length && power - first < terms.Length).Sum(first => indices.Sum(middle =>
                (terms[first][a][b][middle] * terms[power - first][middle][c][target])
                - (terms[first][b][c][middle] * terms[power - first][a][middle][target]))) % modulus == 0)))));
    }

    private static long[][][] OfMatrixUnits((int Row, int Column)[] units) =>
        [.. units.Select(left => units.Select(right => units.Select(target =>
            left.Column == right.Row && target == (left.Row, right.Column) ? 1L : 0L).ToArray()).ToArray())];

    private static long[][][] Table(int size, Func<int, long> entry) => Chunked([.. Enumerable.Range(0, size * size * size).Select(entry)], size);

    private static long[][][] Chunked(long[] entries, int size) => [.. entries.Chunk(size).Chunk(size)];
}
