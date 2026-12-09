using DSAExperimentation.DataStructures.Capabilities.Windows;

namespace DSAExperimentation.Tests.DataStructures.Capabilities.Windows;

// The sliding-window laws (IWindowAggregate; program S), held under maximum by every implementation - the
// monotonic deque, two stacks, the heap with lazy deletion and the scan - over seeded scripts of pushes at
// non-decreasing positions, some shared, and forward evictions, each followed by a peek against a list model: the
// window is the keys at or after the last eviction, an empty window peeks false, and evicting past every key empties
// it.
public abstract class WindowAggregateContractTests<TWindow>
    where TWindow : IWindowAggregate<int>
{
    private const int Seed = 239;
    private const int Scripts = 40;
    private const int Steps = 30;
    private const int LargestKey = 50;
    private const int EvictionOdds = 3;
    private const int PositionStride = 2;

    [Fact]
    public void TryPeek_AfterEveryStepOfAScript_IsTheModelsMaximum()
    {
        var random = new Random(Seed);

        for (var script = 0; script < Scripts; script++)
        {
            var window = Create();
            var model = new List<(int Position, int Key)>();
            var edges = (Position: 0, First: 0);

            for (var step = 0; step < Steps; step++)
            {
                edges = TakeRandomStep(random, window, model, edges);
                AssertPeekIs(model, window);
            }
        }
    }

    [Fact]
    public void TryPeek_AnEmptyWindow_IsFalse() => Assert.False(Create().TryPeek(out _));

    [Fact]
    public void EvictBefore_PastEveryKey_EmptiesTheWindow()
    {
        var window = Create();
        window.Push(0, 5);
        window.Push(1, 7);
        window.EvictBefore(2);

        Assert.False(window.TryPeek(out _));
    }

    // The implementation under test, empty, combining by maximum.
    protected abstract TWindow Create();

    // One seeded step: a third of the time the left edge moves forward up to two positions, otherwise a key arrives
    // at the same position or the next; the model follows.
    private static (int Position, int First) TakeRandomStep(Random random, TWindow window, List<(int Position, int Key)> model, (int Position, int First) edges)
    {
        var (position, first) = edges;

        if (random.Next(EvictionOdds) == 0)
        {
            first += random.Next(EvictionOdds);
            window.EvictBefore(first);
            model.RemoveAll(entry => entry.Position < first);

            return (position, first);
        }

        position += random.Next(PositionStride);
        var key = random.Next(-LargestKey, LargestKey);
        window.Push(position, key);
        model.Add((position, key));

        return (position, first);
    }

    private static void AssertPeekIs(List<(int Position, int Key)> model, TWindow window)
    {
        var found = window.TryPeek(out var maximum);

        Assert.Equal(model.Count > 0, found);

        if (found)
        {
            Assert.Equal(model.Max(entry => entry.Key), maximum);
        }
    }
}
