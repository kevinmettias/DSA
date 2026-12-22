using DSAExperimentation.Domain.Mathematics.Algebra.Harmonic;
using DSAExperimentation.Domain.Mathematics.Algebra.Monoids.Groups;
using DSAExperimentation.Domain.Mathematics.Algebra.Rings;
using DSAExperimentation.Domain.Mathematics.Algebra.Modulus;

namespace DSAExperimentation.Tests.Domain.Mathematics.Algebra.Harmonic;

// The finite cyclic DFT over Z_3 with coefficients in F_7 (primitive cube root 2): the character
// table is the three characters, forward followed by inverse is the identity, and the DFT of a
// cyclic convolution is the pointwise product of the transforms.
public sealed class FiniteFourierTests
{
    private static readonly long[] Left = [1, 2, 3];
    private static readonly long[] Right = [4, 0, 2];

    [Fact]
    public void CharacterTable_HasTheOrthogonalityRows()
    {
        var table = FiniteFourier.CharacterTable<ModuloThree, PrimeField<ModulusSeven>>(3, 2);

        Assert.Equal(3, table.Length);
        Assert.Equal([1, 1, 1], table[0]);
        Assert.Equal([1, 2, 4], table[1]);
        Assert.Equal([1, 4, 2], table[2]);
    }

    [Fact]
    public void TransformThenInverse_ReturnsTheOriginalVector()
    {
        var transformed = FiniteFourier.Transform<ModuloThree, PrimeField<ModulusSeven>>(Left, 2);
        var inverted = FiniteFourier.InverseTransform<ModuloThree, PrimeField<ModulusSeven>>(transformed, 2);

        Assert.Equal(Left, inverted);
    }

    [Fact]
    public void ConvolutionTheorem_Holds()
    {
        var convolution = FiniteFourier.Convolve<ModuloThree, PrimeField<ModulusSeven>>(Left, Right, 2);
        var transformOfConvolution = FiniteFourier.Transform<ModuloThree, PrimeField<ModulusSeven>>(convolution, 2);
        var leftTransform = FiniteFourier.Transform<ModuloThree, PrimeField<ModulusSeven>>(Left, 2);
        var rightTransform = FiniteFourier.Transform<ModuloThree, PrimeField<ModulusSeven>>(Right, 2);

        for (var index = 0; index < convolution.Length; index++)
        {
            Assert.Equal(
                PrimeField<ModulusSeven>.Multiply(leftTransform[index], rightTransform[index]),
                transformOfConvolution[index]);
        }
    }

    private readonly struct ModuloThree : IAbelianGroup<int>
    {
        public static int Identity => 0;

        public static int Combine(int left, int right) => (left + right) % 3;

        public static int Invert(int value) => (3 - value) % 3;
    }

    private readonly struct ModulusSeven : IPrimeModulus
    {
        public static long Value => 7;
    }
}
