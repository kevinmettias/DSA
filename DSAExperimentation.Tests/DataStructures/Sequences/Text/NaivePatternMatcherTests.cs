using DSAExperimentation.DataStructures.Capabilities.PatternSets;
using DSAExperimentation.DataStructures.Sequences.Text;

namespace DSAExperimentation.Tests.DataStructures.Sequences.Text;

// NaivePatternMatcher, every pattern compared at every position, over a short text: each member once; the multi-pattern contract suite holds the laws.
public sealed partial class NaivePatternMatcherTests
{
    private static readonly string[] Patterns = ["ana", "n"];
    private static readonly PatternMatch[] Matches = [new(1, 0), new(2, 1), new(3, 0), new(4, 1)];

    [Fact]
    public void PatternCount_IsThePatternsGiven() => Assert.Equal(2, new NaivePatternMatcher(Patterns).PatternCount);

    [Fact]
    public void PatternLength_IsThePatternsLength() => Assert.Equal(3, new NaivePatternMatcher(Patterns).PatternLength(0));

    [Fact]
    public void FindAll_Banana_IsEveryOccurrenceInOrder() => Assert.Equal(Matches, new NaivePatternMatcher(Patterns).FindAll("banana"));
}
