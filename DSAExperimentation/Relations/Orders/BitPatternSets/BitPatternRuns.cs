using DSAExperimentation.Products.Sequences.Searching;
using DSAExperimentation.Relations.Maps.Bitwise;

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
        var indices = new SearchRange<int>(0, values.Count);

        while (indices.IsOpen)
        {
            var middle = indices.Middle;
            indices = indices.Narrowed(middle, (uint)values[middle] >= target);
        }

        return indices.First;
    }

    // The first index in [low, high) at which the bit is set; every value there shares the bits above it, so the unset
    // ones come first.
    public static int FirstWithBit(List<int> values, int low, int high, int bit)
    {
        var indices = new SearchRange<int>(low, high);

        while (indices.IsOpen)
        {
            var middle = indices.Middle;
            indices = indices.Narrowed(middle, BitOf(values[middle], bit) != 0);
        }

        return indices.First;
    }

    // The largest XOR the given value makes with one of the values, or false when there is none: from the top bit down, the
    // run is narrowed to the side whose bit differs from the value's whenever that side holds anything.
    public static bool TryMaxXor(List<int> values, int value, out int result)
    {
        var (low, high) = (0, values.Count);

        for (var bit = HighestBit; bit >= 0; bit--)
        {
            (low, high) = NarrowedTowardDifference(values, (low, high), value, bit);
        }

        result = low < high ? values[low] ^ value : 0;

        return low < high;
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
