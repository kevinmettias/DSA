using DSAExperimentation.Operations.Semirings;
using DSAExperimentation.Recursion.Recurrences;
using DSAExperimentation.Relations.Graphs.Acyclic.Folding.PathSums;
using DSAExperimentation.Relations.Graphs.Lines;

namespace DSAExperimentation.Tests.Recursion.Recurrences;

using Line = LineOfSteps<int, WalkSumRecurrenceTests.Uneven>;
using Steps = StepsBack<int, WalkSumRecurrenceTests.Uneven>;

// Every way to walk to a place is a list of step lengths that add up to it. The sums are held to that list, with weights that
// tell every place and length apart, and whatever works the recurrence out has to give the same.
public sealed class WalkSumRecurrenceTests
{
    private const int Farthest = 8;

    [Fact]
    public void Walks_AlongALine_AreSummedOverEveryListOfSteps()
    {
        foreach (var longest in Enumerable.Range(1, 4))
        {
            foreach (var place in Enumerable.Range(0, Farthest + 1))
            {
                AssertSum<PlusTimes<int>>(longest, place, weights => weights.Aggregate(1, (product, weight) => product * weight), Enumerable.Sum);
                AssertSum<MaxPlus<int>>(longest, place, Enumerable.Sum, Enumerable.Max);
                AssertSum<MinPlus<int>>(longest, place, Enumerable.Sum, Enumerable.Min);
            }
        }
    }

    [Fact]
    public void Walks_OfFreeSteps_AreCounted() =>
        Assert.Equal([1, 1, 2, 4, 7, 13], Enumerable.Range(0, 6).Select(place => LineWalks.To<PlusTimes<int>, int, FreeSteps<int, PlusTimes<int>>>(new(3), place)));

    // A list may leave lengths out and have one twice, and its steps may be longer than the whole line.
    [Fact]
    public void Walks_InStepsOfAList_AreSummedOverEveryWayToTakeThem()
    {
        int[][] lists = [[], [3], [2, 2, 5], [1, 3, 4, 40]];

        foreach (var lengths in lists)
        {
            foreach (var place in Enumerable.Range(0, Farthest + 1))
            {
                var steps = new UnevenList(lengths);
                var walks = ListedWalks(place, lengths).Select(walk => walk.Select(step => steps.Of(step.Place, step.Step)).ToArray()).ToArray();

                Assert.Equal(walks.Sum(weights => weights.Aggregate(1, (product, weight) => product * weight)), LineWalks.ToByList<PlusTimes<int>, int, UnevenList>(steps, place));
                Assert.Equal(walks.Length > 0 ? walks.Min(Enumerable.Sum) : CheckedMinPlus<int>.Zero, LineWalks.ToByList<CheckedMinPlus<int>, int, UnevenList>(steps, place));
            }
        }
    }

    // The beginning has no edges, but a walk that gets there has not ended where it may, so it does not count.
    [Fact]
    public void Walks_ThatRunOutOfEdgesBeforeAnEnd_AreNotCounted()
    {
        const int end = 2;

        foreach (var place in Enumerable.Range(0, Farthest + 1))
        {
            var recurrence = new WalkSumRecurrence<
                LineOfSteps<int, FreeSteps<int, PlusTimes<int>>>, int, StepsBack<int, FreeSteps<int, PlusTimes<int>>>, OnlyEnd<PlusTimes<int>, int, int>, PlusTimes<int>, int>(
                new(new(3)), new(end));

            Assert.Equal(place < end ? 0 : Walks(place - end, 3).Count(), Memoizer.Memoize(place, recurrence));
        }
    }

    private static void AssertSum<TSemiring>(int longest, int place, Func<IEnumerable<int>, int> along, Func<IEnumerable<int>, int> over)
        where TSemiring : struct, ISemiringOperations<int>
    {
        var steps = new Uneven(longest);
        var recurrence = new WalkSumRecurrence<Line, int, Steps, OnlyEnd<TSemiring, int, int>, TSemiring, int>(new(steps), new(0));
        var expected = over(Walks(place, longest).Select(walk => along(walk.Select(step => steps.Of(step.Place, step.Length)))));

        Assert.Equal(expected, recurrence.Replay(place, recurrence));
        Assert.Equal(expected, Memoizer.Memoize(place, recurrence));
        Assert.Equal(expected, Tabulation.Fill(place + 1, recurrence)[place]);
        Assert.Equal(expected, LineWalks.To<TSemiring, int, Uneven>(steps, place));
    }

    private static IEnumerable<IEnumerable<(int Place, int Length)>> Walks(int place, int longest) =>
        place == 0
            ? [[]]
            : from length in Enumerable.Range(1, Math.Min(place, longest))
              from walk in Walks(place - length, longest)
              select walk.Append((place, length));

    private static IEnumerable<IEnumerable<(int Place, int Step)>> ListedWalks(int place, int[] lengths) =>
        place == 0
            ? [[]]
            : from step in Enumerable.Range(0, lengths.Length)
              where lengths[step] <= place
              from walk in ListedWalks(place - lengths[step], lengths)
              select walk.Append((place, step));

    public readonly struct UnevenList(int[] lengths) : IListedSteps<int>
    {
        public int Count => lengths.Length;

        public int LengthOf(int step) => lengths[step];

        public int Of(int place, int step)
        {
            ArgumentOutOfRangeException.ThrowIfGreaterThan(lengths[step], place);

            return ((place * 5) + (step * 3)) % 7 - 2;
        }
    }

    public readonly struct Uneven(int longest) : IStepWeights<int>
    {
        public int Longest => longest;

        public int Of(int place, int length)
        {
            ArgumentOutOfRangeException.ThrowIfGreaterThan(length, Math.Min(place, longest));

            return ((place * 5) + (length * 3)) % 7 - 2;
        }
    }
}
