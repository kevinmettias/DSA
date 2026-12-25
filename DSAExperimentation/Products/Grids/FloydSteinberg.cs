namespace DSAExperimentation.Products.Grids;

/// <summary>Floyd-Steinberg error-diffusion dithering.</summary>
public static class FloydSteinberg
{
    /// <summary>Dithers normalized grayscale intensities in [0, 1] to black/white with error diffusion.</summary>
    /// <param name="intensities">The intensities in row-major order.</param>
    /// <param name="width">The image width.</param>
    /// <param name="height">The image height.</param>
    /// <returns>One boolean per pixel, true for white.</returns>
    public static bool[] Dither(IReadOnlyList<double> intensities, int width, int height)
    {
        ArgumentNullException.ThrowIfNull(intensities);
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(width);
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(height);

        if (intensities.Count != width * height)
        {
            throw new ArgumentException("The intensity count must equal width times height.", nameof(intensities));
        }

        var working = intensities.ToArray();
        var result = new bool[working.Length];

        for (var row = 0; row < height; row++)
        {
            for (var column = 0; column < width; column++)
            {
                var index = (row * width) + column;
                var value = working[index];
                var white = value >= 0.5;
                result[index] = white;
                var error = value - (white ? 1.0 : 0.0);

                Diffuse(working, width, height, row, column + 1, error * (7.0 / 16.0));
                Diffuse(working, width, height, row + 1, column - 1, error * (3.0 / 16.0));
                Diffuse(working, width, height, row + 1, column, error * (5.0 / 16.0));
                Diffuse(working, width, height, row + 1, column + 1, error * (1.0 / 16.0));
            }
        }

        return result;
    }

    private static void Diffuse(double[] working, int width, int height, int row, int column, double amount)
    {
        if (row < 0 || row >= height || column < 0 || column >= width)
        {
            return;
        }

        working[(row * width) + column] += amount;
    }
}
