using DSAExperimentation.Products.Sequences.Arrays;

namespace DSAExperimentation.Transitions.Allocation;

// The smallest-free rule with nothing but flags (program S; the problem-minimal arm of smallest-free allocation): one
// held flag per number handed out so far, an allocation scanning them from the first for the lowest one clear - O(held)
// a step, with no heap, set or counter beyond the flags' own length. It wins while the lowest free number stays low.
// The universe is SmallestFreeAllocator's: from the first number, 0 or more, through int.MaxValue, then refusal.
/// <summary>Hands out the smallest whole number not held, scanning a flag per number.</summary>
public sealed class ScanSmallestFreeAllocator : ISmallestFreeAllocator
{
    private readonly int _first;
    private bool[] _isHeldByOffset = [];
    private int _issued;

    /// <summary>Creates the allocator with no number held, handing out numbers from a first one upward.</summary>
    /// <param name="first">The smallest number it hands out, 0 or more.</param>
    /// <exception cref="ArgumentOutOfRangeException"><paramref name="first"/> is negative.</exception>
    public ScanSmallestFreeAllocator(int first)
    {
        ArgumentOutOfRangeException.ThrowIfNegative(first);
        _first = first;
    }

    /// <inheritdoc/>
    public bool TryAllocate(out int number)
    {
        var offset = 0;

        while (offset < _issued && _isHeldByOffset[offset])
        {
            offset++;
        }

        // Every issued offset lies inside the universe, so only the next never-issued one can carry past int.MaxValue.
        if (offset > int.MaxValue - _first)
        {
            number = 0;
            return false;
        }

        Hold(offset);
        number = _first + offset;
        return true;
    }

    // Holds an offset, the flags growing to cover it when it is the next one never issued.
    private void Hold(int offset)
    {
        if (offset == _issued)
        {
            if (_issued == _isHeldByOffset.Length)
            {
                var grown = Math.Max(_isHeldByOffset.Length * ArrayGrowth.GrowthFactor, offset + 1);
                Array.Resize(ref _isHeldByOffset, grown);
            }

            _issued++;
        }

        _isHeldByOffset[offset] = true;
    }

    /// <inheritdoc/>
    public bool TryRelease(int number)
    {
        var offset = number - _first;

        if (!IsIssued(offset) || !_isHeldByOffset[offset])
        {
            return false;
        }

        _isHeldByOffset[offset] = false;
        return true;
    }

    // Handed out at some point: at or above the first offset and below the next never-issued one.
    private bool IsIssued(int offset) => offset >= 0 && offset < _issued;
}
