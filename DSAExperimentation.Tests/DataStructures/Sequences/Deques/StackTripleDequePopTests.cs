using DSAExperimentation.DataStructures.Sequences.Deques;
using ArrayStack = DSAExperimentation.DataStructures.Sequences.Deques.Stacks.Stack<int>;

namespace DSAExperimentation.Tests.DataStructures.Sequences.Deques;

// The deque over any stacks, popped with no peek between (program S, R8). The contract suite peeks both ends after every
// step, and this deque's peeks refill an empty side, so under that suite a pop never meets an empty side and the pop's
// own split goes unchecked - a pop at an empty front that took the back's top instead passed every contract test. Here
// a seeded script of pushes and pops at both ends, no peeks, is held to a list after every pop.
public sealed partial class StackTripleDequePopTests
{
    private const int Seed = 2027;
    private const int Operations = 20_000;
    private const int Kinds = 4;

    [Fact]
    public void TryPopFront_TryPopBack_WithNoPeekBetween_AnswerAsAList()
    {
        var deque = new StackTripleDeque<int, ArrayStack>(new(), new(), new());
        var model = new LinkedList<int>();
        var random = new Random(Seed);

        for (var operation = 0; operation < Operations; operation++)
        {
            switch (random.Next(Kinds))
            {
                case 0:
                    deque.PushFront(operation);
                    model.AddFirst(operation);
                    break;
                case 1:
                    deque.PushBack(operation);
                    model.AddLast(operation);
                    break;
                case 2:
                    Assert.Equal(TakeFirst(model), PopFront(deque));
                    break;
                default:
                    Assert.Equal(TakeLast(model), PopBack(deque));
                    break;
            }
        }
    }

    // The model's first element taken out, or nothing from an empty model.
    private static int? TakeFirst(LinkedList<int> model)
    {
        var first = model.First?.Value;

        if (first is not null)
        {
            model.RemoveFirst();
        }

        return first;
    }

    // The model's last element taken out, or nothing from an empty model.
    private static int? TakeLast(LinkedList<int> model)
    {
        var last = model.Last?.Value;

        if (last is not null)
        {
            model.RemoveLast();
        }

        return last;
    }

    private static int? PopFront(StackTripleDeque<int, ArrayStack> deque) => deque.TryPopFront(out var item) ? item : null;

    private static int? PopBack(StackTripleDeque<int, ArrayStack> deque) => deque.TryPopBack(out var item) ? item : null;
}
