using DSAExperimentation.Domain.Mathematics.Algebra.Representations;

namespace DSAExperimentation.Tests.Domain.Mathematics.Algebra.Representations;

public sealed class BitFlipCodeTests
{
    [Fact]
    public void BitFlipCode_SyndromesAndCorrectsSingleBitFlips()
    {
        Assert.Equal([0, 0], BitFlipCode.Syndrome(BitFlipCode.Encode(true)));
        Assert.Equal([1, 0], BitFlipCode.Syndrome([false, true, true]));
        Assert.Equal([0, 1], BitFlipCode.Syndrome([true, true, false]));

        foreach (var logical in new[] { false, true })
        {
            var encoded = BitFlipCode.Encode(logical);
            Assert.Equal(logical, BitFlipCode.Decode(encoded));
            if (logical)
            {
                Assert.True(BitFlipCode.Decode([false, true, true]));
                Assert.True(BitFlipCode.Decode([true, false, true]));
            }
            else
            {
                Assert.False(BitFlipCode.Decode([true, false, false]));
                Assert.False(BitFlipCode.Decode([false, true, false]));
            }
        }
    }
}
