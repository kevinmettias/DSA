using DSAExperimentation.DataStructures.Sequences.Deques;

namespace DSAExperimentation.Tests.DataStructures.Sequences.Deques;

// The bounded deque laws (IBoundedDeque; program S), held by the fixed array and any deque with a cap, over seeded
// scripts at a small capacity checked against a list model after every step: a push at either end is refused exactly
// when the deque holds its capacity, which IsFull reports, and otherwise both ends behave as the model's.
public abstract class BoundedDequeContractTests<TDeque>
    where TDeque : IBoundedDeque<int>
{
    private const int Capacity = 4;
    private const int Seed = 1641;
    private const int Steps = 3000;
    private const int StepKinds = 6;

    [Fact]
    public void Script_AtASmallCapacity_AgreesWithABoundedListModel()
    {
        var deque = Create(Capacity);
        var model = new List<int>();
        var random = new Random(Seed);

        for (var step = 0; step < Steps; step++)
        {
            Apply(random.Next(StepKinds), step, deque, model);
            Assert.Equal((model.Count, model.Count == Capacity), (deque.Count, deque.IsFull));
        }
    }

    [Fact]
    public void TryPushFront_AFullDeque_IsRefusedAndKeepsItsItems()
    {
        var deque = Create(1);
        deque.TryPushBack(7);

        Assert.False(deque.TryPushFront(8));
        Assert.True(deque.TryPeekFront(out var front));
        Assert.Equal(7, front);
    }

    protected abstract TDeque Create(int capacity);

    // One step at a random end, its answer checked against the model's.
    private static void Apply(int kind, int value, TDeque deque, List<int> model)
    {
        var full = model.Count == Capacity;

        switch (kind)
        {
            case 0:
                Assert.Equal(!full, deque.TryPushFront(value));
                PushUnlessFull(model, 0, value);
                break;
            case 1:
                Assert.Equal(!full, deque.TryPushBack(value));
                PushUnlessFull(model, model.Count, value);
                break;
            case 2:
                Assert.Equal(FrontOf(model), (deque.TryPeekFront(out var front), front));
                break;
            case 3:
                Assert.Equal(BackOf(model), (deque.TryPeekBack(out var back), back));
                break;
            case 4:
                Assert.Equal(FrontOf(model), (deque.TryPopFront(out var popped), popped));
                model.RemoveRange(0, Math.Min(1, model.Count));
                break;
            default:
                Assert.Equal(BackOf(model), (deque.TryPopBack(out var last), last));
                model.RemoveRange(Math.Max(0, model.Count - 1), Math.Min(1, model.Count));
                break;
        }
    }

    // The model takes a push only while it holds less than the capacity, as the deque does.
    private static void PushUnlessFull(List<int> model, int index, int value)
    {
        if (model.Count < Capacity)
        {
            model.Insert(index, value);
        }
    }

    // What a peek or pop at the front answers: the model's first item, or nothing and the default when it is empty.
    private static (bool Found, int Item) FrontOf(List<int> model)
    {
        if (model.Count == 0)
        {
            return (false, 0);
        }

        return (true, model[0]);
    }

    // What a peek or pop at the back answers: the model's last item, or nothing and the default when it is empty.
    private static (bool Found, int Item) BackOf(List<int> model)
    {
        if (model.Count == 0)
        {
            return (false, 0);
        }

        return (true, model[^1]);
    }
}
