using DSAExperimentation.DataStructures;
using DSAExperimentation.DataStructures.Capabilities.PriorityQueues;

namespace DSAExperimentation.Algorithms.Sequences.Sorting;

// The consumer the meld contract is written for (program S): k runs merged into one order (LC 23, merge k sorted
// lists) by giving each run a queue and melding the queues in rounds, pairs then pairs of pairs, as a tournament
// does - written once against IMeldablePriorityQueue and run unchanged over the pairing, leftist, skew, binomial and
// randomized heaps, any priority queue melding by moving elements, and the scanned list. MeldedRuns stops at the one
// queue the tournament leaves, so push and meld are measured alone; MergedRuns drains it.
/// <summary>Readings of a set of runs that rely on the meld contract alone.</summary>
public static class MeldReadings
{
    /// <summary>One queue holding every run's elements, the runs' queues melded in rounds of pairs.</summary>
    /// <typeparam name="TQueue">The meldable queue, one created per run.</typeparam>
    /// <typeparam name="Element">The element type.</typeparam>
    /// <typeparam name="TOrder">The static priority ordering.</typeparam>
    /// <param name="runs">The runs, in any order and of any lengths.</param>
    /// <returns>The queue left when every other has been melded into it; empty when there are no runs.</returns>
    public static TQueue MeldedRuns<TQueue, Element, TOrder>(IReadOnlyList<IReadOnlyList<Element>> runs)
        where TQueue : IMeldablePriorityQueue<Element, TOrder, TQueue>, new()
        where TOrder : struct, IHeapOrder<Element>
    {
        ArgumentNullException.ThrowIfNull(runs);
        var queues = runs.Select(Filled<TQueue, Element, TOrder>).ToList();

        if (queues.Count == 0)
        {
            return new TQueue();
        }

        for (var width = 1; width < queues.Count; width *= AlgorithmConstants.DoublingFactor)
        {
            for (var first = 0; first + width < queues.Count; first += width * AlgorithmConstants.DoublingFactor)
            {
                queues[first].Meld(queues[first + width]);
            }
        }

        return queues[0];
    }

    /// <summary>Every run's elements in one order, the runs' queues melded and the one left drained.</summary>
    /// <typeparam name="TQueue">The meldable queue, one created per run.</typeparam>
    /// <typeparam name="Element">The element type.</typeparam>
    /// <typeparam name="TOrder">The static priority ordering.</typeparam>
    /// <param name="runs">The runs, in any order and of any lengths.</param>
    /// <returns>Every element of every run, highest priority first.</returns>
    public static Element[] MergedRuns<TQueue, Element, TOrder>(IReadOnlyList<IReadOnlyList<Element>> runs)
        where TQueue : IMeldablePriorityQueue<Element, TOrder, TQueue>, new()
        where TOrder : struct, IHeapOrder<Element>
    {
        var queue = MeldedRuns<TQueue, Element, TOrder>(runs);
        var merged = new Element[queue.Count];

        for (var position = 0; queue.TryPop(out var item); position++)
        {
            merged[position] = item;
        }

        return merged;
    }

    private static TQueue Filled<TQueue, Element, TOrder>(IReadOnlyList<Element> run)
        where TQueue : IMeldablePriorityQueue<Element, TOrder, TQueue>, new()
        where TOrder : struct, IHeapOrder<Element>
    {
        var queue = new TQueue();

        foreach (var item in run)
        {
            queue.Push(item);
        }

        return queue;
    }
}
