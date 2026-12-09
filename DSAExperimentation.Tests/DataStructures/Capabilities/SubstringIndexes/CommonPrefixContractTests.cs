using DSAExperimentation.DataStructures.Capabilities.SubstringIndexes;

namespace DSAExperimentation.Tests.DataStructures.Capabilities.SubstringIndexes;

// The common-prefix laws (ICommonPrefixQueries; program S), held by every implementation - the suffix array under
// either range minimum, the rolling hash and the direct comparison - over seeded texts of a two-letter alphabet,
// rich in long repeats, against a direct count at every pair of positions; a position outside the text is refused.
public abstract class CommonPrefixContractTests<TQueries>
    where TQueries : ICommonPrefixQueries
{
    private const int Seed = 2026;
    private const int Texts = 25;
    private const int LongestText = 40;

    [Fact]
    public void LongestCommonPrefix_EveryPairOfPositions_IsTheDirectCount()
    {
        var random = new Random(Seed);

        for (var trial = 0; trial < Texts; trial++)
        {
            var text = new string([.. Enumerable.Range(0, random.Next(1, LongestText)).Select(_ => (char)('a' + random.Next(2)))]);
            var queries = Create(text);

            for (var first = 0; first < text.Length; first++)
            {
                for (var second = 0; second < text.Length; second++)
                {
                    Assert.Equal(Shared(text, first, second), queries.LongestCommonPrefix(first, second));
                }
            }
        }
    }

    [Fact]
    public void Length_IsTheTextsLength() => Assert.Equal(4, Create("abab").Length);

    [Fact]
    public void LongestCommonPrefix_APositionPastTheText_IsRefused() =>
        Assert.Throws<ArgumentOutOfRangeException>(() => Create("abab").LongestCommonPrefix(0, 4));

    // The implementation under test over a text.
    protected abstract TQueries Create(string text);

    private static int Shared(string text, int first, int second) =>
        Enumerable.Range(0, text.Length - Math.Max(first, second)).TakeWhile(offset => text[first + offset] == text[second + offset]).Count();
}
