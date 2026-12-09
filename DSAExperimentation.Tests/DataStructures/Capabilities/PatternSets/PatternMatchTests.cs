using DSAExperimentation.DataStructures.Capabilities.PatternSets;

namespace DSAExperimentation.Tests.DataStructures.Capabilities.PatternSets;

// The contract's order: the start decides, and the pattern index only between occurrences at one start.
public sealed partial class PatternMatchTests
{
    [Fact]
    public void CompareByStartThenPattern_ReadsTheStartFirst() =>
        Assert.Equal(
            (-1, 1, 0),
            (Math.Sign(PatternMatch.CompareByStartThenPattern(new(1, 9), new(2, 0))),
             Math.Sign(PatternMatch.CompareByStartThenPattern(new(3, 2), new(3, 1))),
             PatternMatch.CompareByStartThenPattern(new(4, 4), new(4, 4))));
}
