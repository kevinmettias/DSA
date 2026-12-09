using DSAExperimentation.DataStructures.Sequences.Text;

namespace DSAExperimentation.Tests.DataStructures.Sequences.Text;

// The hashed common prefix finds the longest agreeing length by binary search; a suffix shares all of itself with
// itself. The contract suite holds the rest.
public sealed partial class HashedCommonPrefixTests
{
    [Fact]
    public void LongestCommonPrefix_TwoRepeats_IsTheRepeatsLength() => Assert.Equal(3, new HashedCommonPrefix("abcxabcy").LongestCommonPrefix(0, 4));

    [Fact]
    public void LongestCommonPrefix_ASuffixWithItself_IsItsLength() => Assert.Equal(2, new HashedCommonPrefix("abcd").LongestCommonPrefix(2, 2));

    [Fact]
    public void Length_IsTheTextsLength() => Assert.Equal(4, new HashedCommonPrefix("abcd").Length);
}
