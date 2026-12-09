using DSAExperimentation.DataStructures.Sequences.Deques.Queues;
using DSAExperimentation.DataStructures.Sequences.Deques.Stacks;
using DsaQueue = DSAExperimentation.DataStructures.Sequences.Deques.Queues.Queue<int>;
using DsaStack = DSAExperimentation.DataStructures.Sequences.Deques.Stacks.Stack<int>;

namespace DSAExperimentation.Benchmarks.StrategySwaps;

// The queue and stack experiments' loops (program S): each script step inserted or removed, the removed values
// kept in order. Of runs the loop through the contract, generic in the implementation; the Direct forms run it
// against Queue and Stack themselves, so the two rows over each differ only by the contract's dispatch.
internal static class SequenceRuns
{
    public static List<int> OfQueue<TQueue>(TQueue queue, int[] script)
        where TQueue : IQueue<int>
    {
        var removed = new List<int>();

        foreach (var step in script)
        {
            if (step != InsertRemoveScript.Removal)
            {
                queue.Enqueue(step);
            }
            else if (queue.TryDequeue(out var item))
            {
                removed.Add(item);
            }
        }

        return removed;
    }

    public static List<int> DirectOverQueue(DsaQueue queue, int[] script)
    {
        var removed = new List<int>();

        foreach (var step in script)
        {
            if (step != InsertRemoveScript.Removal)
            {
                queue.Enqueue(step);
            }
            else if (queue.TryDequeue(out var item))
            {
                removed.Add(item);
            }
        }

        return removed;
    }

    public static List<int> OfStack<TStack>(TStack stack, int[] script)
        where TStack : IStack<int>
    {
        var removed = new List<int>();

        foreach (var step in script)
        {
            if (step != InsertRemoveScript.Removal)
            {
                stack.Push(step);
            }
            else if (stack.TryPop(out var item))
            {
                removed.Add(item);
            }
        }

        return removed;
    }

    public static List<int> DirectOverStack(DsaStack stack, int[] script)
    {
        var removed = new List<int>();

        foreach (var step in script)
        {
            if (step != InsertRemoveScript.Removal)
            {
                stack.Push(step);
            }
            else if (stack.TryPop(out var item))
            {
                removed.Add(item);
            }
        }

        return removed;
    }
}
