using System.Diagnostics.CodeAnalysis;
using DSAExperimentation.DataStructures.Capabilities.Windows;
using DSAExperimentation.Operations.Monoids;

namespace DSAExperimentation.DataStructures.Sequences.Aggregates;

// The general sliding window (program S; the injected arm of IWindowAggregate): a queue kept as two stacks, its
// combination under any monoid a type argument - the back stack keeps one running total of what has arrived, the
// front stack keeps at each entry the total from it to the newest entry it holds, and when the front runs out the
// back is moved over, totalling as it goes. Each key is moved once, so a push, an eviction and a peek are amortized
// O(1) for any monoid - a sum, a product, a greatest common divisor - where the monotonic deque serves only a
// combination that picks one of its arguments. An evicted key leaves with the totals that held it and is never
// subtracted, so the laws may hold up to rounding: a peek of n keys is off by at most a chain of n - 1 operations.
/// <summary>A sliding window kept as two stacks of running totals under any monoid.</summary>
/// <typeparam name="Key">The key type.</typeparam>
/// <typeparam name="TOperation">The monoid the window's keys combine under.</typeparam>
public sealed class TwoStackWindow<Key, TOperation> : IWindowAggregate<Key>
    where TOperation : struct, IRoundedMonoid<Key>
{
    // Oldest last: each entry's total runs from its key to the newest key in this stack.
    private readonly List<(int Position, Key Key, Key Total)> _front = [];
    private readonly List<(int Position, Key Key)> _back = [];
    private Key _backTotal = TOperation.Identity;

    /// <inheritdoc/>
    public void Push(int position, Key key)
    {
        _back.Add((position, key));
        _backTotal = TOperation.Combine(_backTotal, key);
    }

    /// <inheritdoc/>
    public void EvictBefore(int firstPosition)
    {
        while (TryPeekOldest(out var oldest) && oldest < firstPosition)
        {
            _front.RemoveAt(_front.Count - 1);
        }
    }

    // The oldest key's position, moving the back stack over first when the front is empty.
    private bool TryPeekOldest(out int position)
    {
        if (_front.Count == 0)
        {
            MoveBackToFront();
        }

        position = _front.Count == 0 ? 0 : _front[^1].Position;

        return _front.Count > 0;
    }

    // Newest first, so each entry's total runs from it to the newest.
    private void MoveBackToFront()
    {
        var total = TOperation.Identity;

        for (var index = _back.Count - 1; index >= 0; index--)
        {
            var (position, key) = _back[index];
            total = TOperation.Combine(key, total);
            _front.Add((position, key, total));
        }

        _back.Clear();
        _backTotal = TOperation.Identity;
    }

    /// <inheritdoc/>
    public bool TryPeek([MaybeNullWhen(false)] out Key aggregate)
    {
        if (_front.Count == 0 && _back.Count == 0)
        {
            aggregate = default;

            return false;
        }

        var frontTotal = _front.Count == 0 ? TOperation.Identity : _front[^1].Total;
        aggregate = TOperation.Combine(frontTotal, _backTotal);

        return true;
    }
}
