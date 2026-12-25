namespace DSAExperimentation.Operations.Modules.Representations;

// The rule of Murnaghan and Nakayama. The irreducible representations of the permutations of n things and the classes of
// those permutations are both numbered by the partitions of n: a shape for the representation, the lengths of the cycles
// for the class. A shape is kept as beads on a line, one for each row, at the row's length plus the number of rows below
// it. Taking a strip of r boxes off the rim of the shape moves one bead down by r places to a free place, and the strip
// covers one row more for each bead it passes. The character is the sum over all ways to take off one strip for each
// cycle, each way counted with a minus sign for each bead passed.
/// <summary>The irreducible characters of the symmetric groups.</summary>
public static class SymmetricGroupCharacters
{
    /// <summary>The value of an irreducible character on a class of permutations.</summary>
    /// <param name="shape">The partition that names the representation.</param>
    /// <param name="cycles">The lengths of the cycles of a permutation in the class, those of length 1 included.</param>
    /// <returns>The character's value.</returns>
    /// <exception cref="ArgumentException">The two are not partitions of one number.</exception>
    /// <exception cref="OverflowException">The value does not fit.</exception>
    public static long Value(IReadOnlyList<int> shape, IReadOnlyList<int> cycles)
    {
        ArgumentNullException.ThrowIfNull(shape);
        ArgumentNullException.ThrowIfNull(cycles);

        if (shape.Any(length => length < 1) || cycles.Any(length => length < 1) || shape.Sum() != cycles.Sum())
        {
            throw new ArgumentException("The shape and the cycles are partitions of the same number.", nameof(cycles));
        }

        var rows = shape.OrderDescending().ToArray();
        var beads = rows.Select((length, row) => length + (rows.Length - 1 - row)).ToHashSet();

        // The long strips first, because fewer of them fit.
        return Without(beads, [.. cycles.OrderDescending()], 0);
    }

    /// <summary>Lists the partitions of a number, which name the representations and the classes.</summary>
    /// <param name="size">The number, 0 or more.</param>
    /// <returns>Each partition once, its parts in descending order, the partition with one part first.</returns>
    public static IReadOnlyList<int[]> Partitions(int size)
    {
        ArgumentOutOfRangeException.ThrowIfNegative(size);
        return [.. PartsUpTo(size, size)];
    }

    private static IEnumerable<int[]> PartsUpTo(int size, int largest) => size == 0
        ? [[]]
        : Enumerable.Range(1, Math.Min(size, largest)).Reverse()
            .SelectMany(part => PartsUpTo(size - part, part).Select(rest => (int[])[part, .. rest]));

    private static long Without(HashSet<int> beads, int[] strips, int taken)
    {
        if (taken == strips.Length)
        {
            return 1;
        }

        var sum = 0L;

        foreach (var from in beads.ToArray())
        {
            var to = from - strips[taken];

            if (to < 0 || beads.Contains(to))
            {
                continue;
            }

            var passed = beads.Count(bead => bead > to && bead < from);
            beads.Remove(from);
            beads.Add(to);
            var rest = Without(beads, strips, taken + 1);
            beads.Remove(to);
            beads.Add(from);
            sum = checked(sum + (passed % 2 == 0 ? rest : -rest));
        }

        return sum;
    }
}
