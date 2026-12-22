using DSAExperimentation.Domain.Mathematics.Algebra.Lattices;

namespace DSAExperimentation.Tests.Domain.Mathematics.Algebra.Lattices;

// The order-theoretic lattice contracts: ILattice's associative, commutative, idempotent and
// absorbing operations, IDistributiveLattice's two distributive laws, IBooleanAlgebra's bounded,
// complemented and involutive laws, and IHeytingAlgebra's adjunction between Meet and Implies.
public sealed class LatticeLawTests
{
    private static readonly int[] Chain = [0, 1, 2, 3];
    private static readonly int[] Masks = [0, 1, 2, 3];

    [Fact]
    public void ChainLattice_HoldsTheDistributiveLatticeLaws() =>
        AssertDistributiveLatticeLaws<int, ChainLattice>(Chain);

    [Fact]
    public void MaskBooleanAlgebra_HoldsTheBooleanAlgebraLaws() =>
        AssertBooleanAlgebraLaws<int, MaskBooleanAlgebra>(Masks);

    [Fact]
    public void MaskHeytingAlgebra_HoldsTheHeytingAdjunctionLaw() =>
        AssertHeytingAlgebraLaws<int, MaskHeytingAlgebra>(Masks);

    private static void AssertDistributiveLatticeLaws<TElement, TLattice>(IReadOnlyList<TElement> sample)
        where TElement : notnull
        where TLattice : struct, IDistributiveLattice<TElement>
    {
        var equality = EqualityComparer<TElement>.Default;

        foreach (var left in sample)
        {
            Assert.True(equality.Equals(left, TLattice.Meet(left, left)));
            Assert.True(equality.Equals(left, TLattice.Join(left, left)));

            foreach (var right in sample)
            {
                Assert.True(equality.Equals(TLattice.Meet(left, right), TLattice.Meet(right, left)));
                Assert.True(equality.Equals(TLattice.Join(left, right), TLattice.Join(right, left)));
                Assert.True(equality.Equals(left, TLattice.Meet(left, TLattice.Join(left, right))));
                Assert.True(equality.Equals(left, TLattice.Join(left, TLattice.Meet(left, right))));

                foreach (var third in sample)
                {
                    Assert.True(equality.Equals(
                        TLattice.Meet(TLattice.Meet(left, right), third),
                        TLattice.Meet(left, TLattice.Meet(right, third))));
                    Assert.True(equality.Equals(
                        TLattice.Join(TLattice.Join(left, right), third),
                        TLattice.Join(left, TLattice.Join(right, third))));
                    Assert.True(equality.Equals(
                        TLattice.Meet(left, TLattice.Join(right, third)),
                        TLattice.Join(TLattice.Meet(left, right), TLattice.Meet(left, third))));
                    Assert.True(equality.Equals(
                        TLattice.Join(left, TLattice.Meet(right, third)),
                        TLattice.Meet(TLattice.Join(left, right), TLattice.Join(left, third))));
                }
            }
        }
    }

    private static void AssertBooleanAlgebraLaws<TElement, TAlgebra>(IReadOnlyList<TElement> sample)
        where TElement : notnull
        where TAlgebra : struct, IBooleanAlgebra<TElement>
    {
        AssertDistributiveLatticeLaws<TElement, TAlgebra>(sample);

        var equality = EqualityComparer<TElement>.Default;

        foreach (var value in sample)
        {
            var complement = TAlgebra.Complement(value);

            Assert.True(equality.Equals(value, TAlgebra.Meet(value, TAlgebra.Top)));
            Assert.True(equality.Equals(value, TAlgebra.Join(value, TAlgebra.Bottom)));
            Assert.True(equality.Equals(TAlgebra.Top, TAlgebra.Join(value, complement)));
            Assert.True(equality.Equals(TAlgebra.Bottom, TAlgebra.Meet(value, complement)));
            Assert.True(equality.Equals(value, TAlgebra.Complement(complement)));
        }
    }

    private static void AssertHeytingAlgebraLaws<TElement, TAlgebra>(IReadOnlyList<TElement> sample)
        where TElement : notnull
        where TAlgebra : struct, IHeytingAlgebra<TElement>
    {
        AssertDistributiveLatticeLaws<TElement, TAlgebra>(sample);

        var equality = EqualityComparer<TElement>.Default;

        bool LessOrEqual(TElement left, TElement right) =>
            equality.Equals(TAlgebra.Meet(left, right), left);

        foreach (var antecedent in sample)
        {
            foreach (var middle in sample)
            {
                foreach (var consequent in sample)
                {
                    Assert.Equal(
                        LessOrEqual(TAlgebra.Meet(antecedent, middle), consequent),
                        LessOrEqual(antecedent, TAlgebra.Implies(middle, consequent)));
                }
            }
        }
    }

    private readonly struct ChainLattice : IDistributiveLattice<int>
    {
        public static int Meet(int left, int right) => Math.Min(left, right);

        public static int Join(int left, int right) => Math.Max(left, right);
    }

    private readonly struct MaskBooleanAlgebra : IBooleanAlgebra<int>
    {
        public static int Top => 3;

        public static int Bottom => 0;

        public static int Meet(int left, int right) => left & right;

        public static int Join(int left, int right) => left | right;

        public static int Complement(int value) => (~value) & Top;
    }

    private readonly struct MaskHeytingAlgebra : IHeytingAlgebra<int>
    {
        public static int Meet(int left, int right) => left & right;

        public static int Join(int left, int right) => left | right;

        public static int Implies(int antecedent, int consequent) => ((~antecedent) | consequent) & 3;
    }
}
