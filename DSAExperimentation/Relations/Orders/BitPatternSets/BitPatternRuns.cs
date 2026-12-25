using DSAExperimentation.DataStructures;
using DSAExperimentation.DataStructures.Associative.Bitwise;

namespace DSAExperimentation.Relations.Orders.BitPatternSets;

// What the XOR sets and multisets without a trie share (program S): values sorted as unsigned 32-bit patterns, where
// every set of values sharing a prefix is one contiguous run. A lower bound finds where a pattern would sit, a split
// finds where a bit turns on inside a run whose higher bits agree, and the maximum-XOR walk narrows the whole array to
// the partner one bit at a time - the bit trie's walk, over runs of an array in place of nodes.
internal static class BitPatternRuns
{
    private const int HighestBit = BitwiseConstants.Bits - 1;

    // The first index whose value, as unsigned, is at least the target.
    public static int LowerBound(List<int> values, uint target)
    {
        var (low, high) = (0, values.Count);

        while (low < high)
        {
            var middle = low + ((high - low) / AlgorithmConstants.HalvingFactor);

            if ((uint)values[middle] < target)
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

    // The first index in [low, high) at which the bit is set; every value there shares the bits above it, so the unset
    // ones come first.
    public static int FirstWithBit(List<int> values, int low, int high, int bit)
    {
        while (low < high)
        {
            var middle = low + ((high - low) / AlgorithmConstants.HalvingFactor);

            if (BitOf(values[middle], bit) == 0)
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

    // The index of the value whose XOR with the given one is largest, in a nonempty array: from the top bit down, the
    // run is narrowed to the side whose bit differs from the value's whenever that side holds anything.
    public static int MaxXorPartner(List<int> values, int value)
    {
        var (low, high) = (0, values.Count);

        for (var bit = HighestBit; bit >= 0; bit--)
        {
            (low, high) = NarrowedTowardDifference(values, (low, high), value, bit);
        }

        return low;
    }

    // The run's side whose bit differs from the value's, or the whole run when that side is empty.
    private static (int Low, int High) NarrowedTowardDifference(List<int> values, (int Low, int High) run, int value, int bit)
    {
        var split = FirstWithBit(values, run.Low, run.High, bit);

        if (BitOf(value, bit) == 0 && split < run.High)
        {
            return (split, run.High);
        }

        if (BitOf(value, bit) == 1 && split > run.Low)
        {
            return (run.Low, split);
        }

        return run;
    }

    // The bit at a position, 0 or 1, reading the value as unsigned.
    public static int BitOf(int value, int bit) => (int)(((uint)value >> bit) & 1);
}
