using DSAExperimentation.Products.Sequences.Decoding;

namespace DSAExperimentation.Tests.Products.Sequences.Decoding;

// The reader over an alphabet of one-letter symbols and one two-letter one: counts multiply along the groups a symbol
// is nested in and add across its occurrences, and every malformed text is refused.
public sealed partial class RepeatedGroupsTests
{
    private const int DeepNesting = 100_000;

    // A text, then its symbols in order, each with its count.
    public static TheoryData<string, string[]> WellFormedTexts { get; } = new()
    {
        { "", [] },
        { "a", ["a1"] },
        { "ab2a3", ["a4", "b2"] },
        { "a(bc2)3", ["a1", "b3", "c6"] },
        { "((a2b)2c)3a", ["a13", "b6", "c3"] },
        { "ch2h", ["ch2", "h1"] },
        { "(a)0", ["a0"] },
        { "()5", [] },
    };

    public static TheoryData<string> MalformedTexts { get; } = ["(a", "a)", "a)(b", "2a", "a-b"];

    public static TheoryData<string> TextsCountingPastAnInt { get; } = ["a99999999999", "(a65536)65536", "a2147483647a"];

    [Theory]
    [MemberData(nameof(WellFormedTexts))]
    public void Count_AWellFormedText_MultipliesNestedCountsAndAddsRepeatedOnes(string text, string[] expected) =>
        Assert.Equal(expected, Written(RepeatedGroups.Count<Letters>(text)));

    [Theory]
    [MemberData(nameof(MalformedTexts))]
    public void Count_AMalformedText_Throws(string text) =>
        Assert.Throws<FormatException>(() => RepeatedGroups.Count<Letters>(text));

    [Theory]
    [MemberData(nameof(TextsCountingPastAnInt))]
    public void Count_ACountPastAnInt_Throws(string text) =>
        Assert.Throws<OverflowException>(() => RepeatedGroups.Count<Letters>(text));

    [Fact]
    public void Count_DeeplyNestedGroups_AreNotBoundedByTheCallStack()
    {
        var (opened, closed) = (new string('(', DeepNesting), new string(')', DeepNesting));

        Assert.Equal(["a1"], Written(RepeatedGroups.Count<Letters>($"{opened}a{closed}")));
    }

    private static string[] Written(Dictionary<string, int> counts) =>
        [.. counts.OrderBy(entry => entry.Key, StringComparer.Ordinal).Select(entry => $"{entry.Key}{entry.Value}")];

    // The letters a to h, and ch, which is read whole.
    private readonly struct Letters : ISymbolLexer
    {
        public static int LengthOfSymbolAt(ReadOnlySpan<char> text)
        {
            if (text.StartsWith("ch"))
            {
                return 2;
            }

            return text[0] is >= 'a' and <= 'h' ? 1 : 0;
        }
    }
}
