using System.Numerics;
using DSAExperimentation.Domain.Mathematics.Algebra.Modules;

namespace DSAExperimentation.Tests.Domain.Mathematics.Algebra.Modules;

public sealed class AbelianInvariantsTests
{
    // Smith's own characterization: the product of the first k factors is the greatest common divisor of all k by k minors.
    [Fact]
    public void InvariantFactors_AreQuotientsOfTheDivisorsOfTheMinors()
    {
        var random = new Random(41);
        var singular = 0;

        for (var trial = 0; trial < 300; trial++)
        {
            var (rows, columns) = (random.Next(1, 5), random.Next(1, 5));
            BigInteger[][] matrix = [.. Enumerable.Range(0, rows).Select(_ =>
                Enumerable.Range(0, columns).Select(_ => (BigInteger)(random.Next(-4, 5) * random.Next(1, 4))).ToArray())];

            // Repeated rows, so that some matrices have less than full rank.
            if (rows > 1 && trial % 3 == 0)
            {
                matrix[1] = [.. matrix[0].Select(entry => 2 * entry)];
                singular++;
            }

            var factors = AbelianInvariants.InvariantFactors(matrix, columns);
            var product = BigInteger.One;

            for (var size = 1; size <= Math.Min(rows, columns); size++)
            {
                var divisor = Subsets(rows, size).SelectMany(own => Subsets(columns, size), (own, other) => Minor(matrix, own, other))
                    .Aggregate(BigInteger.Zero, BigInteger.GreatestCommonDivisor);
                product *= size <= factors.Length ? factors[size - 1] : 0;
                Assert.Equal(divisor, product);
            }

            Assert.All(factors.Zip(factors.Skip(1)), pair => Assert.Equal(0, pair.Second % pair.First));
        }

        Assert.True(singular > 50);
    }

    [Fact]
    public void OfRelations_ReadsOffTheGroup()
    {
        Assert.Equal(new AbelianInvariants(0, [2, 12]), AbelianInvariants.OfRelations([[4, 0], [0, 6]], 2));
        Assert.Equal(new AbelianInvariants(1, []), AbelianInvariants.OfRelations([[2, 3]], 2));
        Assert.Equal(new AbelianInvariants(3, []), AbelianInvariants.OfRelations([], 3));
        Assert.Equal(24, new AbelianInvariants(0, [2, 12]).Order);
        Assert.Null(new AbelianInvariants(1, [2]).Order);
        Assert.Equal("Z + Z/2", new AbelianInvariants(1, [2]).ToString());
        Assert.Throws<ArgumentException>(() => AbelianInvariants.OfRelations([[1, 2, 3]], 2));
    }

    private static BigInteger Minor(BigInteger[][] matrix, int[] rows, int[] columns) => rows.Length == 0
        ? 1
        : Enumerable.Range(0, columns.Length).Aggregate(BigInteger.Zero, (sum, place) => sum
            + ((place % 2 == 0 ? 1 : -1) * matrix[rows[0]][columns[place]] * Minor(matrix, rows[1..], [.. columns.Where((_, other) => other != place)])));

    private static IEnumerable<int[]> Subsets(int count, int size) => Enumerable.Range(0, 1 << count)
        .Where(bits => BitOperations.PopCount((uint)bits) == size)
        .Select(bits => Enumerable.Range(0, count).Where(item => (bits >> item & 1) == 1).ToArray());
}
