using DSAExperimentation.DataStructures.Capabilities.Frontiers;

namespace DSAExperimentation.DataStructures.Associative;

// The frontier of two minimized objectives as a staircase (program S; the dedicated arm of IParetoFrontier): with the
// order fixed to MinimizeBothOrder, the non-dominated points sorted by X have strictly falling Y, so a binary search
// finds the one point that could dominate an arrival - the last with X no greater, which has the least Y among them -
// and the points the arrival dominates are one contiguous run after it. O(log n) to decide, plus the run it drops,
// where ParetoFrontier compares the arrival with every resident under an order it knows nothing about.
/// <summary>The non-dominated two-objective points, both minimized, kept as a staircase sorted by X.</summary>
public sealed class StaircaseFrontier : IParetoFrontier<(int X, int Y)>
{
    private readonly List<(int X, int Y)> _stairs = [];

    /// <inheritdoc/>
    public int Count => _stairs.Count;

    /// <inheritdoc/>
    public bool TryAdd((int X, int Y) candidate)
    {
        var after = FirstWithXAbove(candidate.X);

        if (after > 0 && _stairs[after - 1].Y <= candidate.Y)
        {
            return false;
        }

        var first = FirstWithXAtLeast(candidate.X, after);
        var end = first;

        while (end < _stairs.Count && _stairs[end].Y >= candidate.Y)
        {
            end++;
        }

        _stairs.RemoveRange(first, end - first);
        _stairs.Insert(first, candidate);
        return true;
    }

    /// <inheritdoc/>
    public bool HasCandidate((int X, int Y) candidate)
    {
        var after = FirstWithXAbove(candidate.X);

        return after > 0 && _stairs[after - 1] == candidate;
    }

    // The first stair whose X exceeds x, or Count: a binary search over the stairs' rising X.
    private int FirstWithXAbove(int x)
    {
        var (low, high) = (0, _stairs.Count);

        while (low < high)
        {
            var middle = low + ((high - low) / AlgorithmConstants.HalvingFactor);

            if (_stairs[middle].X <= x)
            {
                low = middle + 1;
            }
            else
            {
                high = middle;
            }
        }

        return low;
    }

    // The first stair whose X is at least x: the stair just before the first with X above x, when its X is x itself.
    private int FirstWithXAtLeast(int x, int firstAbove)
    {
        if (firstAbove > 0 && _stairs[firstAbove - 1].X == x)
        {
            return firstAbove - 1;
        }

        return firstAbove;
    }
}
