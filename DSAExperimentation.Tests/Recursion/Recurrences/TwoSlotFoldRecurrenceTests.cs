using DSAExperimentation.Operations.Semirings;
using DSAExperimentation.Recursion.Recurrences;
using DSAExperimentation.Relations.Graphs.Acyclic.Folding.PathSums;
using DSAExperimentation.Relations.Graphs.Acyclic.Forests.Trees.Binary;

namespace DSAExperimentation.Tests.Recursion.Recurrences;

public sealed class TwoSlotFoldRecurrenceTests
{
    // Two places need not be a tree. Four vertices, of which the last is reached by both ways from the first: there are five
    // ways down, 0, 0-1, 0-2, 0-1-3 and 0-2-3. A recursion that remembers works each vertex out once, and one that does not
    // comes to the last one twice, with the same result.
    [Fact]
    public void Replay_OverAGraphWithASharedVertex_CountsTheWaysDown()
    {
        var recurrence = new TwoSlotFoldRecurrence<Diamond, int, DiamondSlots, DownwardPathSumAlgebra<int, PlusTimes<int>, int, EqualWeight<int, int>>, int>(
            default, new(new(1)));
        var longest = new TwoSlotFoldRecurrence<Diamond, int, DiamondSlots, DownwardPathSumAlgebra<int, MaxPlus<int>, int, EqualWeight<int, int>>, int>(
            default, new(new(1)));

        Assert.Equal(5, recurrence.Replay(0, recurrence));
        Assert.Equal([5, 2, 2, 1], Enumerable.Range(0, 4).Select(vertex => Memoizer.Memoize(vertex, recurrence)));
        Assert.Equal([3, 2, 2, 1], Enumerable.Range(0, 4).Select(vertex => Memoizer.Memoize(vertex, longest)));
    }

    private readonly struct Diamond : IBinaryChildSlotsSource<int, DiamondSlots>
    {
        public DiamondSlots SlotsOf(int vertex) => new(vertex);
    }

    private readonly struct DiamondSlots(int vertex) : IBinaryChildSlots<int>
    {
        private static readonly int?[][] Below = [[1, 2], [null, 3], [3, null], [null, null]];

        public bool HasChildIn(int slot) => Below[vertex][slot] is not null;

        public int ChildIn(int slot) => Below[vertex][slot] ?? -1;
    }
}
