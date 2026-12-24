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

    // Dilation is the Minkowski sum, so a single cell becomes a copy of the element placed on that cell.
    [Fact]
    public void Morphology_DilationStampsTheElementOnEachCell()
    {
        (int Dx, int Dy)[] element = [(0, 0), (1, 0), (2, 0), (0, 1)];
        var single = new bool[4, 5];
        single[1, 1] = true;

        var dilated = Morphology.Dilate(single, element);

        Assert.Equal(4, CountSet(dilated));
        Assert.True(dilated[1, 1] && dilated[1, 2] && dilated[1, 3] && dilated[2, 1]);
    }

    // Dilation and erosion by one element are adjoint: the dilation of A lies in B exactly when A lies in the
    // erosion of B. An opening then never adds a cell and a closing never removes one.
    [Fact]
    public void Morphology_DilationIsAdjointToErosionForAnAsymmetricElement()
    {
        (int Dx, int Dy)[] element = [(1, 0), (1, 1), (0, 2)];
        var random = new Random(20261223);
        var held = 0;

        for (var pair = 0; pair < 2000; pair++)
        {
            var (inner, outer) = (RandomImage(random, 0.1), RandomImage(random, 0.9));
            var dilationInside = IsSubset(Morphology.Dilate(inner, element), outer);
            held += dilationInside ? 1 : 0;

            Assert.Equal(dilationInside, IsSubset(inner, Morphology.Erode(outer, element)));
            Assert.True(IsSubset(Morphology.Open(outer, element), outer));
            Assert.True(IsSubset(inner, Morphology.Close(inner, element)));
        }

        Assert.InRange(held, 200, 1800);
    }

    // Convolving an impulse gives back the kernel; correlating with it gives the kernel turned by half a turn.
    [Fact]
    public void Convolve_OfAnImpulseIsTheKernel()
    {
        var kernel = new double[,] { { 1.0, 2.0, 3.0 }, { 4.0, 5.0, 6.0 }, { 7.0, 8.0, 9.0 } };
        var impulse = new double[3, 3];
        impulse[1, 1] = 1.0;

        Assert.Equal(kernel, ConvolutionKernels.Convolve(impulse, kernel));
        Assert.Equal(
            new double[,] { { 9.0, 8.0, 7.0 }, { 6.0, 5.0, 4.0 }, { 3.0, 2.0, 1.0 } },
            ConvolutionKernels.Correlate(impulse, kernel));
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

    private static bool[,] RandomImage(Random random, double density)
    {
        var image = new bool[4, 4];
        for (var cell = 0; cell < image.Length; cell++)
        {
            image[cell / 4, cell % 4] = random.NextDouble() < density;
        }

        return image;
    }

    private static bool IsSubset(bool[,] inner, bool[,] outer) =>
        inner.Cast<bool>().Zip(outer.Cast<bool>()).All(pair => !pair.First || pair.Second);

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
