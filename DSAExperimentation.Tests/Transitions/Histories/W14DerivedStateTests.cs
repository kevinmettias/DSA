using DSAExperimentation.Transitions.Histories;

namespace DSAExperimentation.Tests.Transitions.Histories;

// W14: deterministic replay folds the log, checkpoint rollback replays a replacement suffix, and a
// non-deterministic transition is caught. The other half, a graph of derived values, is in ComputationGraphTests.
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
}
