using DSAExperimentation.Operations.Semirings.Rings;
using DSAExperimentation.Operations.Semirings.Rings.Fields;
using DSAExperimentation.Transformations.LinearMaps;

namespace DSAExperimentation.Tests.Operations.Semirings.Rings;

// The ring lattice's laws: additive abelian group (inherited from IAbelianGroup), multiplicative
// monoid, distribution on both sides, zero annihilation, multiplicative commutativity for
// ICommutativeRing, and a multiplicative inverse for every nonzero element of IField. A non-commutative
// matrix ring proves IRing does not assume commutativity; the integers prove ICommutativeRing; a prime
// residue field proves IField.
public sealed class RingLawTests
{
    private static readonly int[] Integers = [-3, -1, 0, 1, 2, 4];
    private static readonly int[] Residues = [0, 1, 2, 3, 4, 5, 6];

    private static readonly int[][] Matrices = [[0, 0, 0, 0], [1, 0, 0, 1], [1, 1, 0, 1], [0, 1, 1, 0], [-1, 0, 1, 2]];

    [Fact]
    public void MatrixRing_HoldsTheRingLawsWithoutCommuting() =>
        RingLaws.Hold<int[], MatrixRing<int, IntegerRing, Two>>(Matrices);

    [Fact]
    public void MatrixRing_DoesNotCommute() =>
        Assert.NotEqual(
            MatrixRing<int, IntegerRing, Two>.Multiply([1, 1, 0, 1], [0, 1, 1, 0]),
            MatrixRing<int, IntegerRing, Two>.Multiply([0, 1, 1, 0], [1, 1, 0, 1]));

    [Fact]
    public void IntegerRing_HoldsTheCommutativeRingLaws() =>
        RingLaws.HoldAndCommute<int, IntegerRing>(Integers);

    [Fact]
    public void PrimeResidueField_HoldsTheFieldLaws() =>
        RingLaws.HoldForAField<int, ResidueField>(Residues);

    [Fact]
    public void PrimeResidueField_HasNoInverseForZero() =>
        Assert.Throws<DivideByZeroException>(() => ResidueField.MultiplicativeInverse(0));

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

    private readonly struct Two : IMatrixSize
    {
        public static int Size => 2;
    }
}
