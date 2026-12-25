using DSAExperimentation.Products.Sequences.Filtering;
using DSAExperimentation.Transformations.LinearMaps.Fourier.Windows;

namespace DSAExperimentation.Tests.Products.Sequences.Filtering;

public sealed class FilterDesignsTests
{
    // Butterworth's curve: 1 over the root of 1 + (f/edge)^(2·order), the frequencies bent by the tangent.
    [Theory]
    [InlineData(1)]
    [InlineData(2)]
    [InlineData(5)]
    [InlineData(8)]
    public void Butterworth_HasTheFlattestCurve(int order)
    {
        const double Edge = 0.1;
        var (low, high) = (FilterDesigns.ButterworthLowPass(Edge, order), FilterDesigns.ButterworthHighPass(Edge, order));

        foreach (var frequency in new[] { 0.001, 0.05, Edge, 0.15, 0.3, 0.45 })
        {
            var share = Math.Pow(Math.Tan(Math.PI * frequency) / Math.Tan(Math.PI * Edge), 2 * order);

            Assert.Equal(1 / Math.Sqrt(1 + share), low.Response(frequency).Magnitude, 10);
            Assert.Equal(Math.Sqrt(share / (1 + share)), high.Response(frequency).Magnitude, 10);
        }

        Assert.Equal(Math.Sqrt(0.5), low.Response(Edge).Magnitude, 12);
    }

    // The textbook's half-band filter of order 2: 0.2929, 0.5858, 0.2929 over 1, 0, 0.1716.
    [Fact]
    public void ButterworthLowPass_OfOrderTwoIsTheTextbooks()
    {
        var filter = FilterDesigns.ButterworthLowPass(0.25, 2);
        double[] response = [.. new[] { 1.0, 0, 0, 0 }.Select(filter.Next)];
        var (outer, back) = (1 - Math.Sqrt(0.5), 3 - (2 * Math.Sqrt(2)));

        Assert.Equal(outer, response[0], 14);
        Assert.Equal(2 * outer, response[1], 14);
        Assert.Equal(outer - (back * outer), response[2], 14);
        Assert.Equal(-back * 2 * outer, response[3], 14);
        filter.Reset();
        Assert.Equal(outer, filter.Next(1), 14);
    }

    // Hamming's window leaves ripples of about a five-hundredth, and an edge 3.3 samples over the length wide.
    [Fact]
    public void LowPass_LetsThroughWhatIsBelowTheEdge()
    {
        const int Length = 101;
        var (low, high) = (FilterDesigns.LowPass(0.2, Length, default(HammingWindow)), FilterDesigns.HighPass(0.2, Length, default(HammingWindow)));

        foreach (var frequency in new[] { 0, 0.05, 0.1, 0.18, 0.22, 0.3, 0.4, 0.5 })
        {
            Assert.Equal(frequency < 0.2 ? 1 : 0, low.Response(frequency).Magnitude, 0.004);
            Assert.Equal(frequency < 0.2 ? 0 : 1, high.Response(frequency).Magnitude, 0.004);
        }

        Assert.Equal(1, low.Response(0).Magnitude, 13);
        Assert.Equal(0, high.Response(0).Magnitude, 13);
        Assert.Equal(0.5, low.Response(0.2).Magnitude, 0.01);
    }

    // Every wave comes out later by the same half of the length, so a slow signal keeps its shape.
    [Fact]
    public void LowPass_DelaysEverythingByHalfItsLength()
    {
        static double Signal(int index) => Math.Sin(0.05 * index) + (0.5 * Math.Cos(0.11 * index));

        var filter = FilterDesigns.LowPass(0.2, 61, default(BlackmanWindow));
        double[] output = [.. Enumerable.Range(0, 400).Select(index => filter.Next(Signal(index)))];

        Assert.All(Enumerable.Range(100, 300), index => Assert.Equal(Signal(index - 30), output[index], 0.001));
    }

    [Fact]
    public void LowPass_RefusesAnEdgeOrALengthItCannotHave()
    {
        Assert.Throws<ArgumentOutOfRangeException>(() => FilterDesigns.LowPass(0.5, 11, default(HannWindow)));
        Assert.Throws<ArgumentOutOfRangeException>(() => FilterDesigns.ButterworthLowPass(0, 2));
        Assert.Throws<ArgumentOutOfRangeException>(() => FilterDesigns.ButterworthHighPass(0.1, 0));
        Assert.Throws<ArgumentException>(() => FilterDesigns.HighPass(0.1, 10, default(HannWindow)));
    }
}
