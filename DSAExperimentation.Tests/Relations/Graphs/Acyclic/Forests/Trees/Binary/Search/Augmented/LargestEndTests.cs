using DSAExperimentation.Relations.Graphs.Acyclic.Forests.Trees.Binary.Search.Augmented;

namespace DSAExperimentation.Tests.Relations.Graphs.Acyclic.Forests.Trees.Binary.Search.Augmented;

// The laws a rotation's regrouping relies on, for the largest end: an identity on both sides and an associative
// combination, with each interval lifted to its own end.
public sealed partial class LargestEndTests
{
    private static readonly int[] Ends = [int.MinValue, -7, 0, 3, 19, int.MaxValue];

    [Fact]
    public void Identity_LeavesEveryEndUnchanged() =>
        Assert.All(Ends, end => Assert.Equal(
            (end, end), (LargestEnd.Combine(LargestEnd.Identity, end), LargestEnd.Combine(end, LargestEnd.Identity))));

    [Fact]
    public void Combine_EveryTripleOfEnds_IsAssociative()
    {
        foreach (var first in Ends)
        {
            foreach (var second in Ends)
            {
                Assert.All(Ends, third => Assert.Equal(
                    LargestEnd.Combine(LargestEnd.Combine(first, second), third),
                    LargestEnd.Combine(first, LargestEnd.Combine(second, third))));
            }
        }
    }

    [Fact]
    public void Lift_AnInterval_IsItsEnd() => Assert.Equal(19, LargestEnd.Lift(new(4, 19, 2)));
}
