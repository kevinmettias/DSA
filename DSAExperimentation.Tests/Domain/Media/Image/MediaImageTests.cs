using DSAExperimentation.Domain.Media.Image;

namespace DSAExperimentation.Tests.Domain.Media.Image;

// Color-space conversions, binary morphology and the convolution kernels over the image grid.
public sealed class MediaImageTests
{
    [Fact]
    public void ColorSpaces_HoldPrimariesAndRoundTrip()
    {
        var red = ColorSpaces.RgbToHsv(new Rgb(1.0, 0.0, 0.0));
        var green = ColorSpaces.RgbToHsv(new Rgb(0.0, 1.0, 0.0));
        var blue = ColorSpaces.RgbToHsv(new Rgb(0.0, 0.0, 1.0));

        Assert.Equal(new Hsv(0.0, 1.0, 1.0), red);
        Assert.Equal(120.0, green.Hue, 10);
        Assert.Equal(240.0, blue.Hue, 10);
        Assert.Equal(new Hsv(0.0, 0.0, 1.0), ColorSpaces.RgbToHsv(new Rgb(1.0, 1.0, 1.0)));

        var rgb = new Rgb(0.2, 0.4, 0.6);
        var roundTrippedHsv = ColorSpaces.HsvToRgb(ColorSpaces.RgbToHsv(rgb));
        var roundTrippedCmyk = ColorSpaces.CmykToRgb(ColorSpaces.RgbToCmyk(rgb));
        var roundTrippedYCbCr = ColorSpaces.YCbCrToRgb(ColorSpaces.RgbToYCbCr(rgb));

        AssertRgb(rgb, roundTrippedHsv);
        AssertRgb(rgb, roundTrippedCmyk);
        AssertRgb(rgb, roundTrippedYCbCr);
        Assert.Equal(0.299, ColorSpaces.RgbToYCbCr(new Rgb(1.0, 0.0, 0.0)).Luma, 12);
    }

    [Fact]
    public void Morphology_DilatesErodesAndOpensTheCross()
    {
        var single = new bool[3, 3];
        single[1, 1] = true;

        var dilated = Morphology.Dilate(single);
        Assert.Equal(5, CountSet(dilated));

        var opened = Morphology.Open(dilated);
        Assert.Equal(dilated, opened);

        var closed = Morphology.Close(dilated);
        Assert.Equal(9, CountSet(closed));
    }

    [Fact]
    public void ConvolutionKernels_ApplyTheKnownStencils()
    {
        var impulse = new double[5, 5];
        impulse[2, 2] = 1.0;
        var laplacian = ConvolutionKernels.Laplacian(impulse);

        Assert.Equal(-4.0, laplacian[2, 2], 12);
        Assert.Equal(1.0, laplacian[1, 2], 12);
        Assert.Equal(1.0, laplacian[2, 1], 12);
        Assert.Equal(1.0, laplacian[3, 2], 12);
        Assert.Equal(1.0, laplacian[2, 3], 12);

        var kernel = ConvolutionKernels.GaussianKernel(1.0);
        var total = 0.0;
        foreach (var weight in kernel)
        {
            total += weight;
        }

        Assert.Equal(1.0, total, 12);

        var edge = new double[3, 3]
        {
            { 0.0, 0.0, 1.0 },
            { 0.0, 0.0, 1.0 },
            { 0.0, 0.0, 1.0 },
        };
        Assert.Equal(4.0, ConvolutionKernels.SobelHorizontal(edge)[1, 1], 12);
    }

    private static int CountSet(bool[,] image)
    {
        var count = 0;
        foreach (var cell in image)
        {
            if (cell)
            {
                count++;
            }
        }

        return count;
    }

    private static void AssertRgb(Rgb expected, Rgb actual)
    {
        Assert.Equal(expected.Red, actual.Red, 6);
        Assert.Equal(expected.Green, actual.Green, 6);
        Assert.Equal(expected.Blue, actual.Blue, 6);
    }
}
