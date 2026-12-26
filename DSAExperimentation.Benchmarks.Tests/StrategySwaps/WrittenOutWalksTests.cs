using DSAExperimentation.Experiments.Families.Folding;

namespace DSAExperimentation.Benchmarks.Tests.StrategySwaps;

// The loops that a program wrote for int, against the same quantities from a list of everything there is to add up: every way
// to write a number as a row of steps, and every set of values no two of which stand side by side.
public sealed class WrittenOutWalksTests
{
    private const int Farthest = 10;
    private const int LongestRow = 5;
    private static readonly int[] Values = [-2, 0, 3, 5];

    [Fact]
    public void Ways_ToEveryPlace_AreAsManyAsTheListHas()
    {
        foreach (var place in Enumerable.Range(0, Farthest + 1))
        {
            Assert.Equal(Walks(place, 2).Count(), WrittenOutWalks.WaysInStepsOfUpToTwo(place));
            Assert.Equal(Walks(place, 3).Count(), WrittenOutWalks.WaysInStepsOfUpToThree(place));
        }
    }

    [Fact]
    public void GreatestSum_OfEveryShortRow_IsTheGreatestOfAllChoices()
    {
        foreach (var row in Enumerable.Range(0, LongestRow + 1).SelectMany(Rows))
        {
            var choices = Enumerable.Range(0, 1 << row.Length).Where(choice => (choice & (choice << 1)) == 0);

            Assert.Equal(
                choices.Max(choice => row.Where((_, place) => ((choice >> place) & 1) == 1).Sum()),
                WrittenOutWalks.GreatestSumWithoutNeighbors(row));
        }
    }

    private static IEnumerable<int[]> Walks(int place, int longest) =>
        place == 0
            ? [[]]
            : from length in Enumerable.Range(1, Math.Min(place, longest)) from walk in Walks(place - length, longest) select (int[])[.. walk, length];

    private static IEnumerable<int[]> Rows(int length) =>
        length == 0 ? [[]] : from row in Rows(length - 1) from value in Values select (int[])[.. row, value];
}
