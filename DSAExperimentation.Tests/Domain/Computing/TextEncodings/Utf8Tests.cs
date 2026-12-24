using DSAExperimentation.Domain.Computing.TextEncodings;

namespace DSAExperimentation.Tests.Domain.Computing.TextEncodings;

// The Unicode Standard's own examples (table 3-8): what one read passes over when the bytes begin with
// no character; the boundaries of the four forms; and which bytes continue one.
public sealed partial class Utf8Tests
{
    [Theory]
    [InlineData(0x00, 1)]
    [InlineData(0x7F, 1)]
    [InlineData(0x80, 2)]
    [InlineData(0x7FF, 2)]
    [InlineData(0x800, 3)]
    [InlineData(0xD7FF, 3)]
    [InlineData(0xE000, 3)]
    [InlineData(0xFFFF, 3)]
    [InlineData(0x10000, 4)]
    [InlineData(0x10FFFF, 4)]
    [InlineData(0xD800, 0)]
    [InlineData(0xDFFF, 0)]
    [InlineData(0x110000, 0)]
    [InlineData(-1, 0)]
    public void Write_TheEndsOfEachForm_TakeItsBytes(int scalar, int length) =>
        Assert.Equal(length, Utf8.Write(scalar, new byte[Utf8.MostBytes]));

    [Theory]
    [InlineData(new byte[] { 0xC0, 0xAF }, 1)]
    [InlineData(new byte[] { 0xE0, 0x80, 0xBF }, 1)]
    [InlineData(new byte[] { 0xF0, 0x81, 0x82 }, 1)]
    [InlineData(new byte[] { 0xED, 0xA0, 0x80 }, 1)]
    [InlineData(new byte[] { 0xF4, 0x91, 0x92, 0x93 }, 1)]
    [InlineData(new byte[] { 0xE1, 0x80, 0xE2 }, 2)]
    [InlineData(new byte[] { 0xF0, 0x91, 0x92, 0xF1 }, 3)]
    [InlineData(new byte[] { 0xF1, 0xBF, 0x41 }, 2)]
    [InlineData(new byte[] { 0xBF, 0xBF }, 1)]
    [InlineData(new byte[] { 0xFF }, 1)]
    public void TryRead_AnIllFormedStart_PassesOverItsLongestBeginning(byte[] bytes, int passed)
    {
        Assert.False(Utf8.TryRead(bytes, out var scalar, out var length));
        Assert.Equal((UnicodeScalars.Replacement, passed), (scalar, length));
    }

    [Fact]
    public void IsContinuing_OnlyTheBytesFrom80ToBF()
    {
        Assert.Equal(Enumerable.Range(0x80, 0x40), Enumerable.Range(0, 256).Where(value => Utf8.IsContinuing((byte)value)));
    }
}
