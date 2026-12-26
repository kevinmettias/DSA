using System.Numerics;
using DSAExperimentation.Operations.Semirings.Rings.Residues;
using DSAExperimentation.Tests.Transformations.LinearMaps.ChainComplexes.Fixtures;
using DSAExperimentation.Transformations.LinearMaps.ChainComplexes;
using DSAExperimentation.Transformations.LinearMaps.Elimination;
using DSAExperimentation.Values.Numbers.Integers;

namespace DSAExperimentation.Tests.Transformations.LinearMaps.ChainComplexes;

public sealed class DifferentialGradedAlgebraTests
{
    // Two generators with d(e1) = d(e2) = 1, so that d(e1e2) = e2 - e1, and e2e1 = -e1e2.
    [Fact]
    public void KoszulComplex_OfTwoOnes_HasTheKnownTables()
    {
        IDifferentialGradedAlgebra<PrimeField<ModuloSeven>> complex = new KoszulComplex<PrimeField<ModuloSeven>>(1, 1);

        Assert.True(DerivedFunctors.SquaresToZero(complex));
        Assert.Equal((3, 1, 2, 1), (complex.DegreeCount, complex.RankAt(0), complex.RankAt(1), complex.RankAt(2)));
        Assert.Empty(complex.BoundaryAt(0));
        Assert.Equal([[1, 1]], complex.BoundaryAt(1));
        Assert.Equal([[6], [1]], complex.BoundaryAt(2));
        Assert.Equal([1L], complex.Multiply(1, [1, 0], 1, [0, 1]));
        Assert.Equal([6L], complex.Multiply(1, [0, 1], 1, [1, 0]));
        Assert.Empty(complex.Multiply(1, [1, 0], 2, [1]));
        Assert.Throws<ArgumentOutOfRangeException>(() => complex.RankAt(3));
        Assert.Throws<ArgumentOutOfRangeException>(() => complex.Multiply(1, [1], 1, [1, 0]));
    }

    // Over a field one number that is not 0 leaves no homology. When all are 0, every set of generators is a class.
    [Theory]
    [InlineData(new long[] { 0, 3, 0, 5 }, new[] { 0, 0, 0, 0, 0 })]
    [InlineData(new long[] { 0, 0, 0, 6 }, new[] { 0, 0, 0, 0, 0 })]
    [InlineData(new long[] { 0, 0, 0, 0 }, new[] { 1, 4, 6, 4, 1 })]
    [InlineData(new long[] { }, new[] { 1 })]
    public void KoszulComplex_HasNoHomologyUnlessAllNumbersAreZero(long[] values, int[] expected)
    {
        var complex = new KoszulComplex<PrimeField<ModuloSeven>>(values);

        Assert.True(DerivedFunctors.SquaresToZero(complex));
        Assert.Equal(expected, Enumerable.Range(0, complex.DegreeCount).Select(degree => complex.RankAt(degree) - Rank(degree) - Rank(degree + 1)));

        int Rank(int degree) => degree < 1 || degree >= complex.DegreeCount
            ? 0
            : FieldElimination<long, PrimeField<ModuloSeven>>.Rank(complex.BoundaryAt(degree));
    }

    [Fact]
    public void TorAndExt_MatchCyclicGroupKnownValues()
    {
        Assert.Equal(4, DerivedFunctors.Tor1<ModuloTwelve>(8));
        Assert.Equal(4, DerivedFunctors.Ext1<ModuloTwelve>(8));
        Assert.Equal(1, DerivedFunctors.Ext1<ModuloTwelve>(5));
    }

