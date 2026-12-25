using System.Numerics;
using DSAExperimentation.Values.Numbers.Integers;

namespace DSAExperimentation.Tests.Values.Numbers.Integers;

public sealed partial class LeastResidueTests
{
    // Every 8-bit value with every modulus an 8-bit integer can hold, against the definition: from 0 up to the modulus,
    // and a multiple of it away from the value. A modulus above 64 is where (value % modulus + modulus) leaves the type.
    [Fact]
    public void Of_EveryByteAndEveryModulus_IsTheOneNumberInRangeAMultipleAway()
    {
        for (var modulus = 1; modulus <= sbyte.MaxValue; modulus++)
        {
            for (var value = (int)sbyte.MinValue; value <= sbyte.MaxValue; value++)
            {
                var residue = LeastResidue.Of((sbyte)value, (sbyte)modulus);

                Assert.InRange(residue, 0, modulus - 1);
                Assert.Equal(0, (value - residue) % modulus);
            }
        }
    }

    [Fact]
    public void Of_AModulusNearTheEndOfTheType_DoesNotOverflow()
    {
        Assert.Equal(long.MaxValue - 1, LeastResidue.Of(-1L, long.MaxValue));
        Assert.Equal(long.MaxValue - 1, LeastResidue.Of(long.MaxValue - 1, long.MaxValue));
        Assert.Equal(new BigInteger(4), LeastResidue.Of(BigInteger.MinusOne, 5));
    }

    [Fact]
    public void Of_AModulusOfZero_IsRefused() => Assert.Throws<DivideByZeroException>(() => LeastResidue.Of(3, 0));
}
