namespace DSAExperimentation.Domain.Mathematics.Category;

/// <summary>Finite counting and algebraic-complexity witnesses: #SAT, permanent and determinant.</summary>
public static class CountingComplexity
{
    /// <summary>Counts satisfying assignments of a CNF formula by exhaustive evaluation.</summary>
    /// <param name="variableCount">The number of variables, at most 20.</param>
    /// <param name="clauses">Each clause is a list of nonzero signed literals.</param>
    /// <returns>The number of satisfying assignments.</returns>
    public static long CountCnfSolutions(int variableCount, IReadOnlyList<int[]> clauses)
    {
        ArgumentNullException.ThrowIfNull(clauses);
        if (variableCount < 0 || variableCount > 20)
        {
            throw new ArgumentOutOfRangeException(nameof(variableCount));
        }

        long count = 0;
        var total = 1 << variableCount;
        for (var assignment = 0; assignment < total; assignment++)
        {
            var satisfiedAll = true;
            foreach (var clause in clauses)
            {
                var satisfied = false;
                foreach (var literal in clause)
                {
                    if (literal == 0)
                    {
                        throw new ArgumentException("Literals must be nonzero.", nameof(clauses));
                    }

                    var variable = Math.Abs(literal) - 1;
                    if (variable < 0 || variable >= variableCount)
                    {
                        return 0;
                    }

                    var value = ((assignment >> variable) & 1) == 1;
                    if (literal < 0)
                    {
                        value = !value;
                    }

                    if (value)
                    {
                        satisfied = true;
                        break;
                    }
                }

                if (!satisfied)
                {
                    satisfiedAll = false;
                    break;
                }
            }

            if (satisfiedAll)
            {
                count++;
            }
        }

        return count;
    }

    /// <summary>The permanent of a square integer matrix by permutation expansion.</summary>
    /// <param name="matrix">The square matrix of size at most eight.</param>
    /// <returns>The permanent.</returns>
    public static long Permanent(IReadOnlyList<int[]> matrix)
    {
        ArgumentNullException.ThrowIfNull(matrix);
        var size = matrix.Count;
        if (size == 0 || size > 8 || matrix.Any(row => row.Length != size))
        {
            throw new ArgumentException("Matrix must be nonempty, square and at most 8x8.", nameof(matrix));
        }

        var columns = new bool[size];
        return PermanentSearch(matrix, 0, columns);
    }

    /// <summary>The determinant of a square integer matrix by the fraction-free Bareiss algorithm.</summary>
    /// <param name="matrix">The square matrix of size at most eight.</param>
    /// <returns>The determinant.</returns>
    public static long Determinant(IReadOnlyList<int[]> matrix)
    {
        ArgumentNullException.ThrowIfNull(matrix);
        var size = matrix.Count;
        if (size == 0 || size > 8 || matrix.Any(row => row.Length != size))
        {
            throw new ArgumentException("Matrix must be nonempty, square and at most 8x8.", nameof(matrix));
        }

        var values = matrix.Select(row => row.Select(value => (long)value).ToArray()).ToArray();
        long sign = 1;
        long previousPivot = 1;
        for (var pivot = 0; pivot < size - 1; pivot++)
        {
            if (values[pivot][pivot] == 0)
            {
                var swap = -1;
                for (var row = pivot + 1; row < size; row++)
                {
                    if (values[row][pivot] != 0)
                    {
                        swap = row;
                        break;
                    }
                }

                if (swap < 0)
                {
                    return 0;
                }

                (values[pivot], values[swap]) = (values[swap], values[pivot]);
                sign = -sign;
            }

            var pivotValue = values[pivot][pivot];
            for (var row = pivot + 1; row < size; row++)
            {
                for (var column = pivot + 1; column < size; column++)
                {
                    values[row][column] =
                        ((values[row][column] * pivotValue) - (values[row][pivot] * values[pivot][column]))
                        / previousPivot;
                }
            }

            previousPivot = pivotValue;
        }

        return sign * values[size - 1][size - 1];
    }

    private static long PermanentSearch(IReadOnlyList<int[]> matrix, int row, bool[] columns)
    {
        if (row == matrix.Count)
        {
            return 1;
        }

        long total = 0;
        for (var column = 0; column < matrix.Count; column++)
        {
            if (columns[column] || matrix[row][column] == 0)
            {
                continue;
            }

            columns[column] = true;
            total += matrix[row][column] * PermanentSearch(matrix, row + 1, columns);
            columns[column] = false;
        }

        return total;
    }
}