    // Over the integers a finite abelian group and Z/n have tensor product, homomorphisms, Tor and Ext all of the
    // same order, the product of the greatest common divisors, and nothing above degree 1.
    [Fact]
    public void TorAndExt_OfFiniteAbelianGroups_AreProductsOfGreatestCommonDivisors()
    {
        foreach (var orders in new long[][] { [1], [2], [8], [4, 6], [2, 3, 5], [12, 12], [9, 10, 14] })
        {
            var expected = orders.Aggregate(BigInteger.One, (product, order) => product * BigInteger.GreatestCommonDivisor(order, 12));
            var resolution = FreeResolution.OfAbelianGroup(orders);

            for (var degree = 0; degree < 2; degree++)
            {
                Assert.Equal(expected, DerivedFunctors.Tor<ModuloTwelve>(resolution, degree));
                Assert.Equal(expected, DerivedFunctors.Ext<ModuloTwelve>(resolution, degree));
            }

            Assert.Equal(1, DerivedFunctors.Tor<ModuloTwelve>(resolution, 2));
            Assert.Equal(1, DerivedFunctors.Ext<ModuloTwelve>(resolution, 5));
        }
    }

    // Z is free, so only degree 0 is left: 12 elements in Z ⊗ Z/12 and 12 homomorphisms from Z.
    [Fact]
    public void TorAndExt_OfTheIntegers_VanishAboveDegreeZero()
    {
        var integers = FreeResolution.OfAbelianGroup(0);

        Assert.Equal(12, DerivedFunctors.Tor<ModuloTwelve>(integers, 0));
        Assert.Equal(12, DerivedFunctors.Ext<ModuloTwelve>(integers, 0));
        Assert.Equal(1, DerivedFunctors.Tor1<ModuloTwelve>(0));
        Assert.Equal(1, DerivedFunctors.Ext1<ModuloTwelve>(0));
    }

    // Over Z/4 the module Z/2 is not projective and its resolution never ends, so every Tor and Ext with Z/2 is
    // Z/2. Over Z/6 it is a direct summand of the ring, and over Z/12 the ring itself is flat and injective.
    [Fact]
    public void TorAndExt_OverAResidueRing_FollowWhetherTheModuleIsProjective()
    {
        var overFour = FreeResolution.OverResidues(4, 2, 8);
        var overSix = FreeResolution.OverResidues(6, 2, 8);
        var overTwelve = FreeResolution.OverResidues(12, 2, 8);

        for (var degree = 0; degree < 7; degree++)
        {
            Assert.Equal(2, DerivedFunctors.Tor<ModuloTwo>(overFour, degree));
            Assert.Equal(2, DerivedFunctors.Ext<ModuloTwo>(overFour, degree));
            Assert.Equal(degree == 0 ? 2 : 1, DerivedFunctors.Tor<ModuloTwo>(overSix, degree));
            Assert.Equal(degree == 0 ? 2 : 1, DerivedFunctors.Ext<ModuloTwo>(overSix, degree));
            Assert.Equal(degree == 0 ? 2 : 1, DerivedFunctors.Tor<ModuloTwelve>(overTwelve, degree));
            Assert.Equal(degree == 0 ? 2 : 1, DerivedFunctors.Ext<ModuloTwelve>(overTwelve, degree));
        }

        Assert.Throws<ArgumentOutOfRangeException>(() => DerivedFunctors.Tor<ModuloTwo>(overFour, 7));
        Assert.Throws<ArgumentException>(() => DerivedFunctors.Tor<ModuloThree>(overFour, 1));
    }

    // (4, 3) maps onto Z/12 because 4 - 3 = 1, so any map from a free module lifts through it; 2 does not map onto
    // it, and an odd residue has no lift.
    [Fact]
    public void TryLift_ThroughASurjection_AlwaysFindsAMapThatComposesBack()
    {
        long[][] onto = [[4, 3]];

        for (var first = 0L; first < 12; first++)
        {
            for (var second = 0L; second < 12; second++)
            {
                Assert.True(DerivedFunctors.TryLift<ModuloTwelve>(onto, [[first, second]], out var lift));
                Assert.Equal(first, ((4 * lift[0][0]) + (3 * lift[1][0])) % 12);
                Assert.Equal(second, ((4 * lift[0][1]) + (3 * lift[1][1])) % 12);
            }
        }

        Assert.True(DerivedFunctors.TryLift<ModuloTwelve>([[2]], [[6]], out _));
        Assert.False(DerivedFunctors.TryLift<ModuloTwelve>([[2]], [[5]], out var none));
        Assert.Empty(none);
    }
}
