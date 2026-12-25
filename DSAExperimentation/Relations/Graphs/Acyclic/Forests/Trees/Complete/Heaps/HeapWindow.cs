using System.Diagnostics.CodeAnalysis;
using DSAExperimentation.DataStructures.Capabilities.Windows;
using DSAExperimentation.Relations.Orders.PriorityQueues;

namespace DSAExperimentation.Relations.Graphs.Acyclic.Forests.Trees.Complete.Heaps;

// The sliding window over a heap (program S; the priority-queue arm of IWindowAggregate): every key in a binary heap
// under a key order, the window's extremum its top, and an evicted key left in place until it reaches the top -
// lazy deletion, since a heap removes only its top. O(log n) a push and an eviction amortized, against the monotonic
// deque's amortized O(1), with every key kept until it surfaces where the deque keeps only those that can still win.
/// <summary>A sliding window's extremum, the top of a heap whose evicted keys are dropped as they surface.</summary>
/// <typeparam name="Key">The key type.</typeparam>
/// <typeparam name="TOrder">The key order; the window's aggregate is its highest-priority key.</typeparam>
public sealed class HeapWindow<Key, TOrder> : IWindowAggregate<Key>
    where TOrder : struct, IHeapOrder<Key>
{
    private readonly Heap<(int Position, Key Key), WindowEntryOrder<Key, TOrder>> _heap = new();
    private int _firstPosition = int.MinValue;

    /// <inheritdoc/>
    public void Push(int position, Key key) => _heap.Push((position, key));

    /// <inheritdoc/>
    public void EvictBefore(int firstPosition)
    {
        _firstPosition = Math.Max(_firstPosition, firstPosition);
        DropEvictedTop();
    }

    // Pops the top while it lies before the window, so the top, if any, is in the window.
    private void DropEvictedTop()
    {
        while (_heap.TryPeek(out var top) && top.Position < _firstPosition)
        {
            _heap.TryPop(out _);
        }
    }

    /// <inheritdoc/>
    public bool TryPeek([MaybeNullWhen(false)] out Key aggregate)
    {
        if (!_heap.TryPeek(out var top))
        {
            aggregate = default;

            return false;
        }

        aggregate = top.Key;

        return true;
    }
}
