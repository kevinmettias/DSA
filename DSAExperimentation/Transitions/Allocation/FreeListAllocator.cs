using DSAExperimentation.Products.Sequences.Arrays;

namespace DSAExperimentation.Transitions.Allocation;

// The free-list rule (the review of 2026-12-09, its allocator policies): the identity released last is handed out first,
// and a fresh one from 0 upward when none is released - a stack of released identities beside a held flag per identity
// issued, every step amortized O(1). It states IAllocator and not ISmallestFreeAllocator: the identity it hands out is the
// most recently freed, not the least. FreeListArena threads this same rule through its own slot array; the general arena
// over this allocator is the rule composed instead, so the pair measures the composition boundary and nothing else. Its
// universe is SmallestFreeAllocator's from 0: every number through int.MaxValue, then refusal - a long counter, so it
// never wraps. In practice its flag array, doubled like every growable array in this library, meets the runtime's array
// limit first; that ceiling is memory's, shared with every growable structure, and not this contract's.
/// <summary>Hands out the most recently released identity first, and a fresh one from 0 upward when none is released.</summary>
public sealed class FreeListAllocator : IAllocator<int>
{
    private int[] _released = [];
    private int _releasedCount;
    private bool[] _isHeld = [];
    private long _nextFresh;

    /// <inheritdoc/>
    public bool TryAllocate(out int number)
    {
        if (_releasedCount > 0)
        {
            number = _released[--_releasedCount];
            _isHeld[number] = true;
            return true;
        }

        if (_nextFresh > int.MaxValue)
        {
            number = 0;
            return false;
        }

        number = (int)_nextFresh++;
        Hold(number);
        return true;
    }

    // Holds a fresh number, the flags growing to cover it.
    private void Hold(int number)
    {
        if (number == _isHeld.Length)
        {
            var capacity = Math.Max(ArrayGrowth.InitialCapacity, _isHeld.Length * ArrayGrowth.GrowthFactor);
            Array.Resize(ref _isHeld, capacity);
        }

        _isHeld[number] = true;
    }

    /// <inheritdoc/>
    public bool TryRelease(int number)
    {
        if (!IsHeld(number))
        {
            return false;
        }

        _isHeld[number] = false;
        Push(number);
        return true;
    }

    // Handed out and not released since: below the next fresh number with its flag set.
    private bool IsHeld(int number) => number >= 0 && number < _nextFresh && _isHeld[number];

    // Pushes a released number onto the stack, the stack growing to hold it.
    private void Push(int number)
    {
        if (_releasedCount == _released.Length)
        {
            var capacity = Math.Max(ArrayGrowth.InitialCapacity, _released.Length * ArrayGrowth.GrowthFactor);
            Array.Resize(ref _released, capacity);
        }

        _released[_releasedCount++] = number;
    }
}
