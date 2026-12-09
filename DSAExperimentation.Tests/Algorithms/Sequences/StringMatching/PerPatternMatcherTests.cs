using DSAExperimentation.DataStructures.Capabilities.PatternSets;
using DSAExperimentation.Algorithms.Sequences.StringMatching;

namespace DSAExperimentation.Tests.Algorithms.Sequences.StringMatching;

// PerPatternMatcher, one Z-function search per pattern, over a short text: each member once; the multi-pattern contract suite holds the laws.
public sealed partial class PerPatternMatcherTests
{
    private static readonly string[] Patterns = ["ana", "n"];
    private static readonly PatternMatch[] Matches = [new(1, 0), new(2, 1), new(3, 0), new(4, 1)];

    [Fact]
    public void PatternCount_IsThePatternsGiven() => Assert.Equal(2, new PerPatternMatcher<ZFunctionPatternSearch>(Patterns).PatternCount);

    [Fact]
    public void PatternLength_IsThePatternsLength() => Assert.Equal(3, new PerPatternMatcher<ZFunctionPatternSearch>(Patterns).PatternLength(0));

    [Fact]
    public void FindAll_Banana_IsEveryOccurrenceInOrder() => Assert.Equal(Matches, new PerPatternMatcher<ZFunctionPatternSearch>(Patterns).FindAll("banana"));
}
