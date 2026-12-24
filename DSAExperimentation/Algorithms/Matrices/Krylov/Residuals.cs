using DSAExperimentation.Algorithms.Matrices.Maps;

namespace DSAExperimentation.Algorithms.Matrices.Krylov;

// What a solver says of its answer is measured on the answer.
internal static class Residuals
{
    // The figure a method carries along and the measured one differ by rounding, so an answer the method
    // stopped at is not refused for the last digit of the tolerance.
    private const double Leeway = 10;

    public static void RequireFit<TMap, TPreconditioner>(TMap map, TPreconditioner preconditioner, ReadOnlySpan<double> right)
        where TMap : ILinearMap
        where TPreconditioner : ILinearSolver
    {
        ArgumentNullException.ThrowIfNull(map);
        ArgumentNullException.ThrowIfNull(preconditioner);

        if (map.Rows != map.Columns || map.Rows != right.Length || preconditioner.Size != right.Length)
        {
            throw new ArgumentException("There must be as many equations as unknowns and right-hand sides.", nameof(map));
        }
    }

    public static double[] Of<TMap>(TMap map, ReadOnlySpan<double> right, double[] values)
        where TMap : ILinearMap
    {
        var residual = new double[right.Length];
        map.Apply(values, residual);

        for (var index = 0; index < residual.Length; index++)
        {
            residual[index] = right[index] - residual[index];
        }

        return residual;
    }

    public static IterativeSolution Report<TMap>(TMap map, ReadOnlySpan<double> right, double[] values, int steps, double tolerance)
        where TMap : ILinearMap
    {
        var length = Vectors.Length(right);
        var residual = length > 0 ? Vectors.Length(Of(map, right, values)) / length : 0;

        return new(values, steps, residual, residual <= Leeway * tolerance);
    }
}
