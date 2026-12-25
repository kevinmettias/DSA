namespace DSAExperimentation.Transformations.RealFunctions;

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
        ArgumentOutOfRangeException.ThrowIfNegative(steps);

        return [.. Orbit(map, start).Take(steps + 1)];
    }

    /// <summary>The iterates of a map, without end.</summary>
    /// <param name="map">The scalar map, called once for each iterate after the first that is asked for.</param>
    /// <param name="start">The initial value.</param>
    /// <returns>The endless sequence that starts with the initial value.</returns>
    public static IEnumerable<double> Orbit(Func<double, double> map, double start)
    {
        ArgumentNullException.ThrowIfNull(map);

        return From();

        IEnumerable<double> From()
        {
            for (var value = start; ; value = map(value))
            {
                yield return value;
            }
        }
    }
}
