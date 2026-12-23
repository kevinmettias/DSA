namespace DSAExperimentation.Domain.Mathematics.Measure;

/// <summary>The iterates of a scalar contraction map.</summary>
public static class ContractionIteration
{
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
}
