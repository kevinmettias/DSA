using DSAExperimentation.Operations.Aggregation;
using DSAExperimentation.Operations.Monoids;
using DSAExperimentation.Operations.Monoids.Groups;
using DSAExperimentation.Operations.Semirings.Rings;
using DSAExperimentation.Operations.Semirings.Rings.Fields;
using DSAExperimentation.Operations.Semirings.Rings.Residues;

namespace DSAExperimentation.Tests.Operations.Semirings.Rings;

// The multiplicative role adapters: a ring's Multiply/One (and a field's MultiplicativeInverse)
// re-presented as IMonoid, ICommutativeMonoid and IAbelianGroup witnesses, so a monoid-generic engine
// (Scan) reaches a ring's multiplication. The monoid laws hold over the whole prime field including
// zero; the group laws hold over the nonzero residues, since zero has no multiplicative inverse; and a
// ring whose multiplication breaks distributivity is caught by the distributivity law the ring suite
// checks.
public sealed class MultiplicativeRoleLawTests
{
    private static readonly long[] Residues = [0, 1, 2, 3, 4, 5, 6];
    private static readonly long[] NonzeroResidues = [1, 2, 3, 4, 5, 6];

    private readonly struct ModulusSeven : IPrimeModulus
    {
        public static long Value => 7;
    }

    [Fact]
    public void MultiplicativeMonoid_OfPrimeField_HoldsTheMonoidLaws() =>
        AssertMonoidLaws<MultiplicativeMonoid<PrimeField<ModulusSeven>, long>, long>(Residues);

    [Fact]
    public void MultiplicativeCommutativeMonoid_OfPrimeField_HoldsTheCommutativeMonoidLaws()
    {
        AssertMonoidLaws<MultiplicativeCommutativeMonoid<PrimeField<ModulusSeven>, long>, long>(Residues);
        AssertCommutativeLaws<MultiplicativeCommutativeMonoid<PrimeField<ModulusSeven>, long>, long>(Residues);
    }

    [Fact]
    public void MultiplicativeGroup_OfPrimeField_HoldsTheAbelianGroupLaws()
    {
        AssertMonoidLaws<MultiplicativeGroup<PrimeField<ModulusSeven>, long>, long>(NonzeroResidues);
        AssertGroupLaws<MultiplicativeGroup<PrimeField<ModulusSeven>, long>, long>(NonzeroResidues);
        AssertCommutativeLaws<MultiplicativeGroup<PrimeField<ModulusSeven>, long>, long>(NonzeroResidues);
    }

    [Fact]
    public void Scan_RunsOverAFieldsMultiplicativeMonoid()
    {
        long[] values = [2, 3, 4];
        var totals = new long[values.Length];

        Scan.Inclusive<MultiplicativeMonoid<PrimeField<ModulusSeven>, long>, long>(values, totals);

        Assert.Equal([2L, 6L, 3L], totals);
    }

    [Fact]
    public void DistributiveMutant_IsCaught()
    {
        // Multiply = a*b + 1 breaks distributivity: a*(b+c) differs from a*b + a*c by the stray one.
        var distributed = DistributiveMutantRing.Multiply(1, DistributiveMutantRing.Combine(1, 2));
        var separated = DistributiveMutantRing.Combine(
            DistributiveMutantRing.Multiply(1, 1),
            DistributiveMutantRing.Multiply(1, 2));

        Assert.NotEqual(distributed, separated);
    }

    private readonly struct DistributiveMutantRing : ICommutativeRing<int>
    {
        public static int Identity => 0;

        public static int One => 1;

        public static int Combine(int left, int right) => left + right;

        public static int Invert(int value) => -value;

        public static int Multiply(int left, int right) => left * right + 1;
    }

    private static void AssertMonoidLaws<TMonoid, TElement>(IReadOnlyList<TElement> sample)
        where TMonoid : struct, IMonoid<TElement>
    {
        foreach (var value in sample)
        {
            Assert.Equal(value, TMonoid.Combine(TMonoid.Identity, value));
            Assert.Equal(value, TMonoid.Combine(value, TMonoid.Identity));

            foreach (var other in sample)
            {
                foreach (var third in sample)
                {
                    Assert.Equal(
                        TMonoid.Combine(TMonoid.Combine(value, other), third),
                        TMonoid.Combine(value, TMonoid.Combine(other, third)));
                }
            }
        }
    }

    private static void AssertCommutativeLaws<TMonoid, TElement>(IReadOnlyList<TElement> sample)
        where TMonoid : struct, ICommutativeMonoid<TElement>
    {
        foreach (var left in sample)
        {
            foreach (var right in sample)
            {
                Assert.Equal(TMonoid.Combine(left, right), TMonoid.Combine(right, left));
            }
        }
    }

    private static void AssertGroupLaws<TGroup, TElement>(IReadOnlyList<TElement> sample)
        where TGroup : struct, IGroup<TElement>
    {
        foreach (var value in sample)
        {
            Assert.Equal(TGroup.Identity, TGroup.Combine(value, TGroup.Invert(value)));
            Assert.Equal(TGroup.Identity, TGroup.Combine(TGroup.Invert(value), value));
        }
    }
}
