using DSAExperimentation.DataStructures.Sequences.Deques.Queues;

namespace DSAExperimentation.Algorithms.Sequences.SlidingWindow;

// The consumer the bounded-queue contract is written for (program S): the moving average of a stream over its latest
// values (LC 346), the window a bounded queue whose capacity is the window's size - a full queue gives up its oldest
// value before taking the next - written once against IBoundedQueue and run unchanged over the fixed array, the deque
// restricted to a queue, and any queue with a cap.
/// <summary>Readings of a stream that rely on the bounded-queue contract alone.</summary>
public static class BoundedQueueReadings
{
    /// <summary>The average of the latest values after each value arrives, over as many as the window holds.</summary>
    /// <typeparam name="TQueue">The bounded queue, empty, whose capacity is the window's size.</typeparam>
    /// <param name="window">The window.</param>
    /// <param name="values">The stream.</param>
    /// <returns>One average per value, over the values the window held after it arrived.</returns>
    public static double[] MovingAveragesOf<TQueue>(TQueue window, IReadOnlyList<int> values)
        where TQueue : IBoundedQueue<int>
    {
        ArgumentNullException.ThrowIfNull(values);
        var averages = new double[values.Count];
        long sum = 0;

        for (var position = 0; position < values.Count; position++)
        {
            if (window.IsFull && window.TryDequeue(out var oldest))
            {
                sum -= oldest;
            }

            window.TryEnqueue(values[position]);
            sum += values[position];
            averages[position] = (double)sum / window.Count;
        }

        return averages;
    }
}
