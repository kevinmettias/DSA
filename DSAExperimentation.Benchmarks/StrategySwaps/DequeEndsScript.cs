namespace DSAExperimentation.Benchmarks.StrategySwaps;

// A seeded script over both ends of a deque (program S): each step one of a push at the front, a push at the back, a
// pop at the front or a pop at the back, pushes three times in five so the deque grows as it churns. Built outside any
// timed call.
internal static class DequeEndsScript
{
    private const int Seed = 641;
    private const int Fifths = 5;
    private const int PushFifths = 3;

    public static DequeOperation[] Build(int steps)
    {
        var random = new Random(Seed);

        return [.. Enumerable.Range(0, steps).Select(_ => OperationOf(random))];
    }

    // A push three times in five, at either end alike; otherwise a pop, at either end alike.
    private static DequeOperation OperationOf(Random random)
    {
        var isPush = random.Next(Fifths) < PushFifths;
        var atFront = random.Next(2) == 0;

        if (isPush)
        {
            return atFront ? DequeOperation.PushFront : DequeOperation.PushBack;
        }

        return atFront ? DequeOperation.PopFront : DequeOperation.PopBack;
    }
}
