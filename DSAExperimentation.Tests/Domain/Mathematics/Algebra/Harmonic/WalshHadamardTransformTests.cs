using DSAExperimentation.Domain.Mathematics.Algebra.Harmonic;
using DSAExperimentation.Domain.Mathematics.Algebra.LinearCode;

namespace DSAExperimentation.Tests.Domain.Mathematics.Algebra.Harmonic;

// The transform against its definition, the Sylvester-Hadamard matrix WalshCodes builds, and against the law that makes
// it a Fourier transform: it turns convolution over XOR into a product. Values are small integers, so every sum is exact.
public sealed partial class WalshHadamardTransformTests
{
    private const int Seed = 16;
    private const int ValueBound = 100;

    public static TheoryData<int> Lengths { get; } = [1, 2, 8, 64];

    public static TheoryData<int> LengthsThatAreNoPowerOfTwo { get; } = [0, 3, 12];

    [Theory]
    [MemberData(nameof(Lengths))]
    public void Forward_IsTheProductWithTheHadamardMatrix(int length)
    {
        var values = Values(length, Seed);
        var hadamard = WalshCodes.Hadamard(length);

        Assert.Equal(hadamard.Select(row => row.Zip(values, (sign, value) => sign * value).Sum()), WalshHadamardTransform.Forward(values));
    }

    [Theory]
    [MemberData(nameof(Lengths))]
    public void Forward_TurnsXorConvolutionIntoAProduct(int length)
    {
        var (left, right) = (Values(length, Seed), Values(length, Seed + 1));
        var convolution = new double[length];

        for (var first = 0; first < length; first++)
        {
            for (var second = 0; second < length; second++)
            {
                convolution[first ^ second] += left[first] * right[second];
            }
        }

        var product = WalshHadamardTransform.Forward(left).Zip(WalshHadamardTransform.Forward(right), (one, other) => one * other);

        Assert.Equal(product, WalshHadamardTransform.Forward(convolution));
    }

    [Theory]
    [MemberData(nameof(Lengths))]
    public void Inverse_RecoversTheTableAndForwardLeavesItAlone(int length)
    {
        var values = Values(length, Seed);

        Assert.Equal(values, WalshHadamardTransform.Inverse(WalshHadamardTransform.Forward(values)));
        Assert.Equal(Values(length, Seed), values);
    }

    [Theory]
    [MemberData(nameof(LengthsThatAreNoPowerOfTwo))]
    public void Forward_ALengthThatIsNoPowerOfTwo_Throws(int length) =>
        Assert.Throws<ArgumentException>(() => WalshHadamardTransform.Forward(new double[length]));

    private static double[] Values(int length, int seed)
    {
        var random = new Random(seed);

        return [.. Enumerable.Range(0, length).Select(_ => (double)random.Next(-ValueBound, ValueBound))];
    }
}
