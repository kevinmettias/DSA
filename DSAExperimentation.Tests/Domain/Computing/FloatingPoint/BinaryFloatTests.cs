using DSAExperimentation.Domain.Computing.FloatingPoint;

namespace DSAExperimentation.Tests.Domain.Computing.FloatingPoint;

// Each format against .NET's own: all 65,536 halves, and floats and doubles drawn at random over every
// exponent, decoded to the same value, classed as .NET's predicates class them, and doubles rounded to
// the same encoding, the values halfway between two neighbors among them. bfloat16, which .NET's float
// extends, is held to float's upper half.
public sealed partial class BinaryFloatTests
{
    private const int Seed = 754;
    private const int Draws = 200_000;

    [Fact]
    public void Facts_EachFormat_AreDotNetsConstants()
    {
        Assert.Equal((16, 15), (BinaryFloat<Binary16>.Bits, BinaryFloat<Binary16>.ExponentBias));
        Assert.Equal((32, 127), (BinaryFloat<Binary32>.Bits, BinaryFloat<Binary32>.ExponentBias));
        Assert.Equal((64, 1023), (BinaryFloat<Binary64>.Bits, BinaryFloat<Binary64>.ExponentBias));
        Assert.Equal((16, 127), (BinaryFloat<BrainFloat16>.Bits, BinaryFloat<BrainFloat16>.ExponentBias));

        Assert.Equal(((double)Half.MaxValue, (double)Half.Epsilon), (BinaryFloat<Binary16>.Largest, BinaryFloat<Binary16>.SmallestSubnormal));
        Assert.Equal((float.MaxValue, float.Epsilon), (BinaryFloat<Binary32>.Largest, BinaryFloat<Binary32>.SmallestSubnormal));
        Assert.Equal((double.MaxValue, double.Epsilon), (BinaryFloat<Binary64>.Largest, BinaryFloat<Binary64>.SmallestSubnormal));

        Assert.Equal((double)(Half.BitIncrement(Half.One) - Half.One), BinaryFloat<Binary16>.MachineEpsilon);
        Assert.Equal((double)(MathF.BitIncrement(1) - 1), BinaryFloat<Binary32>.MachineEpsilon);
        Assert.Equal(Binary64.MachineEpsilon, BinaryFloat<Binary64>.MachineEpsilon);
        Assert.Equal(1.17549435E-38f, (float)BinaryFloat<Binary32>.SmallestNormal);
        Assert.Equal(6.103515625E-05, BinaryFloat<Binary16>.SmallestNormal);
    }

    [Fact]
    public void Binary16_EveryEncoding_IsDotNetsHalf()
    {
        for (var encoding = 0; encoding <= ushort.MaxValue; encoding++)
        {
            var half = BitConverter.UInt16BitsToHalf((ushort)encoding);

            Assert.Equal((double)half, BinaryFloat<Binary16>.Decode((ulong)encoding));
            Assert.Equal(ClassOf(half), BinaryFloat<Binary16>.ClassOf((ulong)encoding));
            Assert.True(Half.IsNaN(half) || BinaryFloat<Binary16>.Encode((double)half) == (ulong)encoding);
        }
    }

    [Fact]
    public void Encode_ToBinary16_RoundsAsDotNetsConversion()
    {
        var random = new Random(Seed);

        for (var draw = 0; draw < Draws; draw++)
        {
            // Twenty steps past each end of the halves' exponents, -24 to 15.
            var value = RandomDouble(random, -44, 35);
            Assert.Equal(BitConverter.HalfToUInt16Bits((Half)value), BinaryFloat<Binary16>.Encode(value));
        }
    }

    [Fact]
    public void Encode_HalfwayBetweenTwoHalves_TakesTheEvenOne()
    {
        for (var encoding = 0; encoding < 0x7BFF; encoding++)
        {
            var (low, high) = (BinaryFloat<Binary16>.Decode((ulong)encoding), BinaryFloat<Binary16>.Decode((ulong)encoding + 1));
            var middle = (low + high) / 2;
            var even = (ulong)(encoding + (encoding & 1));

            Assert.Equal(even, BinaryFloat<Binary16>.Encode(middle));
            Assert.Equal((ulong)encoding, BinaryFloat<Binary16>.Encode(Math.BitDecrement(middle)));
            Assert.Equal((ulong)encoding + 1, BinaryFloat<Binary16>.Encode(Math.BitIncrement(middle)));
        }
    }

