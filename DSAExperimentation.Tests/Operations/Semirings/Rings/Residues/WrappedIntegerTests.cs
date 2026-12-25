using System.Numerics;
using DSAExperimentation.Operations.Semirings.Rings.Residues;

namespace DSAExperimentation.Tests.Operations.Semirings.Rings.Residues;

// Every pair of words of a few bits, against the same operation on integers of any size taken around afterwards.
public sealed class WrappedIntegerTests
{
    [Fact]
    public void Operations_OnEveryPairOfNarrowWords_AreTheIntegersTakenAround()
    {
        AssertEveryPair<OneBit>();
        AssertEveryPair<FourBits>();
    }

    [Fact]
    public void Operations_AtTheEndsOfALong_AreTheIntegersTakenAround()
    {
        long[] ends = [long.MinValue, long.MinValue + 1, -1, 0, 1, long.MaxValue];
        Assert.All(ends, left => Assert.All(ends, right => AssertPair<SixtyFourBits>(left, right)));
    }

    // 4 · 4 goes around to 0 in four bits.
    [Fact]
    public void Divide_DoesNotUndoAProductThatWentAround() =>
        Assert.Equal(0, WrappedInteger<FourBits>.Divide(WrappedInteger<FourBits>.Multiply(4, 4), 4));

    private static void AssertEveryPair<TWidth>()
        where TWidth : struct, IWordWidth
    {
        var half = 1 << (TWidth.Bits - 1);
        for (var left = -half; left < half; left++)
        {
            for (var right = -half; right < half; right++)
            {
                AssertPair<TWidth>(left, right);
            }
        }
    }

    private static void AssertPair<TWidth>(long left, long right)
        where TWidth : struct, IWordWidth
    {
        Assert.Equal(Around<TWidth>((BigInteger)left + right), WrappedInteger<TWidth>.Add(left, right));
        Assert.Equal(Around<TWidth>((BigInteger)left - right), WrappedInteger<TWidth>.Subtract(left, right));
        Assert.Equal(Around<TWidth>((BigInteger)left * right), WrappedInteger<TWidth>.Multiply(left, right));
        if (right == 0)
        {
            Assert.Throws<DivideByZeroException>(() => WrappedInteger<TWidth>.Divide(left, right));
        }
        else
        {
            Assert.Equal(Around<TWidth>((BigInteger)left / right), WrappedInteger<TWidth>.Divide(left, right));
        }
    }

    // The integer from −2^(w−1) up to 2^(w−1) − 1 that is a multiple of 2^w away.
    private static long Around<TWidth>(BigInteger value)
        where TWidth : struct, IWordWidth
    {
        var (words, half) = (BigInteger.One << TWidth.Bits, BigInteger.One << (TWidth.Bits - 1));
        var residue = BigInteger.Remainder(BigInteger.Remainder(value + half, words) + words, words);
        return (long)(residue - half);
    }

    private readonly struct OneBit : IWordWidth
    {
        public static int Bits => 1;
    }

    private readonly struct FourBits : IWordWidth
    {
        public static int Bits => 4;
    }

    private readonly struct SixtyFourBits : IWordWidth
    {
        public static int Bits => 64;
    }
}
