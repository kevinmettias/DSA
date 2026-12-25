using DSAExperimentation.Domain.Mathematics.Algebra.Modules;
using DSAExperimentation.Operations.Semirings.Rings;
using DSAExperimentation.Operations.Semirings.Rings.Fields;

namespace DSAExperimentation.Tests.Domain.Mathematics.Algebra.Modules;

// The module and vector-space laws: the additive abelian group inherited from IModule, the scalar
// action distributing over element addition and scalar addition, respecting scalar multiplication,
// and sending by One to the element and by Zero to the additive identity. The integers over the
// integer ring and the residues modulo seven over the prime field hold both contracts.
public sealed class ModuleLawTests
{
    private static readonly int[] Integers = [-3, -1, 0, 1, 2, 4];
    private static readonly int[] Residues = [0, 1, 2, 3, 4, 5, 6];

    [Fact]
    public void IntegersOverTheIntegerRing_HoldTheModuleLaws() =>
        AssertModuleLaws<IntegerModule, int, int, IntegerScalars>(Integers, Integers);

    [Fact]
    public void ResiduesModuloSeven_HoldTheVectorSpaceLaws() =>
        AssertModuleLaws<ModuloSevenVectorSpace, int, int, ModuloSevenField>(Residues, Residues);

    private static void AssertModuleLaws<TModule, TElement, TScalar, TScalarRing>(
        IReadOnlyList<TElement> elements, IReadOnlyList<TScalar> scalars)
        where TElement : notnull
        where TScalar : notnull
        where TModule : struct, IModule<TElement, TScalar>
        where TScalarRing : struct, IRing<TScalar>
    {
        foreach (var value in elements)
        {
            Assert.Equal(value, TModule.Combine(value, TModule.Identity));
            Assert.Equal(value, TModule.Combine(TModule.Identity, value));
            Assert.Equal(TModule.Identity, TModule.Combine(value, TModule.Invert(value)));
            Assert.Equal(TModule.Identity, TModule.Combine(TModule.Invert(value), value));
            Assert.Equal(value, TModule.Scale(value, TScalarRing.One));
            Assert.Equal(TModule.Identity, TModule.Scale(value, TScalarRing.Identity));

            foreach (var other in elements)
            {
                Assert.Equal(TModule.Combine(value, other), TModule.Combine(other, value));

                foreach (var third in elements)
                {
                    Assert.Equal(
                        TModule.Combine(TModule.Combine(value, other), third),
                        TModule.Combine(value, TModule.Combine(other, third)));
                }

                foreach (var scalar in scalars)
                {
                    Assert.Equal(
                        TModule.Scale(TModule.Combine(value, other), scalar),
                        TModule.Combine(TModule.Scale(value, scalar), TModule.Scale(other, scalar)));
                }
            }

            foreach (var firstScalar in scalars)
            {
                foreach (var secondScalar in scalars)
                {
                    Assert.Equal(
                        TModule.Scale(value, TScalarRing.Combine(firstScalar, secondScalar)),
                        TModule.Combine(TModule.Scale(value, firstScalar), TModule.Scale(value, secondScalar)));
                    Assert.Equal(
                        TModule.Scale(TModule.Scale(value, firstScalar), secondScalar),
                        TModule.Scale(value, TScalarRing.Multiply(firstScalar, secondScalar)));
                }
            }
        }
    }

    private readonly struct IntegerScalars : ICommutativeRing<int>
    {
        public static int Identity => 0;

        public static int One => 1;

        public static int Combine(int left, int right) => left + right;

        public static int Invert(int value) => -value;

        public static int Multiply(int left, int right) => left * right;
    }

    private readonly struct IntegerModule : IModule<int, int>
    {
        public static int Identity => 0;

        public static int Combine(int left, int right) => left + right;

        public static int Invert(int value) => -value;

        public static int Scale(int value, int scalar) => value * scalar;
    }

    private readonly struct ModuloSevenField : IField<int>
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

    private readonly struct ModuloSevenVectorSpace : IVectorSpace<int, int>
    {
        private const int Modulus = 7;

        public static int Identity => 0;

        public static int Combine(int left, int right) => Mod((long)left + right);

        public static int Invert(int value) => Mod(-(long)value);

        public static int Scale(int value, int scalar) => Mod((long)value * scalar);

        private static int Mod(long value) => (int)(((value % Modulus) + Modulus) % Modulus);
    }
}
