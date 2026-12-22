using DSAExperimentation.Domain.Mathematics.Algebra.Monoids.Groups;
using DSAExperimentation.Domain.Mathematics.Algebra.Rings;

namespace DSAExperimentation.Tests.Domain.Mathematics.Algebra.Rings;

// The ring lattice's laws: additive abelian group (inherited from IAbelianGroup), multiplicative
// monoid, distribution on both sides, zero annihilation, multiplicative commutativity for
// ICommutativeRing, and a multiplicative inverse for every nonzero element of IField. A non-commutative
// matrix ring proves IRing does not assume commutativity; the integers prove ICommutativeRing; a prime
// residue field proves IField.
public sealed class RingLawTests
{
    private static readonly int[] Integers = [-3, -1, 0, 1, 2, 4];
    private static readonly int[] Residues = [0, 1, 2, 3, 4, 5, 6];

    private static readonly (int A, int B, int C, int D)[] Matrices =
    [
        (0, 0, 0, 0),
        (1, 0, 0, 1),
        (1, 1, 0, 1),
        (0, 1, 1, 0),
        (-1, 0, 1, 2),
    ];

    [Fact]
    public void MatrixRing_HoldsTheRingLawsWithoutCommuting() =>
        AssertRingLaws<(int A, int B, int C, int D), MatrixRing>(Matrices);

    [Fact]
    public void MatrixRing_DoesNotCommute() =>
        Assert.NotEqual(
            MatrixRing.Multiply((1, 1, 0, 1), (0, 1, 1, 0)),
            MatrixRing.Multiply((0, 1, 1, 0), (1, 1, 0, 1)));

    [Fact]
    public void IntegerRing_HoldsTheCommutativeRingLaws() =>
        AssertCommutativeRingLaws<int, IntegerRing>(Integers);

    [Fact]
    public void PrimeResidueField_HoldsTheFieldLaws() =>
        AssertFieldLaws<int, ResidueField>(Residues);

    [Fact]
    public void PrimeResidueField_HasNoInverseForZero() =>
        Assert.Throws<DivideByZeroException>(() => ResidueField.MultiplicativeInverse(0));

    private static void AssertRingLaws<TElement, TRing>(IReadOnlyList<TElement> sample)
        where TElement : notnull
        where TRing : struct, IRing<TElement>
    {
        foreach (var value in sample)
        {
            Assert.Equal(value, TRing.Combine(value, TRing.Identity));
            Assert.Equal(value, TRing.Combine(TRing.Identity, value));
            Assert.Equal(TRing.Identity, TRing.Combine(value, TRing.Invert(value)));
            Assert.Equal(TRing.Identity, TRing.Combine(TRing.Invert(value), value));
            Assert.Equal(value, TRing.Multiply(value, TRing.One));
            Assert.Equal(value, TRing.Multiply(TRing.One, value));
            Assert.Equal(TRing.Identity, TRing.Multiply(value, TRing.Identity));
            Assert.Equal(TRing.Identity, TRing.Multiply(TRing.Identity, value));

            foreach (var other in sample)
            {
                Assert.Equal(TRing.Combine(value, other), TRing.Combine(other, value));

                foreach (var third in sample)
                {
                    Assert.Equal(
                        TRing.Combine(TRing.Combine(value, other), third),
                        TRing.Combine(value, TRing.Combine(other, third)));
                    Assert.Equal(
                        TRing.Multiply(TRing.Multiply(value, other), third),
                        TRing.Multiply(value, TRing.Multiply(other, third)));
                    Assert.Equal(
                        TRing.Multiply(value, TRing.Combine(other, third)),
                        TRing.Combine(TRing.Multiply(value, other), TRing.Multiply(value, third)));
                    Assert.Equal(
                        TRing.Multiply(TRing.Combine(value, other), third),
                        TRing.Combine(TRing.Multiply(value, third), TRing.Multiply(other, third)));
                }
            }
        }
    }

    private static void AssertCommutativeRingLaws<TElement, TRing>(IReadOnlyList<TElement> sample)
        where TElement : notnull
        where TRing : struct, ICommutativeRing<TElement>
    {
        AssertRingLaws<TElement, TRing>(sample);

        foreach (var left in sample)
        {
            foreach (var right in sample)
            {
                Assert.Equal(TRing.Multiply(left, right), TRing.Multiply(right, left));
            }
        }
    }

    private static void AssertFieldLaws<TElement, TField>(IReadOnlyList<TElement> sample)
        where TElement : notnull
        where TField : struct, IField<TElement>
    {
        AssertCommutativeRingLaws<TElement, TField>(sample);

        var equality = EqualityComparer<TElement>.Default;

        foreach (var value in sample.Where(value => !equality.Equals(value, TField.Identity)))
        {
            var inverse = TField.MultiplicativeInverse(value);

            Assert.False(equality.Equals(inverse, TField.Identity));
            Assert.Equal(TField.One, TField.Multiply(value, inverse));
            Assert.Equal(TField.One, TField.Multiply(inverse, value));
        }
    }

    private readonly struct IntegerRing : ICommutativeRing<int>
    {
        public static int Identity => 0;

        public static int One => 1;

        public static int Combine(int left, int right) => left + right;

        public static int Invert(int value) => -value;

        public static int Multiply(int left, int right) => left * right;
    }

    private readonly struct ResidueField : IField<int>
    {
        private const int Modulus = 7;

        public static int Identity => 0;

        public static int One => 1;

        public static int Combine(int left, int right) => Mod((long)left + right);

        public static int Invert(int value) => Mod(-(long)value);

        public static int Multiply(int left, int right) => Mod((long)left * right);

        public static int MultiplicativeInverse(int value)
        {
            var residue = Mod(value);

            if (residue == 0)
            {
                throw new DivideByZeroException();
            }

            for (var candidate = 1; candidate < Modulus; candidate++)
            {
                if (Mod((long)residue * candidate) == 1)
                {
                    return candidate;
                }
            }

            throw new InvalidOperationException("The modulus is prime, so every nonzero residue has an inverse.");
        }

        private static int Mod(long value) => (int)(((value % Modulus) + Modulus) % Modulus);
    }

    private readonly struct MatrixRing : IRing<(int A, int B, int C, int D)>
    {
        public static (int A, int B, int C, int D) Identity => (0, 0, 0, 0);

        public static (int A, int B, int C, int D) One => (1, 0, 0, 1);

        public static (int A, int B, int C, int D) Combine(
            (int A, int B, int C, int D) left,
            (int A, int B, int C, int D) right) =>
            (left.A + right.A, left.B + right.B, left.C + right.C, left.D + right.D);

        public static (int A, int B, int C, int D) Invert((int A, int B, int C, int D) value) =>
            (-value.A, -value.B, -value.C, -value.D);

        public static (int A, int B, int C, int D) Multiply(
            (int A, int B, int C, int D) left,
            (int A, int B, int C, int D) right) =>
            (
                left.A * right.A + left.B * right.C,
                left.A * right.B + left.B * right.D,
                left.C * right.A + left.D * right.C,
                left.C * right.B + left.D * right.D);
    }
}
