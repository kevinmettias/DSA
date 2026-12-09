using DSAExperimentation.Algorithms.Sequences.StringMatching;
using DSAExperimentation.DataStructures.Graphs.Automata;
using DSAExperimentation.DataStructures.Sequences.Text;

namespace DSAExperimentation.Tests.Algorithms.Sequences.StringMatching;

// LC 1065's two examples answered alike by four matchers: overlapping words reported at every place, pairs ordered by
// start and then by end, and a pattern given twice reported once.
public sealed partial class PatternSetReadingsTests
{
    private const string StoryText = "thestoryofleetcodeandme";
    private const string Ababa = "ababa";

    private static readonly string[] StoryWords = ["story", "fleet", "leetcode"];
    private static readonly (int Start, int End)[] StoryPairs = [(3, 7), (9, 13), (10, 17)];
    private static readonly string[] AbaWords = ["aba", "ab", "aba"];
    private static readonly (int Start, int End)[] AbaPairs = [(0, 1), (0, 2), (2, 3), (2, 4)];

    [Fact]
    public void IndexPairsOf_TheFirstExample_IsEachWordsPlace() => Assert.All(UnderEveryArm(StoryWords, StoryText), pairs => Assert.Equal(StoryPairs, pairs));

    [Fact]
    public void IndexPairsOf_OverlappingAndRepeatedWords_IsEachPairOnceInOrder() => Assert.All(UnderEveryArm(AbaWords, Ababa), pairs => Assert.Equal(AbaPairs, pairs));

    private static (int Start, int End)[][] UnderEveryArm(string[] words, string text) =>
    [
        PatternSetReadings.IndexPairsOf(new AhoCorasick(words), text),
        PatternSetReadings.IndexPairsOf(new PerPatternMatcher<PrefixFunctionPatternSearch>(words), text),
        PatternSetReadings.IndexPairsOf(new LengthBucketMatcher(words), text),
        PatternSetReadings.IndexPairsOf(new NaivePatternMatcher(words), text),
    ];
}
