namespace DSAExperimentation.Products.Grids;

// Histogram equalization as the CDF transform and Floyd-Steinberg error diffusion, the two small
// image algorithms over the histogram/quantile content.
/// <summary>Histogram equalization by the empirical CDF.</summary>
public static class HistogramEqualization
{
    private const int Levels = 256;

    /// <summary>Equalizes an 8-bit grayscale image by mapping each level through its empirical CDF.</summary>
    /// <param name="pixels">The grayscale pixels in row-major order.</param>
    /// <returns>The equalized pixels.</returns>
    public static byte[] Equalize(IReadOnlyList<byte> pixels)
    {
        ArgumentNullException.ThrowIfNull(pixels);

        if (pixels.Count == 0)
        {
            return [];
        }

        var histogram = new int[Levels];
        foreach (var pixel in pixels)
        {
            histogram[pixel]++;
        }

        var total = pixels.Count;
        var mapping = new byte[Levels];
        var cumulative = 0;

        for (var level = 0; level < Levels; level++)
        {
            cumulative += histogram[level];
            mapping[level] = (byte)Math.Round((Levels - 1) * (double)cumulative / total, MidpointRounding.AwayFromZero);
        }

        return [.. pixels.Select(pixel => mapping[pixel])];
    }
}
