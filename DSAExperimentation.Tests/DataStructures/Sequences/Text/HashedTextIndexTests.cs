using DSAExperimentation.DataStructures.Capabilities.SubstringIndexes;
using DSAExperimentation.DataStructures.Sequences.Text;

namespace DSAExperimentation.Tests.DataStructures.Sequences.Text;

// HashedTextIndex over "banana": each member once; the substring-index contract tests hold the laws over every text.
public sealed partial class HashedTextIndexTests
{
    private const string Banana = "banana";

    private static readonly int[] AnaStarts = [1, 3];

    [Fact]
    public void HasSubstring_PresentAndAbsent_AnswersBoth() => Assert.Equal((true, false), (new HashedTextIndex(Banana).HasSubstring("nan"), new HashedTextIndex(Banana).HasSubstring("nab")));

    [Fact]
    public void CountOccurrences_OverlappingOccurrences_CountsEach() => Assert.Equal(2, new HashedTextIndex(Banana).CountOccurrences("ana"));

    [Fact]
    public void FindOccurrences_OverlappingOccurrences_FindsEachStart() => Assert.Equal(AnaStarts, new HashedTextIndex(Banana).FindOccurrences("ana"));

    [Fact]
    public void FindLongestRepeat_Banana_IsAna() => Assert.Equal(new SubstringOccurrence(1, 3), new HashedTextIndex(Banana).FindLongestRepeat());
}
