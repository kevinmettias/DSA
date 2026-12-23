namespace DSAExperimentation.Domain.Mathematics.Measure;

/// <summary>Finite-dimensional analysis witnesses: inner products, norms and contraction iteration.</summary>
public static class FiniteAnalysis
{
    /// <summary>The Euclidean inner product.</summary>
    /// <param name="left">The first vector.</param>
    /// <param name="right">The second vector.</param>
    /// <returns>The inner product.</returns>
    public static double InnerProduct(IReadOnlyList<double> left, IReadOnlyList<double> right)
    {
        ValidatePair(left, right);
        var sum = 0.0;
        for (var index = 0; index < left.Count; index++)
        {
            sum += left[index] * right[index];
        }

        return sum;
    }

    /// <summary>The Euclidean L2 norm.</summary>
    /// <param name="vector">The vector.</param>
    /// <returns>The norm.</returns>
    public static double L2Norm(IReadOnlyList<double> vector)
    {
        ArgumentNullException.ThrowIfNull(vector);
        return Math.Sqrt(vector.Sum(value => value * value));
    }

    /// <summary>Checks the Cauchy-Schwarz inequality on two finite vectors.</summary>
    /// <param name="left">The first vector.</param>
    /// <param name="right">The second vector.</param>
    /// <param name="tolerance">The numerical tolerance.</param>
    /// <returns>True when |⟨x,y⟩| ≤ ‖x‖‖y‖ + tolerance.</returns>
    public static bool SatisfiesCauchySchwarz(
        IReadOnlyList<double> left, IReadOnlyList<double> right, double tolerance = 1e-9) =>
        Math.Abs(InnerProduct(left, right)) <= (L2Norm(left) * L2Norm(right)) + tolerance;

    /// <summary>Iterates a contraction map and returns the sequence of iterates.</summary>
    /// <param name="map">The scalar map.</param>
    /// <param name="start">The initial value.</param>
    /// <param name="steps">The number of steps, nonnegative.</param>
    /// <returns>The iterates starting at start.</returns>
    public static double[] Iterate(Func<double, double> map, double start, int steps)
    {
        ArgumentNullException.ThrowIfNull(map);
        ArgumentOutOfRangeException.ThrowIfNegative(steps);
        var values = new double[steps + 1];
        values[0] = start;
        for (var step = 1; step <= steps; step++)
        {
            values[step] = map(values[step - 1]);
        }

        return values;
    }

    private static void ValidatePair(IReadOnlyList<double> left, IReadOnlyList<double> right)
    {
        ArgumentNullException.ThrowIfNull(left);
        ArgumentNullException.ThrowIfNull(right);
        if (left.Count == 0 || left.Count != right.Count)
        {
            throw new ArgumentException("Vectors must be nonempty and equally sized.");
        }
    }
}
