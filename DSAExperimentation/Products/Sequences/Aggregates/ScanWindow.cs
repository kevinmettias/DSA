using System.Diagnostics.CodeAnalysis;
using DSAExperimentation.Operations.Aggregation;
using DSAExperimentation.Operations.Monoids;
using DSAExperimentation.Values;

namespace DSAExperimentation.Products.Sequences.Aggregates;

// The problem-minimal sliding window (program S, rung 7; IWindowAggregate): every key in the window kept in arrival
// order and combined afresh at each peek - O(1) to push, amortized O(1) to evict (the evicted prefix is dropped
// once it is half the list), O(window) to peek, no totals kept. What wins when the window is narrow. Each peek
// combines from the oldest key to the newest, one after the other, so the operation needs no law.
/// <summary>A sliding window whose keys are combined afresh at each peek.</summary>
/// <typeparam name="Key">The key type.</typeparam>
/// <typeparam name="TOperation">The operation the window's keys combine under, oldest first.</typeparam>
public sealed class ScanWindow<Key, TOperation> : IWindowAggregate<Key>
    where TOperation : struct, IUnitalMagma<Key>
{
    private readonly List<(int Position, Key Key)> _entries = [];
    private int _first;

    /// <inheritdoc/>
    public void Push(int position, Key key) => _entries.Add((position, key));

    /// <inheritdoc/>
    public void EvictBefore(int firstPosition)
    {
        while (_first < _entries.Count && _entries[_first].Position < firstPosition)
        {
            _first++;
        }

        if (_first > _entries.Count / AlgorithmConstants.HalvingFactor)
        {
            _entries.RemoveRange(0, _first);
            _first = 0;
        }
    }

    /// <inheritdoc/>
    public bool TryPeek([MaybeNullWhen(false)] out Key aggregate)
    {
        if (_first == _entries.Count)
        {
            aggregate = default;

            return false;
        }

        aggregate = TOperation.Identity;

        for (var index = _first; index < _entries.Count; index++)
        {
            aggregate = TOperation.Combine(aggregate, _entries[index].Key);
        }

        return true;
    }
}
