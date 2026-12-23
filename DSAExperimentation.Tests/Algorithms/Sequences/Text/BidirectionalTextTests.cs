using DSAExperimentation.Algorithms.Sequences.Text;

namespace DSAExperimentation.Tests.Algorithms.Sequences.Text;

// The bidi reordering core: LTR text unchanged, RTL runs reversed, numbers kept, and RTL paragraph
// ordering.
public sealed class BidirectionalTextTests
{
    private const string Hebrew = "\u05D0\u05D1\u05D2";
    private const string HebrewReversed = "\u05D2\u05D1\u05D0";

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

    [Fact]
    public void Reorder_ReversesRtlRunsAndPreservesLtrText()
    {
        Assert.Equal("abc", BidirectionalText.Reorder("abc"));
        Assert.Equal(HebrewReversed, BidirectionalText.Reorder(Hebrew));
        Assert.Equal($"abc {HebrewReversed} 123", BidirectionalText.Reorder($"abc {Hebrew} 123"));
        Assert.Equal($"abc {HebrewReversed}", BidirectionalText.Reorder($"{Hebrew} abc", BidiBaseDirection.RightToLeft));
    }
}
