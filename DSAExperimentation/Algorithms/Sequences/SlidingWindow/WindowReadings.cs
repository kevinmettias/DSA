using DSAExperimentation.DataStructures.Capabilities.Windows;

namespace DSAExperimentation.Algorithms.Sequences.SlidingWindow;

// The consumer the sliding-window contract is written for (program S): every full window's aggregate over a
// sequence (LC 239, sliding window maximum, when the window combines by maximum) - written once against
// IWindowAggregate and run unchanged over the monotonic deque, two stacks under any monoid, the heap with lazy
// deletion and the scan.
/// <summary>Readings of a sequence that rely on the sliding-window contract alone.</summary>
public static class WindowReadings
{
    /// <summary>Each full window's aggregate, the windows of a width sliding one position at a time.</summary>
    /// <typeparam name="TWindow">The sliding window, empty, which the keys pass through.</typeparam>
    /// <typeparam name="Key">The key type.</typeparam>
    /// <param name="window">The window.</param>
    /// <param name="keys">The sequence.</param>
    /// <param name="width">The window's width, at least one.</param>
    /// <returns>One aggregate per full window, the first window's first.</returns>
    public static Key[] AggregatesOf<TWindow, Key>(TWindow window, IReadOnlyList<Key> keys, int width)
        where TWindow : IWindowAggregate<Key>
    {
        ArgumentNullException.ThrowIfNull(keys);
        ArgumentOutOfRangeException.ThrowIfLessThan(width, 1);
        var aggregates = new Key[Math.Max(0, keys.Count - width + 1)];

        for (var position = 0; position < keys.Count; position++)
        {
            window.Push(position, keys[position]);
            var first = position - width + 1;
            window.EvictBefore(first);

            if (first >= 0 && window.TryPeek(out var aggregate))
            {
                aggregates[first] = aggregate;
            }
        }

        return aggregates;
    }
}
