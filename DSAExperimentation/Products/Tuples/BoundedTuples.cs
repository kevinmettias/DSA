namespace DSAExperimentation.Products.Tuples;

// A tuple with one entry below each of some sizes is a number whose digits have those sizes, so counting lists them all. The
// tuples below n sizes that are all b are the numbers of n digits in base b.
/// <summary>The tuples of whole numbers whose entries stay below given sizes.</summary>
public static class BoundedTuples
{
    /// <summary>Lists every tuple, the last entry changing fastest.</summary>
    /// <param name="sizes">For each entry, how many values it can have, from 0; none of them gives the one empty tuple.</param>
    /// <returns>The tuples, each a new array.</returns>
    public static IEnumerable<int[]> Below(IReadOnlyList<int> sizes)
    {
        ArgumentNullException.ThrowIfNull(sizes);

        if (sizes.Any(size => size < 0))
        {
            throw new ArgumentException("No size may be negative.", nameof(sizes));
        }

        return sizes.Contains(0) ? [] : CountUp([.. sizes]);
    }

    /// <summary>Lists every tuple whose entries all stay below one size, the last entry changing fastest.</summary>
    /// <param name="size">How many values an entry can have, from 0.</param>
    /// <param name="length">The number of entries, from 0.</param>
    /// <returns>The tuples, each a new array.</returns>
    public static IEnumerable<int[]> Below(int size, int length)
    {
        ArgumentOutOfRangeException.ThrowIfNegative(length);

        return Below([.. Enumerable.Repeat(size, length)]);
    }

    private static IEnumerable<int[]> CountUp(int[] sizes)
    {
        var tuple = new int[sizes.Length];
        int position;

        do
        {
            yield return [.. tuple];

            for (position = sizes.Length - 1; position >= 0 && ++tuple[position] == sizes[position]; position--)
            {
                tuple[position] = 0;
            }
        }
        while (position >= 0);
    }
}
