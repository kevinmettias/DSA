using DSAExperimentation.Domain.Mathematics.Algebra.LinearCode;

namespace DSAExperimentation.Tests.Domain.Mathematics.Algebra.LinearCode;

public sealed class AdvancedCodesTests
{
    [Fact]
    public void Bch15Code_HasDistanceFiveAndCorrectsTwoErrors()
    {
        Assert.Equal(5, Bch15Code.MinimumDistance());

        var codeword = Bch15Code.Encode(89);
        var corrupted = codeword ^ (1 << 2) ^ (1 << 11);
        Assert.Equal(89, Bch15Code.Decode(corrupted));
        Assert.Equal(89, Bch15Code.Decode(codeword));
    }

    [Fact]
    public void Bch15Code_RejectsOutOfRangeInputs()
    {
        Assert.Throws<ArgumentOutOfRangeException>(() => Bch15Code.Encode(128));
        Assert.Throws<ArgumentOutOfRangeException>(() => Bch15Code.Decode(-1));
    }

    [Fact]
    public void LdpcCode_CorrectsASingleBitError()
    {
        var checks = new[]
        {
            new[] { 0, 1 }, new[] { 1, 2 }, new[] { 0, 2 },
            new[] { 3, 4 }, new[] { 4, 5 }, new[] { 3, 5 },
            new[] { 6, 7 }, new[] { 7, 8 }, new[] { 6, 8 },
        };
        var code = new LdpcCode(9, checks);
        var codeword = new[] { 1, 1, 1, 0, 0, 0, 1, 1, 1 };
        var received = new[] { 1, 0, 1, 0, 0, 0, 1, 1, 1 };

        Assert.True(code.IsCodeword(codeword));
        Assert.False(code.IsCodeword(received));
        Assert.Equal(codeword, code.DecodeBitFlipping(received));
    }

    [Fact]
    public void TurboCode_DecodesCleanAndSingleChannelError()
    {
        var data = new[] { 1, 0, 1, 1, 0 };
        var codeword = TurboCode.Encode(data);
        var llrs = codeword.Select(bit => bit == 1 ? 4.0 : -4.0).ToArray();

        Assert.Equal(data, TurboCode.DecodeBpsk(llrs, data.Length));
        llrs[2] = -llrs[2];
        Assert.Equal(data, TurboCode.DecodeBpsk(llrs, data.Length));
    }
}
