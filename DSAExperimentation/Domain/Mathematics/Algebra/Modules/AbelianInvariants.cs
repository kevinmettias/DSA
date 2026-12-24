using System.Numerics;

namespace DSAExperimentation.Domain.Mathematics.Algebra.Modules;

// Every finitely generated abelian group is a sum of copies of the integers and of finite cyclic groups, in just one way when
// each cyclic order divides the next. Given by n generators and some relations, one row of coefficients each, the group is
// Zⁿ modulo the rows, and adding a multiple of a row or column to another changes only the generators and relations that
// describe it. Such steps make the matrix diagonal with each entry dividing the next (Smith, 1861), and then the group can be
// read off: an entry d gives the cyclic group of order d, and a column without an entry a copy of Z.
/// <summary>A finitely generated abelian group, up to isomorphism.</summary>
/// <param name="Rank">The number of copies of the integers.</param>
/// <param name="Torsion">The orders of the finite cyclic parts, each above 1 and dividing the next.</param>
public sealed record AbelianInvariants(int Rank, IReadOnlyList<BigInteger> Torsion)
{
    /// <summary>The number of elements, or null when it is infinite.</summary>
    public BigInteger? Order => Rank > 0 ? null : Torsion.Aggregate(BigInteger.One, (product, order) => product * order);

    /// <summary>The group with some generators that satisfy linear relations.</summary>
    /// <param name="relations">For each relation the coefficient of every generator.</param>
    /// <param name="generators">The number of generators.</param>
    /// <returns>The group.</returns>
    public static AbelianInvariants OfRelations(IReadOnlyList<BigInteger[]> relations, int generators)
    {
        var factors = InvariantFactors(relations, generators);
        return new(generators - factors.Length, [.. factors.Where(factor => !factor.IsOne)]);
    }

    /// <summary>The nonzero diagonal of the Smith normal form of an integer matrix.</summary>
    /// <param name="matrix">The rows, which are not changed.</param>
    /// <param name="columns">The number of columns.</param>
    /// <returns>As many positive numbers as the rank, each dividing the next.</returns>
    public static BigInteger[] InvariantFactors(IReadOnlyList<BigInteger[]> matrix, int columns)
    {
        ArgumentNullException.ThrowIfNull(matrix);
        ArgumentOutOfRangeException.ThrowIfNegative(columns);

        if (matrix.Any(row => row.Length != columns))
        {
            throw new ArgumentException("Every row has an entry for each column.", nameof(matrix));
        }

        BigInteger[][] rows = [.. matrix.Select(row => row.ToArray())];
        var factors = new List<BigInteger>();

        while (MoveSmallestTo(rows, columns, factors.Count))
        {
            var corner = factors.Count;

            // Every further turn starts from a smaller entry at the corner, so there is a last one.
            while (!IsSplitOff(rows, columns, corner))
            {
                MoveSmallestTo(rows, columns, corner);
            }

            factors.Add(BigInteger.Abs(rows[corner][corner]));
        }

        return [.. factors];
    }

    /// <summary>Compares the invariants.</summary>
    /// <param name="other">Another group.</param>
    /// <returns>True for isomorphic groups.</returns>
    public bool Equals(AbelianInvariants? other) => other is not null && Rank == other.Rank && Torsion.SequenceEqual(other.Torsion);

    /// <inheritdoc/>
    public override int GetHashCode() => Torsion.Aggregate(Rank, HashCode.Combine);

    /// <inheritdoc/>
    public override string ToString() => Rank == 0 && Torsion.Count == 0
        ? "0"
        : string.Join(" + ", Enumerable.Repeat("Z", Rank).Concat(Torsion.Select(order => $"Z/{order}")));

    private static bool MoveSmallestTo(BigInteger[][] rows, int columns, int corner)
    {
        (int Row, int Column)? smallest = null;

        for (var row = corner; row < rows.Length; row++)
        {
            for (var column = corner; column < columns; column++)
            {
                if (!rows[row][column].IsZero && (smallest is not { } best
                    || BigInteger.Abs(rows[row][column]) < BigInteger.Abs(rows[best.Row][best.Column])))
                {
                    smallest = (row, column);
                }
            }
        }

        if (smallest is not { } place)
        {
            return false;
        }

        (rows[corner], rows[place.Row]) = (rows[place.Row], rows[corner]);

        foreach (var row in rows)
        {
            (row[corner], row[place.Column]) = (row[place.Column], row[corner]);
        }

        return true;
    }

    // Takes multiples of the corner's row and column from the others. What stays there is a remainder and smaller than the
    // corner; and when nothing stays but some entry elsewhere is no multiple of the corner, adding its row to the corner's
    // leaves such a remainder on the next turn.
    private static bool IsSplitOff(BigInteger[][] rows, int columns, int corner)
    {
        var pivot = rows[corner][corner];

        for (var row = corner + 1; row < rows.Length; row++)
        {
            AddRow(rows, corner, row, -(rows[row][corner] / pivot), columns);
        }

        for (var column = corner + 1; column < columns; column++)
        {
            var factor = rows[corner][column] / pivot;

            foreach (var row in rows)
            {
                row[column] -= factor * row[corner];
            }
        }

        if (Enumerable.Range(corner + 1, rows.Length - corner - 1).Any(row => !rows[row][corner].IsZero)
            || Enumerable.Range(corner + 1, columns - corner - 1).Any(column => !rows[corner][column].IsZero))
        {
            return false;
        }

        for (var row = corner + 1; row < rows.Length; row++)
        {
            if (rows[row].Skip(corner + 1).Any(entry => !(entry % pivot).IsZero))
            {
                AddRow(rows, row, corner, BigInteger.One, columns);

                for (var column = corner + 1; column < columns; column++)
                {
                    var factor = rows[corner][column] / pivot;

                    foreach (var other in rows)
                    {
                        other[column] -= factor * other[corner];
                    }
                }

                return false;
            }
        }

        return true;
    }

    private static void AddRow(BigInteger[][] rows, int from, int to, BigInteger factor, int columns)
    {
        for (var column = 0; column < columns; column++)
        {
            rows[to][column] += factor * rows[from][column];
        }
    }
}
