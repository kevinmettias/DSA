namespace DSAExperimentation.Relations.Constraints.Linear;

// Among all x with Ax = y, one with the least sum of absolute values often is the one with the fewest nonzero coordinates, which
// itself would be hard to find. The least sum is a linear program. Its dual looks for a combination λ of the measurements that is
// as large as possible while the same combination of each column stays between -1 and 1. It starts at λ = 0, where the program is
// solved from, and the prices of its bounds are the coordinates of x: those of the upper bounds minus those of the lower ones.
/// <summary>The solution of linear equations with the least sum of absolute values.</summary>
public static class BasisPursuit
{
    private const double RelativeNoise = 1e-10;

    /// <summary>Finds an x with Ax = y and the least sum of absolute values.</summary>
    /// <param name="matrix">The measurement rows A.</param>
    /// <param name="measurements">The measurement vector y.</param>
    /// <returns>One such x. It has at most as many nonzero coordinates as there are independent measurements.</returns>
    /// <exception cref="InvalidOperationException">The measurements contradict each other.</exception>
    public static double[] Solve(IReadOnlyList<double[]> matrix, IReadOnlyList<double> measurements)
    {
        ArgumentNullException.ThrowIfNull(matrix);
        ArgumentNullException.ThrowIfNull(measurements);

        if (matrix.Count == 0 || measurements.Count != matrix.Count)
        {
            throw new ArgumentException("The measurement matrix and vector have incompatible dimensions.");
        }

        var columns = matrix[0].Length;

        if (columns == 0 || matrix.Any(row => row.Length != columns))
        {
            throw new ArgumentException("The measurement rows must have one positive length.");
        }

        var rows = IndependentRows(matrix, measurements);
        var size = rows.Select(row => Math.Abs(row.Measurement)).DefaultIfEmpty().Max();

        if (size == 0)
        {
            return new double[columns];
        }

        // A number λ of any sign is the difference of two that are not negative.
        double[] objective = [.. rows.Select(row => row.Measurement / size), .. rows.Select(row => -row.Measurement / size)];
        double[][] upper = [.. Enumerable.Range(0, columns).Select(column =>
            (double[])[.. rows.Select(row => row.Row[column]), .. rows.Select(row => -row.Row[column])])];
        double[][] lower = [.. upper.Select(row => Array.ConvertAll(row, entry => -entry))];
        var prices = SimplexSolver.Maximize([.. upper, .. lower], [.. Enumerable.Repeat(1.0, 2 * columns)], objective).Dual;

        return [.. Enumerable.Range(0, columns).Select(column => size * (prices[column] - prices[columns + column]))];
    }

    // Each row, scaled by its largest coefficient so that its unit does not matter, is reduced by the independent rows
    // before it. What is left is 0 up to rounding when the row combines them, and its measurement must then be too.
    private static List<(double[] Row, double Measurement)> IndependentRows(IReadOnlyList<double[]> matrix, IReadOnlyList<double> measurements)
    {
        var independent = new List<(double[] Row, double Measurement)>();
        var reduced = new List<(double[] Row, double Measurement, int Pivot)>();

        for (var index = 0; index < matrix.Count; index++)
        {
            var largest = matrix[index].Max(Math.Abs);
            var scale = largest > 0 ? largest : 1.0;
            var scaled = (Row: Array.ConvertAll(matrix[index], entry => entry / scale), Measurement: measurements[index] / scale);
            var (row, measurement) = scaled;
            var size = Math.Abs(measurement);

            foreach (var earlier in reduced)
            {
                var factor = row[earlier.Pivot] / earlier.Row[earlier.Pivot];
                row = [.. row.Zip(earlier.Row, (entry, other) => entry - factor * other)];
                measurement -= factor * earlier.Measurement;
                size += Math.Abs(factor * earlier.Measurement);
            }

            var pivot = Enumerable.Range(0, row.Length).MaxBy(column => Math.Abs(row[column]));

            if (Math.Abs(row[pivot]) > RelativeNoise)
            {
                independent.Add(scaled);
                reduced.Add((row, measurement, pivot));
            }
            else if (Math.Abs(measurement) > RelativeNoise * size)
            {
                throw new InvalidOperationException("The measurements contradict each other.");
            }
        }

        return independent;
    }
}
