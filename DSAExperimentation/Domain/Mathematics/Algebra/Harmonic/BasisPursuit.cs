using DSAExperimentation.Domain.Mathematics.Algebra.Representations;

namespace DSAExperimentation.Domain.Mathematics.Algebra.Harmonic;

// A least-L1 solution is among the basic ones: those with as many nonzero coordinates as there are independent
// measurements, on independent columns. So the measurements that repeat a combination of earlier ones are dropped first,
// after checking that they agree with it, and every choice of columns is solved.
/// <summary>A tiny basis-pursuit solver minimizing the L1 norm over measurement constraints.</summary>
public static class BasisPursuit
{
    private const double RelativeNoise = 1e-10;

    /// <summary>Solves min ||x||_1 subject to A x = y by enumerating basic solutions.</summary>
    /// <param name="matrix">The measurement rows A.</param>
    /// <param name="measurements">The measurement vector y.</param>
    /// <returns>A minimum-L1 solution.</returns>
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
        var right = rows.Select(row => measurements[row]).ToArray();
        double[]? best = null;
        var bestNorm = double.PositiveInfinity;

        foreach (var subset in Combinations(columns, rows.Count))
        {
            var solution = rows.Count == 0
                ? []
                : LinearSystem.Solve(RealMatrix.Tabulate(rows.Count, rows.Count, (row, column) => matrix[rows[row]][subset[column]]), right);

            if (solution is null)
            {
                continue;
            }

            var candidate = new double[columns];

            for (var index = 0; index < subset.Length; index++)
            {
                candidate[subset[index]] = solution[index];
            }

            var norm = candidate.Sum(Math.Abs);

            if (norm < bestNorm - 1e-12)
            {
                bestNorm = norm;
                best = candidate;
            }
        }

        return best ?? throw new InvalidOperationException("No basic solution satisfies the measurements.");
    }

    // Each row, scaled by its largest coefficient so that its unit does not matter, is reduced by the independent rows
    // before it. What is left is 0 up to rounding when the row combines them, and its measurement must then be too.
    private static List<int> IndependentRows(IReadOnlyList<double[]> matrix, IReadOnlyList<double> measurements)
    {
        var independent = new List<int>();
        var reduced = new List<(double[] Row, double Measurement, int Pivot)>();

        for (var index = 0; index < matrix.Count; index++)
        {
            var largest = matrix[index].Max(Math.Abs);
            var scale = largest > 0 ? largest : 1.0;
            var row = Array.ConvertAll(matrix[index], entry => entry / scale);
            var measurement = measurements[index] / scale;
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
                independent.Add(index);
                reduced.Add((row, measurement, pivot));
            }
            else if (Math.Abs(measurement) > RelativeNoise * size)
            {
                throw new InvalidOperationException("The measurements contradict each other.");
            }
        }

        return independent;
    }

    private static IEnumerable<int[]> Combinations(int total, int choose)
    {
        var current = new int[choose];
        return Enumerate(0, 0);

        IEnumerable<int[]> Enumerate(int start, int depth)
        {
            if (depth == choose)
            {
                yield return current.ToArray();
                yield break;
            }

            for (var index = start; index <= total - (choose - depth); index++)
            {
                current[depth] = index;
                foreach (var combination in Enumerate(index + 1, depth + 1))
                {
                    yield return combination;
                }
            }
        }
    }
}