    [Fact]
    public void Binary32_RandomEncodingsAndRoundings_AreDotNetsFloat()
    {
        var random = new Random(Seed);

        for (var draw = 0; draw < Draws; draw++)
        {
            var encoding = (uint)random.NextInt64(1L << 32);
            var single = BitConverter.UInt32BitsToSingle(encoding);
            Assert.Equal((double)single, BinaryFloat<Binary32>.Decode(encoding));
            Assert.Equal(ClassOf(single), BinaryFloat<Binary32>.ClassOf(encoding));

            var value = RandomDouble(random, -170, 140);
            Assert.Equal(BitConverter.SingleToUInt32Bits((float)value), BinaryFloat<Binary32>.Encode(value));
        }
    }

    [Fact]
    public void Binary64_RandomEncodings_AreTheDoublesOwn()
    {
        var random = new Random(Seed);

        for (var draw = 0; draw < Draws; draw++)
        {
            var encoding = (ulong)random.NextInt64() ^ ((ulong)random.Next(2) << 63);
            var value = BitConverter.UInt64BitsToDouble(encoding);

            if (!double.IsNaN(value))
            {
                Assert.Equal(encoding, BitConverter.DoubleToUInt64Bits(BinaryFloat<Binary64>.Decode(encoding)));
                Assert.Equal(encoding, BinaryFloat<Binary64>.Encode(value));
            }

            Assert.Equal(ClassOf(value), BinaryFloat<Binary64>.ClassOf(encoding));
        }
    }

    [Fact]
    public void BrainFloat16_EveryEncoding_IsTheFloatItBegins()
    {
        for (var encoding = 0U; encoding <= ushort.MaxValue; encoding++)
        {
            var single = BitConverter.UInt32BitsToSingle(encoding << 16);

            Assert.Equal((double)single, BinaryFloat<BrainFloat16>.Decode(encoding));
            Assert.True(float.IsNaN(single) || BinaryFloat<BrainFloat16>.Encode(single) == encoding);
        }
    }

    [Theory]
    [InlineData(double.PositiveInfinity, 0x7C00UL)]
    [InlineData(double.NegativeInfinity, 0xFC00UL)]
    [InlineData(double.MaxValue, 0x7C00UL)]
    [InlineData(-0.0, 0x8000UL)]
    [InlineData(-double.Epsilon, 0x8000UL)]
    [InlineData(double.NaN, 0x7E00UL)]
    public void Encode_TheEndsOfTheRange_AreTheFormatsOwn(double value, ulong encoding) =>
        Assert.Equal(encoding, BinaryFloat<Binary16>.Encode(value));

    // A double of either sign with any significand, its exponent even over a range.
    private static double RandomDouble(Random random, int from, int to)
    {
        var significand = 1 + random.NextDouble();
        var sign = random.Next(2) == 0 ? 1 : -1;

        return sign * Math.ScaleB(significand, random.Next(from, to));
    }

    private static FloatingPointClass ClassOf<TNumber>(TNumber value)
        where TNumber : System.Numerics.IBinaryFloatingPointIeee754<TNumber>
    {
        var negative = TNumber.IsNegative(value);

        // .NET's one NaN predicate does not part quiet from signaling, so the top fraction bit does.
        return TNumber.IsNaN(value) ? IsQuiet(value) ? FloatingPointClass.QuietNaN : FloatingPointClass.SignalingNaN
            : TNumber.IsInfinity(value) ? negative ? FloatingPointClass.NegativeInfinity : FloatingPointClass.PositiveInfinity
            : TNumber.IsZero(value) ? negative ? FloatingPointClass.NegativeZero : FloatingPointClass.PositiveZero
            : TNumber.IsSubnormal(value) ? negative ? FloatingPointClass.NegativeSubnormal : FloatingPointClass.PositiveSubnormal
            : negative ? FloatingPointClass.NegativeNormal : FloatingPointClass.PositiveNormal;
    }

    private static bool IsQuiet<TNumber>(TNumber value) => value switch
    {
        Half half => (BitConverter.HalfToUInt16Bits(half) & 0x0200) != 0,
        float single => (BitConverter.SingleToUInt32Bits(single) & 0x0040_0000) != 0,
        double number => (BitConverter.DoubleToUInt64Bits(number) & 0x0008_0000_0000_0000) != 0,
        _ => throw new NotSupportedException(),
    };
}
