using DSAExperimentation.Algorithms.Sequences.Text;

namespace DSAExperimentation.Tests.Algorithms.Sequences.Text;

// The expected orders are worked out by hand from the rules of UAX #9 named beside them.
public sealed class BidirectionalTextTests
{
    private const string Hebrew = "\u05D0\u05D1\u05D2";
    private const string HebrewReversed = "\u05D2\u05D1\u05D0";
    private const string Arabic = "\u0627\u0628";
    private const string ArabicReversed = "\u0628\u0627";

    [Fact]
    public void Classify_RecognizesHebrewArabicAndDigits()
    {
        Assert.Equal(BidiCharacterClass.RightToLeft, BidirectionalText.Classify('\u05D0'));
        Assert.Equal(BidiCharacterClass.ArabicLetter, BidirectionalText.Classify('\u0627'));
        Assert.Equal(BidiCharacterClass.EuropeanNumber, BidirectionalText.Classify('7'));
        Assert.Equal(BidiCharacterClass.ArabicNumber, BidirectionalText.Classify('\u0663'));
        Assert.Equal(BidiCharacterClass.LeftToRight, BidirectionalText.Classify('a'));
        Assert.Equal(BidiCharacterClass.Neutral, BidirectionalText.Classify(' '));
    }

    // The bidi classes of Unicode 16.0 as Python's unicodedata lists them, one letter for each character:
    // A for AL, E for EN, N for AN, s for ES, t for ET, c for CS, m for NSM, - for the neutral classes and
    // ? for an unassigned character.
    [Theory]
    [InlineData(
        0x0020,
        "---ttt-----scsccEEEEEEEEEEc------LLLLLLLLLLLLLLLLLLLLLLLLLL-----"
            + "-LLLLLLLLLLLLLLLLLLLLLLLLLL-----")]
    [InlineData(
        0x00A0,
        "c-tttt----L-----ttEE-L---EL-----LLLLLLLLLLLLLLLLLLLLLLL-LLLLLLLL"
            + "LLLLLLLLLLLLLLLLLLLLLLL-LLLLLLLL")]
    [InlineData(
        0x0590,
        "?mmmmmmmmmmmmmmmmmmmmmmmmmmmmmmmmmmmmmmmmmmmmmRmRmmRmmRm????????"
            + "RRRRRRRRRRRRRRRRRRRRRRRRRRR????RRRRRR???????????")]
    [InlineData(
        0x0600,
        "NNNNNN--AttAcA--mmmmmmmmmmmAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAA"
            + "AAAAAAAAAAAmmmmmmmmmmmmmmmmmmmmmNNNNNNNNNNtNNAAAmAAAAAAAAAAAAAAA")]
    [InlineData(
        0x0680,
        "AAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAA"
            + "AAAAAAAAAAAAAAAAAAAAAAmmmmmmmN-mmmmmmAAmm-mmmmAAEEEEEEEEEEAAAAAA")]
    public void Classify_MatchesTheUnicodeCharacterDatabase(int first, string classes)
    {
        const string letters = "LRAEN-stcm";

        for (var offset = 0; offset < classes.Length; offset++)
        {
            if (classes[offset] != '?')
            {
                var actual = letters[(int)BidirectionalText.Classify((char)(first + offset))];
                Assert.True(classes[offset] == actual, $"U+{first + offset:X4} is {classes[offset]}, not {actual}.");
            }
        }
    }

    [Fact]
    public void Reorder_ReversesRtlRunsAndPreservesLtrText()
    {
        Assert.Equal(string.Empty, BidirectionalText.Reorder(string.Empty));
        Assert.Equal("abc", BidirectionalText.Reorder("abc"));
        Assert.Equal(HebrewReversed, BidirectionalText.Reorder(Hebrew));
        Assert.Equal($"abc {HebrewReversed}", BidirectionalText.Reorder($"{Hebrew} abc", BidiBaseDirection.RightToLeft));
    }

    // W7 leaves a number after Hebrew alone, N1 counts it as right-to-left, and I1 puts it on level 2: the
    // Hebrew, the space and the number are reversed as one run with the digits kept in order.
    [Fact]
    public void Reorder_PutsANumberAfterHebrewToItsLeft()
    {
        Assert.Equal($"abc 123 {HebrewReversed}", BidirectionalText.Reorder($"abc {Hebrew} 123"));
        Assert.Equal($"123 {HebrewReversed} abc", BidirectionalText.Reorder($"{Hebrew} 123 abc"));
        Assert.Equal(
            $"abc 12 {HebrewReversed}", BidirectionalText.Reorder($"{Hebrew} 12 abc", BidiBaseDirection.RightToLeft));
    }

    // W7: after a Latin letter the number belongs to the Latin text.
    [Fact]
    public void Reorder_KeepsANumberAfterLatinInPlace() =>
        Assert.Equal($"abc 123 {HebrewReversed}", BidirectionalText.Reorder($"abc 123 {Hebrew}"));

    // W4 and W5 join the comma, the full stop and the percent sign to the number they stand in.
    [Fact]
    public void Reorder_KeepsTheSignsOfANumberWithIt() =>
        Assert.Equal($"1,234.5% {HebrewReversed}", BidirectionalText.Reorder($"{Hebrew} 1,234.5%"));

    // W2 makes digits after an Arabic letter Arabic numbers. W4 joins those over a comma but not over a plus
    // sign, so the two terms of the sum change places after Arabic and keep them after Hebrew.
    [Fact]
    public void Reorder_TreatsDigitsAfterArabicAsArabicNumbers()
    {
        Assert.Equal($"1,2 {ArabicReversed}", BidirectionalText.Reorder($"{Arabic} 1,2"));
        Assert.Equal($"2+1 {ArabicReversed}", BidirectionalText.Reorder($"{Arabic} 1+2"));
        Assert.Equal($"1+2 {HebrewReversed}", BidirectionalText.Reorder($"{Hebrew} 1+2"));
    }

    // L1: a tab keeps the paragraph's level, and so does the space at the end of a line.
    [Fact]
    public void Reorder_KeepsTabsAndTrailingSpaceAtTheBaseLevel()
    {
        Assert.Equal($"{HebrewReversed}\t{ArabicReversed}", BidirectionalText.Reorder($"{Hebrew}\t{Arabic}"));
        Assert.Equal($"{HebrewReversed} \t{ArabicReversed}", BidirectionalText.Reorder($"{Hebrew} \t{Arabic}"));
        Assert.Equal("  abc", BidirectionalText.Reorder("abc  ", BidiBaseDirection.RightToLeft));
    }

    [Fact]
    public void Reorder_KeepsSurrogatePairsWhole() =>
        Assert.Equal(
            "\u05D1\U0001F600\U0001F601\u05D0", BidirectionalText.Reorder("\u05D0\U0001F601\U0001F600\u05D1"));
}
