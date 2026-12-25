namespace DSAExperimentation.Transformations.LinearMaps;

// I + hA for a step h is what an implicit step in time has to solve with, and A - sI is what turns the
// eigenvalue nearest s into the one nearest 0. Neither needs a matrix of its own.
/// <summary>A multiple of a square map with a number added along the diagonal: x to shift·x + scale·Ax.</summary>
/// <typeparam name="TMap">The map.</typeparam>
/// <param name="map">The square map A.</param>
/// <param name="scale">What the map is multiplied by.</param>
/// <param name="shift">What is added along the diagonal.</param>
public readonly struct ShiftedMap<TMap>(TMap map, double scale, double shift) : ILinearMap
    where TMap : ILinearMap
{
    /// <inheritdoc/>
    public int Rows => map.Rows;

    /// <inheritdoc/>
    public int Columns => map.Columns;

    /// <inheritdoc/>
    public void Apply(ReadOnlySpan<double> vector, Span<double> image)
    {
        map.Apply(vector, image);

        for (var index = 0; index < image.Length; index++)
        {
            image[index] = (shift * vector[index]) + (scale * image[index]);
        }
    }
}
