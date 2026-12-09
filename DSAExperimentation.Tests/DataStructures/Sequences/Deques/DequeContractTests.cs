using DSAExperimentation.DataStructures.Sequences.Deques;

namespace DSAExperimentation.Tests.DataStructures.Sequences.Deques;

// The deque laws (IDeque; program S), held by the circular and the linked deque - the general structure the
// queue and stack configurations restrict - over seeded random scripts at both ends checked against a linked list
// after every step: the count and both ends a peek reads; an empty deque's try-forms answer false.
public abstract class DequeContractTests<TDeque>
    where TDeque : IDeque<int>
{
    [Fact]
    public void Script_AtBothEnds_AgreesWithALinkedListModel() =>
        SeededScripts.Run<TDeque, LinkedList<int>>(Create, () => new LinkedList<int>(), StepAndCompare);

    [Fact]
    public void TryPopFront_AnEmptyDeque_AnswersFalse() => Assert.False(Create().TryPopFront(out _));

    [Fact]
    public void TryPopBack_AnEmptyDeque_AnswersFalse() => Assert.False(Create().TryPopBack(out _));

    // The implementation under test, empty.
    protected abstract TDeque Create();

    // One step, then the count and both ends compared.
    private static void StepAndCompare(Random random, ref TDeque deque, LinkedList<int> model)
    {
        Apply(random, deque, model);
        Assert.Equal(model.Count, deque.Count);
        Assert.Equal(Ends(model), Ends(deque));
    }

    // A push at either end three times in five, otherwise a pop at either end, applied to both.
    private static void Apply(Random random, TDeque deque, LinkedList<int> model)
    {
        var (item, front) = (random.Next(), random.Next(2) == 0);

        if (random.Next(5) < 3)
        {
            Push(deque, model, item, front);
            return;
        }

        Assert.Equal(PopModel(model, front), Pop(deque, front));
    }

    private static void Push(TDeque deque, LinkedList<int> model, int item, bool front)
    {
        if (front)
        {
            deque.PushFront(item);
            model.AddFirst(item);
            return;
        }

        deque.PushBack(item);
        model.AddLast(item);
    }

    private static (bool, int) Pop(TDeque deque, bool front)
    {
        if (front)
        {
            return (deque.TryPopFront(out var item), item);
        }

        return (deque.TryPopBack(out var last), last);
    }

    private static (bool, int) PopModel(LinkedList<int> model, bool front)
    {
        if (model.Count == 0)
        {
            return (false, 0);
        }

        var item = front ? model.First!.Value : model.Last!.Value;
        RemoveEnd(model, front);

        return (true, item);
    }

    private static void RemoveEnd(LinkedList<int> model, bool front)
    {
        if (front)
        {
            model.RemoveFirst();
            return;
        }

        model.RemoveLast();
    }

    private static (int Front, int Back) Ends(LinkedList<int> model) => model.Count == 0 ? (0, 0) : (model.First!.Value, model.Last!.Value);

    private static (int Front, int Back) Ends(TDeque deque)
    {
        deque.TryPeekFront(out var front);
        deque.TryPeekBack(out var back);

        return (front, back);
    }
}
