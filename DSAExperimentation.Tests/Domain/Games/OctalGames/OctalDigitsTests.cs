using DSAExperimentation.Domain.Games.OctalGames;

namespace DSAExperimentation.Tests.Domain.Games.OctalGames;

// A digit's bit j allows leaving j heaps, so the three bits read as numbers are 1, 2 and 4, and no
// octal digit allows three heaps or more.
public sealed partial class OctalDigitsTests
{
    [Fact]
    public void Bits_ReadAsTheOctalDigitsOneTwoAndFour()
    {
        Assert.Equal(0, (int)OctalDigit.None);
        Assert.Equal(1, (int)OctalDigit.LeavesNoHeap);
        Assert.Equal(2, (int)OctalDigit.LeavesOneHeap);
        Assert.Equal(4, (int)OctalDigit.LeavesTwoHeaps);
        Assert.Equal(7, (int)OctalDigit.AnyRemainder);
    }

    [Theory]
    [InlineData(3, 0, true)]
    [InlineData(3, 1, true)]
    [InlineData(3, 2, false)]
    [InlineData(4, 0, false)]
    [InlineData(4, 2, true)]
    [InlineData(6, 0, false)]
    [InlineData(6, 1, true)]
    [InlineData(7, 2, true)]
    [InlineData(0, 0, false)]
    public void Allows_ReadsTheDigitsBitForTheHeapsLeft(int digit, int heapsLeft, bool expected) =>
        Assert.Equal(expected, ((OctalDigit)digit).Allows(heapsLeft));

    [Theory]
    [InlineData(-1)]
    [InlineData(3)]
    [InlineData(31)]
    public void Allows_RefusesAHeapCountNoOctalDigitHasABitFor(int heapsLeft) =>
        Assert.False(((OctalDigit)(-1)).Allows(heapsLeft));
}
