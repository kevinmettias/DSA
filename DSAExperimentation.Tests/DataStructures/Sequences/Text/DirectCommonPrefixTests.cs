using DSAExperimentation.DataStructures.Sequences.Text;

namespace DSAExperimentation.Tests.DataStructures.Sequences.Text;

// The direct common prefix compares until the suffixes differ or one ends. The contract suite holds the rest.
public sealed partial class DirectCommonPrefixTests
{
    [Fact]
    public void LongestCommonPrefix_TwoRepeats_IsTheRepeatsLength() => Assert.Equal(3, new DirectCommonPrefix("abcxabcy").LongestCommonPrefix(0, 4));

    [Fact]
    public void LongestCommonPrefix_TheShorterSuffixEndsFirst_IsItsLength() => Assert.Equal(1, new DirectCommonPrefix("aaaa").LongestCommonPrefix(0, 3));

    [Fact]
    public void Length_IsTheTextsLength() => Assert.Equal(4, new DirectCommonPrefix("abcd").Length);
}
