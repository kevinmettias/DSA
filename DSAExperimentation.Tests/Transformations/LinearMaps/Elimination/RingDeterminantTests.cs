using DSAExperimentation.Operations.Semirings.Rings;
using DSAExperimentation.Operations.Semirings.Rings.Residues;
using DSAExperimentation.Tests.Transformations.LinearMaps.ChainComplexes.Fixtures;
using DSAExperimentation.Transformations.LinearMaps.Elimination;
using DSAExperimentation.Values.Numbers.Fractions;

namespace DSAExperimentation.Tests.Transformations.LinearMaps.Elimination;

public sealed class RingDeterminantTests
{
    // Vandermonde: the determinant of the powers of 2, 3, 5 and 7 is the product of the differences, 1·3·5·2·4·2.
    [Fact]
    public void Determinant_OfPowersIsTheProductOfTheDifferences()
    {
        Rational[] powers = [.. new long[] { 2, 3, 5, 7 }.SelectMany(x => new Rational[] { 1, x, x * x, x * x * x })];

        Assert.Equal(240, RingDeterminant<Rational, Rational>.Of(powers, 4));
        Assert.Equal(Rational.One, RingDeterminant<Rational, Rational>.Of([], 0));
    }

    // With a square root i of −1 adjoined to the residues modulo 7: i·i − 1·1 = −2.
    [Fact]
    public void Determinant_WorksOverPairsOfNumbers()
    {
        (long, long) one = (1, 0), i = (0, 1);

        Assert.Equal((5L, 0L), RingDeterminant<(long, long), GaussianExtension<long, PrimeField<ModuloSeven>>>.Of([i, one, one, i], 2));
    }

    [Fact]
    public void Determinant_IsZeroExactlyWhenTheRowsAreDependent()
    {
        var random = new Random(12);
        for (var trial = 0; trial < 200; trial++)
        {
            var size = random.Next(1, 5);
            long[] matrix = [.. Enumerable.Range(0, size * size).Select(_ => (long)random.Next(3))];

            Assert.Equal(
                FieldElimination<long, PrimeField<ModuloThree>>.Rank([.. matrix.Chunk(size)]) < size,
                RingDeterminant<long, PrimeField<ModuloThree>>.Of(matrix, size) == 0);
        }
    }
}
