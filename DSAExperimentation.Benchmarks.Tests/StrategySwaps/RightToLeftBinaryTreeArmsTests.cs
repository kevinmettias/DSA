using DSAExperimentation.Benchmarks.StrategySwaps;

namespace DSAExperimentation.Benchmarks.Tests.StrategySwaps;

// The six arms built over one workload hold its tree: each reads the root's two slots as the workload's arrays
// hold them, the linked arm as its root node's two children.
public sealed partial class RightToLeftBinaryTreeArmsTests
{
    private const int NodeCount = 7;

    [Fact]
    public void Build_EveryArm_ReadsTheWorkloadsRootSlots()
    {
        var workload = RightToLeftBinaryTreeWorkload.Build(BinaryTreeShape.Balanced, NodeCount);
        var (dedicated, bounded, dag, graph, overForm, linkedRoot) = RightToLeftBinaryTreeArms.Build(workload);
        var expected = (workload.Left[workload.Root], workload.Right[workload.Root]);

        Assert.All(
            [
                (dedicated.SlotsOf(workload.Root).ChildIn(0), dedicated.SlotsOf(workload.Root).ChildIn(1)),
                (bounded.SlotsOf(workload.Root).ChildIn(0), bounded.SlotsOf(workload.Root).ChildIn(1)),
                (dag.SlotsOf(workload.Root).ChildIn(0), dag.SlotsOf(workload.Root).ChildIn(1)),
                (graph.SlotsOf(workload.Root).ChildIn(0), graph.SlotsOf(workload.Root).ChildIn(1)),
                (overForm.SlotsOf(workload.Root).ChildIn(0), overForm.SlotsOf(workload.Root).ChildIn(1)),
                (linkedRoot.Left!.Value, linkedRoot.Right!.Value),
            ],
            slots => Assert.Equal(expected, slots));
    }
}
