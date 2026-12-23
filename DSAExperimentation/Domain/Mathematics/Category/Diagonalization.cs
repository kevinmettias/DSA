namespace DSAExperimentation.Domain.Mathematics.Category;

/// <summary>Finite Cantor diagonal witnesses for diagonalization arguments.</summary>
public static class Diagonalization
{
    /// <summary>Constructs the bitwise complement of the diagonal of a square bit matrix.</summary>
    /// <param name="rows">A square list of bit rows.</param>
    /// <returns>A bit sequence differing from row i at position i.</returns>
    public static bool[] CantorDiagonal(IReadOnlyList<bool[]> rows)
    {
        ArgumentNullException.ThrowIfNull(rows);
        var size = rows.Count;
        if (size == 0 || rows.Any(row => row.Length != size))
        {
            throw new ArgumentException("The matrix must be nonempty and square.", nameof(rows));
        }

        var diagonal = new bool[size];
        for (var index = 0; index < size; index++)
        {
            diagonal[index] = !rows[index][index];
        }

        return diagonal;
    }

    /// <summary>Checks whether a bit vector differs from every listed row.</summary>
    /// <param name="rows">The rows.</param>
    /// <param name="candidate">The candidate vector.</param>
    /// <returns>True when no row equals the candidate.</returns>
    public static bool DiffersFromEveryRow(IReadOnlyList<bool[]> rows, IReadOnlyList<bool> candidate)
    {
        ArgumentNullException.ThrowIfNull(rows);
        ArgumentNullException.ThrowIfNull(candidate);
        return rows.All(row => !row.SequenceEqual(candidate));
    }
}
