using DSAExperimentation.Domain.Mathematics.Algebra.Groups;
using DSAExperimentation.Domain.Mathematics.Algebra.Monoids.Groups.Permutations;
using DSAExperimentation.Domain.Mathematics.Algebra.Rings;
using DSAExperimentation.Domain.Mathematics.Algebra.Modulus;

namespace DSAExperimentation.Tests.Domain.Mathematics.Algebra.Groups;

// The S_3 group algebra over F_7: the embedded group basis is a multiplicative homomorphism, the
// ring laws hold on noncommutative products, and Wedderburn gives block dimensions 1,1,2 whose
// squares sum to |S_3| = 6.
public sealed class GroupAlgebraLawTests
{
    [Fact]
    public void EmbeddedGroupBasis_PreservesMultiplicationAndIdentity()
    {
        var identity = SymmetricGroupThreeAlgebra<PrimeField<ModulusSeven>>.BasisOf(Permutation.Identity(3));

        Assert.Equal(SymmetricGroupThreeAlgebra<PrimeField<ModulusSeven>>.One, identity);

        foreach (var left in SymmetricGroupThreeAlgebra<PrimeField<ModulusSeven>>.Basis)
        {
            foreach (var right in SymmetricGroupThreeAlgebra<PrimeField<ModulusSeven>>.Basis)
            {
                var expected = SymmetricGroupThreeAlgebra<PrimeField<ModulusSeven>>.BasisOf(left.After(right));
                var actual = SymmetricGroupThreeAlgebra<PrimeField<ModulusSeven>>.Multiply(
                    SymmetricGroupThreeAlgebra<PrimeField<ModulusSeven>>.BasisOf(left),
                    SymmetricGroupThreeAlgebra<PrimeField<ModulusSeven>>.BasisOf(right));

                Assert.Equal(expected, actual);
            }
        }
    }

    [Fact]
    public void GroupAlgebra_HoldsTheRingLaws()
    {
        var one = SymmetricGroupThreeAlgebra<PrimeField<ModulusSeven>>.One;
        var left = new SymmetricGroupThreeElement([1, 2, 0, 0, 1, 0]);
        var right = new SymmetricGroupThreeElement([0, 1, 1, 0, 0, 1]);
        var third = new SymmetricGroupThreeElement([2, 0, 0, 1, 0, 0]);

        Assert.Equal(left, SymmetricGroupThreeAlgebra<PrimeField<ModulusSeven>>.Multiply(left, one));
        Assert.Equal(
            SymmetricGroupThreeAlgebra<PrimeField<ModulusSeven>>.Multiply(
                SymmetricGroupThreeAlgebra<PrimeField<ModulusSeven>>.Multiply(left, right), third),
            SymmetricGroupThreeAlgebra<PrimeField<ModulusSeven>>.Multiply(
                left, SymmetricGroupThreeAlgebra<PrimeField<ModulusSeven>>.Multiply(right, third)));
        Assert.Equal(
            SymmetricGroupThreeAlgebra<PrimeField<ModulusSeven>>.Multiply(
                left, SymmetricGroupThreeAlgebra<PrimeField<ModulusSeven>>.Combine(right, third)),
            SymmetricGroupThreeAlgebra<PrimeField<ModulusSeven>>.Combine(
                SymmetricGroupThreeAlgebra<PrimeField<ModulusSeven>>.Multiply(left, right),
                SymmetricGroupThreeAlgebra<PrimeField<ModulusSeven>>.Multiply(left, third)));
    }

    [Fact]
    public void WedderburnBlocks_HaveDimensionsOneOneTwo()
    {
        var blocks = SymmetricGroupThreeAlgebra<PrimeField<ModulusSeven>>.WedderburnBlockDimensions;

        Assert.Equal([1, 1, 2], blocks);
        Assert.Equal(6, blocks.Sum(size => size * size));
    }

    private readonly struct ModulusSeven : IPrimeModulus
    {
        public static long Value => 7;
    }
}
