using DSAExperimentation.DataStructures.Sequences.Deques;

namespace DSAExperimentation.Benchmarks.StrategySwaps;

// The deque experiment's loop (program S): each step of the script applied, a push writing its step number and a pop
// keeping what it took, through the contract, generic in the deque.
internal static class DequeRun
{
    public static List<int> Of<TDeque>(TDeque deque, DequeOperation[] script)
        where TDeque : IDeque<int>
    {
        var taken = new List<int>();

        for (var step = 0; step < script.Length; step++)
        {
            switch (script[step])
            {
                case DequeOperation.PushFront:
                    deque.PushFront(step);
                    break;
                case DequeOperation.PushBack:
                    deque.PushBack(step);
                    break;
                case DequeOperation.PopFront when deque.TryPopFront(out var front):
                    taken.Add(front);
                    break;
                case DequeOperation.PopBack when deque.TryPopBack(out var back):
                    taken.Add(back);
                    break;
            }
        }

        return taken;
    }
}
