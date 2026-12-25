namespace DSAExperimentation.Transformations.LinearMaps.Elimination;

/// <summary>Elimination over floating-point numbers, by the largest pivot (<see cref="LinearSystem"/>).</summary>
public readonly struct RealElimination : IElimination<double>
{
    /// <inheritdoc/>
    public static double[]? Solve(double[,] matrix, IReadOnlyList<double> right) => LinearSystem.Solve(matrix, right);
}
