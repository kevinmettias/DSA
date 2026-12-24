namespace DSAExperimentation.Algorithms.Matrices.Maps;

/// <summary>A matrix with every entry written out, as a map.</summary>
/// <param name="matrix">The entries, which are read as they are at each application.</param>
public readonly struct DenseMap(double[,] matrix) : ILinearMap
{
    /// <inheritdoc/>
    public int Rows => matrix.GetLength(0);

    /// <inheritdoc/>
    public int Columns => matrix.GetLength(1);

    /// <inheritdoc/>
    public void Apply(ReadOnlySpan<double> vector, Span<double> image)
    {
        for (var row = 0; row < Rows; row++)
        {
            var sum = 0.0;

            for (var column = 0; column < Columns; column++)
            {
                sum += matrix[row, column] * vector[column];
            }

            image[row] = sum;
        }
    }
}
