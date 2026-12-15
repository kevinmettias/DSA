using DSAExperimentation.DataStructures.Sequences.Deques;

namespace DSAExperimentation.Tests.DataStructures.Sequences.Deques;

// The split's cost where the seeded script cannot reach it. A random walk of pushes and pops at both ends keeps the
// deque shallow, so a split moving the whole side, or a single element, stayed cheap there and passed. Filled to half
// the operations at the back and then drained, a deep deque splits each time a side runs out, and only the halving split
// keeps the pushes linear: a drain from the front alone makes a one-element split pay for the whole side at every pop,
// and a drain from both ends in turn makes a whole-side split carry everything back at every pop.
public sealed partial class StackTripleDequeTests
{
    private const int Depth = Operations / 2;

    public enum Drain
    {
        FromTheFront,
        FromBothEndsInTurn,
    }

    public static TheoryData<Drain> Drains { get; } = [Drain.FromTheFront, Drain.FromBothEndsInTurn];

    [Theory]
    [MemberData(nameof(Drains))]
    public void StackTripleDeque_FilledThenDrained_MovesEachElementABoundedNumberOfTimes(Drain drain)
    {
        var stacks = (Front: new CountingStack(), Back: new CountingStack(), Spare: new CountingStack());
        var deque = new StackTripleDeque<int, CountingStack>(stacks.Front, stacks.Back, stacks.Spare);

        for (var value = 0; value < Depth; value++)
        {
            deque.PushBack(value);
        }

        var drained = 0;
        for (var pop = 0; pop < Depth; pop++)
        {
            var atTheBack = drain == Drain.FromBothEndsInTurn && pop % 2 == 1;
            var popped = atTheBack ? deque.TryPopBack(out _) : deque.TryPopFront(out _);
            drained += popped ? 1 : 0;
        }

        var pushes = stacks.Front.Pushes + stacks.Back.Pushes + stacks.Spare.Pushes;
        Assert.Equal(Depth, drained);
        Assert.True(pushes <= PushesPerOperation * Operations, $"{pushes} pushes over {Operations} operations, drained {drain}");
    }
}
