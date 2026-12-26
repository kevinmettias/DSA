using DSAExperimentation.Operations.Semirings;
using DSAExperimentation.Recursion.Recurrences;
using DSAExperimentation.Relations.Graphs.Lines;

namespace DSAExperimentation.Tests.Recursion.Recurrences;

// The written-out sums are held to the general one they were worked out from, at every place up to a few longest steps on,
// with weights that tell every step apart and in semirings that differ in all but their laws.
public sealed class ShortStepWalksTests
{
    private const int Two = 2;
    private const int Three = 3;
    private const int Farthest = 12;

    [Fact]
    public void ReachingTwo_EveryPlace_AgreesWithTheGeneralSum()
    {
        AssertAgrees<PlusTimes<int>>(Two, ShortStepWalks.ReachingTwo<PlusTimes<int>, int, WalkSumRecurrenceTests.Uneven>);
        AssertAgrees<MaxPlus<int>>(Two, ShortStepWalks.ReachingTwo<MaxPlus<int>, int, WalkSumRecurrenceTests.Uneven>);
        AssertAgrees<MinPlus<int>>(Two, ShortStepWalks.ReachingTwo<MinPlus<int>, int, WalkSumRecurrenceTests.Uneven>);
    }

    [Fact]
    public void ReachingThree_EveryPlace_AgreesWithTheGeneralSum()
    {
        AssertAgrees<PlusTimes<int>>(Three, ShortStepWalks.ReachingThree<PlusTimes<int>, int, WalkSumRecurrenceTests.Uneven>);
        AssertAgrees<MaxPlus<int>>(Three, ShortStepWalks.ReachingThree<MaxPlus<int>, int, WalkSumRecurrenceTests.Uneven>);
        AssertAgrees<MinPlus<int>>(Three, ShortStepWalks.ReachingThree<MinPlus<int>, int, WalkSumRecurrenceTests.Uneven>);
    }

    [Fact]
    public void Reaching_StepsOfAnotherLength_IsRefused()
    {
        Assert.Throws<ArgumentOutOfRangeException>(() => ShortStepWalks.ReachingTwo<PlusTimes<int>, int, FreeSteps<int, PlusTimes<int>>>(new(Three), 1));
        Assert.Throws<ArgumentOutOfRangeException>(() => ShortStepWalks.ReachingThree<PlusTimes<int>, int, FreeSteps<int, PlusTimes<int>>>(new(Two), 1));
        Assert.Throws<ArgumentOutOfRangeException>(() => ShortStepWalks.ReachingTwo<PlusTimes<int>, int, FreeSteps<int, PlusTimes<int>>>(new(Two), -1));
    }

    private static void AssertAgrees<TSemiring>(int longest, Func<WalkSumRecurrenceTests.Uneven, int, int> written)
        where TSemiring : struct, ISemiringOperations<int>
    {
        foreach (var place in Enumerable.Range(0, Farthest + 1))
        {
            var steps = new WalkSumRecurrenceTests.Uneven(longest);
            Assert.Equal(LineWalks.To<TSemiring, int, WalkSumRecurrenceTests.Uneven>(steps, place), written(steps, place));
        }
    }
}
