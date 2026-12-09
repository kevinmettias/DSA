using DSAExperimentation.DataStructures.Sequences.Deques;

namespace DSAExperimentation.Algorithms.Sequences.SlidingWindow;

// The consumer the bounded-deque contract is written for (program S): each full window's maximum (LC 239) by the
// monotonic deque of positions - the expired position leaves before the new one enters, so the deque never holds more
// than one window's positions and a deque bounded to the window's width suffices - written once against IBoundedDeque, using both ends, and run unchanged over the fixed array and any
// deque with a cap.
/// <summary>Readings of a sequence that rely on the bounded-deque contract alone.</summary>
public static class BoundedDequeReadings
{
    /// <summary>Each full window's maximum, the windows of a width sliding one position at a time.</summary>
    /// <typeparam name="TDeque">The bounded deque of positions, empty, holding at least the width.</typeparam>
    /// <param name="positions">The deque.</param>
    /// <param name="values">The sequence.</param>
    /// <param name="width">The window's width, at least one.</param>
    /// <returns>One maximum per full window, the first window's first.</returns>
    public static int[] WindowMaximaOf<TDeque>(TDeque positions, IReadOnlyList<int> values, int width)
        where TDeque : IBoundedDeque<int>
    {
        ArgumentNullException.ThrowIfNull(values);
        ArgumentOutOfRangeException.ThrowIfLessThan(width, 1);
        var maxima = new int[Math.Max(0, values.Count - width + 1)];

        for (var position = 0; position < values.Count; position++)
        {
            DropExpired(positions, position - width);
            DropOutranked(positions, values, position);
            positions.TryPushBack(position);

            if (position >= width - 1 && positions.TryPeekFront(out var largest))
            {
                maxima[position - width + 1] = values[largest];
            }
        }

        return maxima;
    }

    // The front position leaves once it falls behind the window.
    private static void DropExpired<TDeque>(TDeque positions, int lastExpired)
        where TDeque : IBoundedDeque<int>
    {
        if (positions.TryPeekFront(out var front) && front <= lastExpired)
        {
            positions.TryPopFront(out _);
        }
    }

    // Positions at the back whose values the new one meets or beats can never be a window's maximum again.
    private static void DropOutranked<TDeque>(TDeque positions, IReadOnlyList<int> values, int position)
        where TDeque : IBoundedDeque<int>
    {
        while (positions.TryPeekBack(out var back) && values[back] <= values[position])
        {
            positions.TryPopBack(out _);
        }
    }
}
