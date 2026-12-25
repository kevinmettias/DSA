using DSAExperimentation.Transformations.Codes.Linear;

namespace DSAExperimentation.Tests.Transformations.Codes.Linear;

public sealed class ReedSolomonTests
{
    [Fact]
    public void Encode_EvaluatesPolynomialAtSixPoints()
    {
        Assert.Equal([1, 3, 0, 2, 5, 5], ReedSolomon.Encode([1, 2, 3, 4]));
    }

    [Fact]
    public void Decode_CorrectsASingleError()
    {
        var codeword = ReedSolomon.Encode([1, 2, 3, 4]);
        codeword[2] = 4;

        var decoded = ReedSolomon.Decode(codeword);
        Assert.NotNull(decoded);
        Assert.Equal([1, 2, 3, 4], decoded!);
    }

    [Fact]
    public void Encode_RejectsWrongLength()
    {
        Assert.Throws<ArgumentException>(() => ReedSolomon.Encode([1, 2]));
    }
}
