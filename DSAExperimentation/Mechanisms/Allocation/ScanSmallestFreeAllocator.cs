using DSAExperimentation.DataStructures;

namespace DSAExperimentation.Mechanisms.Allocation;

// The smallest-free rule with nothing but flags (program S; the problem-minimal arm of smallest-free allocation): one
// held flag per number handed out so far, an allocation scanning them from the first for the lowest one clear - O(held)
// a step, with no heap, set or counter beyond the flags' own length. It wins while the lowest free number stays low.
/// <summary>Hands out the smallest whole number not held, scanning a flag per number.</summary>
/// <param name="first">The smallest number it hands out.</param>
public sealed class ScanSmallestFreeAllocator(int first) : IAllocator<int>
{
    private readonly int _first = first;
    private bool[] _isHeldByOffset = [];
    private int _issued;

    /// <inheritdoc/>
    public bool TryAllocate(out int number)
    {
        var offset = 0;

        while (offset < _issued && _isHeldByOffset[offset])
        {
            offset++;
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
