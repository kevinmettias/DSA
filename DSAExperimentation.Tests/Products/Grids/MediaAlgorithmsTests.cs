using DSAExperimentation.Products.Grids;
using DSAExperimentation.Products.Sequences.Filtering;

namespace DSAExperimentation.Tests.Products.Grids;

// Histogram equalization, Floyd-Steinberg dithering and linear resampling.
public sealed class MediaAlgorithmsTests
{
    [Fact]
    public void HistogramEqualization_MapsThroughTheEmpiricalCdf()
    {
        byte[] pixels = [0, 0, 1, 1, 2, 2];
        byte[] equalized = HistogramEqualization.Equalize(pixels);

        Assert.Equal(new byte[] { 85, 85, 170, 170, 255, 255 }, equalized);
        Assert.Empty(HistogramEqualization.Equalize([]));
    }

    [Fact]
    public void FloydSteinberg_DiffusesErrorAndHandlesExtremes()
    {
        double[] zeros = new double[16];
        double[] ones = [.. Enumerable.Repeat(1.0, 16)];
        double[] middle = [.. Enumerable.Repeat(0.5, 16)];

        Assert.DoesNotContain(true, FloydSteinberg.Dither(zeros, 4, 4));
        Assert.All(FloydSteinberg.Dither(ones, 4, 4), Assert.True);

        var dithered = FloydSteinberg.Dither(middle, 4, 4);
        Assert.True(dithered[0]);
        Assert.Contains(dithered, value => !value);
    }

    [Fact]
    public void Resampling_InterpolatesAndPreservesEndpoints()
    {
        double[] samples = [0.0, 1.0, 2.0];
        double[] upsampled = Resampling.Linear(samples, 5);

        Assert.Equal(5, upsampled.Length);
        Assert.Equal(0.0, upsampled[0], 12);
        Assert.Equal(0.5, upsampled[1], 12);
        Assert.Equal(1.0, upsampled[2], 12);
        Assert.Equal(2.0, upsampled[4], 12);
    }
}
