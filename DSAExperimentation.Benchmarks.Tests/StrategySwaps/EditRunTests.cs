using DSAExperimentation.Benchmarks.StrategySwaps;
using DSAExperimentation.DataStructures.Sequences.Cursors;

namespace DSAExperimentation.Benchmarks.Tests.StrategySwaps;

// The editing loop totals each step's reach and the text before the cursor.
public sealed partial class EditRunTests
{
    private const int Reached = 2;

    private static readonly (EditOperation Operation, int Reach)[] TypeTypeLeftDelete =
        [(EditOperation.Type, 1), (EditOperation.Type, 1), (EditOperation.Left, 5), (EditOperation.Delete, 3)];

    [Fact]
    public void Of_TotalsEachReachAndTheTextBeforeTheCursor() => Assert.Equal(Reached, EditRun.Of(new CursorSequence<int>(), TypeTypeLeftDelete));
}
