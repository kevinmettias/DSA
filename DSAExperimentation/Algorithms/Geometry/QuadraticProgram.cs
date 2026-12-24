using DSAExperimentation.Domain.Mathematics.Algebra.Modules;
using DSAExperimentation.Domain.Mathematics.Algebra.Rings;

namespace DSAExperimentation.Algorithms.Geometry;

// Goldfarb and Idnani's method. The least point of the quadratic alone breaks some constraints; it is moved until one of
// them holds, along the constraints that already bind, and one of those is let go when its multiplier would turn negative.
// Every point on the way is the least under the constraints that bind there, so the least value only rises, no set of
// binding constraints comes back, and the method ends. With fractions for numbers a constraint binds or it does not, and
// the answer meets the conditions of Karush, Kuhn and Tucker exactly.
/// <summary>The least point of a strictly convex quadratic function under linear inequalities.</summary>
public static class QuadraticProgram
{
    /// <summary>Minimizes ½·xᵀGx + cᵀx over the points with Ax ≤ b.</summary>
    /// <param name="quadratic">G: symmetric and positive definite.</param>
    /// <param name="linear">c: one entry for each variable.</param>
    /// <param name="constraints">A: a row for each constraint.</param>
    /// <param name="bounds">b: the bound of each constraint.</param>
    /// <returns>The least point with the multiplier of each constraint, or null when no point meets the constraints.</returns>
    public static QuadraticOptimum? Minimize(
        Rational[][] quadratic, Rational[] linear, Rational[][] constraints, Rational[] bounds)
    {
        Validate(quadratic, linear, constraints, bounds);
        var point = FieldElimination<Rational, Rational>.Solve(quadratic, [.. linear.Select(entry => -entry)], linear.Length)!;
        var active = new List<int>();
        var multipliers = new List<Rational>();

        while (FirstBroken(constraints, bounds, point) is { } broken)
        {
            var gained = Rational.Identity;

            while (Slack(broken).Sign < 0)
            {
                // How the point and the multipliers of the binding constraints move for each unit of the new multiplier.
                var (step, release) = Direction(quadratic, constraints, active, broken);
                var approach = Dot(constraints[broken], step);
                var full = approach.Sign == 0 ? (Rational?)null : Slack(broken) / approach;
                var first = Enumerable.Range(0, active.Count).Where(index => release[index].Sign < 0)
                    .Select(index => (Index: index, Length: -multipliers[index] / release[index]))
                    .OrderBy(candidate => candidate.Length).Cast<(int Index, Rational Length)?>().FirstOrDefault();

                if (full is null && first is null)
                {
                    return null;
                }

                var releases = first is { } candidate && (full is null || candidate.Length < full);
                var length = releases ? first!.Value.Length : full!.Value;
                point = [.. point.Zip(step, (value, change) => value + (length * change))];
                multipliers = [.. multipliers.Zip(release, (value, change) => value + (length * change))];
                gained += length;

                if (releases)
                {
                    active.RemoveAt(first!.Value.Index);
                    multipliers.RemoveAt(first.Value.Index);
                }
            }

            active.Add(broken);
            multipliers.Add(gained);
        }

        var all = new Rational[bounds.Length];

        foreach (var (constraint, multiplier) in active.Zip(multipliers))
        {
            all[constraint] = multiplier;
        }

        var value = (Dot(point, [.. quadratic.Select(row => Dot(row, point))]) * new Rational(1, 2)) + Dot(linear, point);
        return new QuadraticOptimum(point, all, value);

        Rational Slack(int constraint) => bounds[constraint] - Dot(constraints[constraint], point);
    }

    // G·step + Σ release_i·a_i = −a_broken and a_i·step = 0 for the constraints that bind, which stay binding. Their rows are
    // independent, since a constraint only joins them when the point can still move towards it.
    private static (Rational[] Step, Rational[] Release) Direction(
        Rational[][] quadratic, Rational[][] constraints, List<int> active, int broken)
    {
        var size = quadratic.Length;
        Rational[][] rows =
        [
            .. quadratic.Select((row, variable) => (Rational[])[.. row, .. active.Select(index => constraints[index][variable])]),
            .. active.Select(index => (Rational[])[.. constraints[index], .. Enumerable.Repeat(Rational.Identity, active.Count)]),
        ];
        Rational[] right = [.. constraints[broken].Select(entry => -entry), .. Enumerable.Repeat(Rational.Identity, active.Count)];
        var solution = FieldElimination<Rational, Rational>.Solve(rows, right, size + active.Count)!;
        return (solution[..size], solution[size..]);
    }

    private static int? FirstBroken(Rational[][] constraints, Rational[] bounds, Rational[] point)
    {
        var index = Enumerable.Range(0, bounds.Length).FirstOrDefault(row => Dot(constraints[row], point) > bounds[row], -1);
        return index < 0 ? null : index;
    }

    private static Rational Dot(Rational[] left, Rational[] right) =>
        left.Zip(right, (first, second) => first * second).Aggregate(Rational.Identity, (sum, term) => sum + term);

    private static void Validate(Rational[][] quadratic, Rational[] linear, Rational[][] constraints, Rational[] bounds)
    {
        ArgumentNullException.ThrowIfNull(quadratic);
        ArgumentNullException.ThrowIfNull(linear);
        ArgumentNullException.ThrowIfNull(constraints);
        ArgumentNullException.ThrowIfNull(bounds);
        var size = linear.Length;

        if (quadratic.Length != size || quadratic.Any(row => row.Length != size)
            || constraints.Length != bounds.Length || constraints.Any(row => row.Length != size))
        {
            throw new ArgumentException("The matrices do not have an entry for each variable.", nameof(quadratic));
        }

        if (!IsPositiveDefinite(quadratic))
        {
            throw new ArgumentException("The quadratic form must be symmetric and positive definite.", nameof(quadratic));
        }
    }

    // A symmetric matrix is positive definite when elimination without exchanging rows meets only positive pivots.
    private static bool IsPositiveDefinite(Rational[][] matrix)
    {
        Rational[][] rows = [.. matrix.Select(row => (Rational[])[.. row])];

        for (var pivot = 0; pivot < rows.Length; pivot++)
        {
            if (rows[pivot][pivot].Sign <= 0 || matrix[pivot].Where((entry, column) => entry != matrix[column][pivot]).Any())
            {
                return false;
            }

            foreach (var row in rows.Skip(pivot + 1))
            {
                var factor = row[pivot] / rows[pivot][pivot];

                for (var column = pivot; column < row.Length; column++)
                {
                    row[column] -= factor * rows[pivot][column];
                }
            }
        }

        return true;
    }
}

/// <summary>The least point of a quadratic program.</summary>
/// <param name="Point">The point.</param>
/// <param name="Multipliers">
/// The multiplier of each constraint: at least 0, and 0 where the constraint does not bind. Loosening a bound lowers the
/// least value at this rate.
/// </param>
/// <param name="Value">The value there.</param>
public sealed record QuadraticOptimum(Rational[] Point, Rational[] Multipliers, Rational Value);
