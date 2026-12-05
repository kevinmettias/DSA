using DSAExperimentation.Benchmarks.StrategySwaps;

namespace DSAExperimentation.Benchmarks.Tests.StrategySwaps;

// The experiment's form slot source hands back the library's slot view of the node asked for.
public sealed partial class BinaryTreeFormSlotsSourceTests
{
    [Fact]
    public void SlotsOf_SkewedNode_ReadsAnEmptyLeftAndTheNextNodeOnTheRight()
    {
        var slots = new BinaryTreeFormSlotsSource(BinaryTreeRepresentationForms.Build(BinaryTreeShape.Skewed, 3)).SlotsOf(0);

        Assert.False(slots.HasChildIn(0));
        Assert.Equal(1, slots.ChildIn(1));
    }
}
