using DSAExperimentation.Mechanisms.ChangePropagation;
using DSAExperimentation.Mechanisms.Replay;

namespace DSAExperimentation.Tests.Mechanisms.DerivedState;

// W14: deterministic replay folds the log, checkpoint rollback replays a replacement suffix, a
// non-deterministic transition is caught; change propagation re-evaluates exactly dirty nodes in
// topological order while untouched nodes keep their evaluation count.
public sealed class W14DerivedStateTests
{
    [Fact]
    public void Replay_RebuildsAndRollsBackDeterministically()
    {
        static int Add(int state, int input) => state + input;
        int[] log = [1, 2, 3];
        var checkpoint = DeterministicReplay.Capture(0, log, Add, count: 2);

        Assert.Equal(6, DeterministicReplay.Rebuild(0, log, Add));
        Assert.Equal(3, checkpoint.State);
        Assert.Equal(7, DeterministicReplay.RollbackAndReplay(checkpoint, [4], Add));
        Assert.True(DeterministicReplay.ReplaysTo(0, log, Add, 6));
        Assert.False(DeterministicReplay.ReplaysTo(0, log, (state, input) => state * input, 6));
    }

    [Fact]
    public void ChangePropagation_ReevaluatesExactlyDirtyNodesInTopologicalOrder()
    {
        var graph = new ComputationGraph();
        graph.AddNode(1, [], _ => 0);
        graph.AddNode(2, [], _ => 0);
        graph.AddNode(3, [1, 2], inputs => inputs[0] + inputs[1]);
        graph.AddNode(4, [1], inputs => inputs[0] * 2);
        graph.AddNode(5, [3, 4], inputs => inputs[0] + inputs[1]);
        graph.SetInput(1, 1);
        graph.SetInput(2, 2);
        graph.RecomputeDirty();

        Assert.Equal(5, graph.ValueOf(5));
        graph.SetInput(1, 3);
        graph.RecomputeDirty();

        Assert.Contains(1, graph.LastEvaluationOrder);
        Assert.Contains(3, graph.LastEvaluationOrder);
        Assert.Contains(4, graph.LastEvaluationOrder);
        Assert.Contains(5, graph.LastEvaluationOrder);
        Assert.DoesNotContain(2, graph.LastEvaluationOrder);
        Assert.Equal(1, graph.EvaluationCount(2));
        var order = graph.LastEvaluationOrder.ToList();
        Assert.True(order.IndexOf(1) < order.IndexOf(3));
        Assert.True(order.IndexOf(3) < order.IndexOf(5));
        Assert.Equal(11, graph.ValueOf(5));
    }
}
