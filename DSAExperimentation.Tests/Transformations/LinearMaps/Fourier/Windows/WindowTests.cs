using System.Numerics;
using DSAExperimentation.Transformations.LinearMaps.Fourier;
using DSAExperimentation.Transformations.LinearMaps.Fourier.Windows;

namespace DSAExperimentation.Tests.Transformations.LinearMaps.Fourier.Windows;

public sealed class WindowTests
{
    // How loud the loudest side lobe is, in decibels below the middle, as Harris's table (1978) has it.
    [Fact]
    public void Weight_HasTheSideLobesOfTheTables()
    {
        Assert.Equal(-13.3, LoudestSideLobe(default(RectangularWindow)), 0.2);
        Assert.Equal(-31.5, LoudestSideLobe(default(HannWindow)), 0.2);
        Assert.Equal(-42.7, LoudestSideLobe(default(HammingWindow)), 0.5);
        Assert.Equal(-58.1, LoudestSideLobe(default(BlackmanWindow)), 0.3);
    }

    // The larger the number, the quieter and the wider.
    [Fact]
    public void Weight_OfKaisersWindowTradesWidthForQuiet()
    {
        Assert.Equal(LoudestSideLobe(default(RectangularWindow)), LoudestSideLobe(new KaiserWindow(0)), 9);
        Assert.InRange(LoudestSideLobe(new KaiserWindow(5)), -40, -34);
        Assert.InRange(LoudestSideLobe(new KaiserWindow(8.6)), -68, -60);
        Assert.Equal(1 / 1.2660658777520084, new KaiserWindow(1).Weight(1), 14);
    }

    [Fact]
    public void Weight_IsOneInTheMiddleAndEven()
    {
        AssertShape(default(RectangularWindow), 1);
        AssertShape(default(HannWindow), 0);
        AssertShape(default(HammingWindow), 0.08);
        AssertShape(default(BlackmanWindow), 0);

        static void AssertShape<TWindow>(TWindow window, double atTheEnds)
            where TWindow : struct, IWindow
        {
            Assert.Equal(1, window.Weight(0), 14);
            Assert.Equal(atTheEnds, window.Weight(-1), 14);
            Assert.Equal(window.Weight(-0.3), window.Weight(0.3), 14);
        }
    }

    private static double LoudestSideLobe<TWindow>(TWindow window)
        where TWindow : struct, IWindow
    {
        const int Length = 256;
        var padded = new Complex[Length * 64];

        for (var index = 0; index <= Length; index++)
        {
            padded[index] = window.Weight((2.0 * index / Length) - 1);
        }

        double[] heights = [.. FastFourierTransform.Forward(padded).Take(padded.Length / 2).Select(value => value.Magnitude)];
        var valley = Enumerable.Range(1, heights.Length - 2).First(index => heights[index] < heights[index + 1]);

        return 20 * Math.Log10(heights.Skip(valley).Max() / heights[0]);
    }
}
