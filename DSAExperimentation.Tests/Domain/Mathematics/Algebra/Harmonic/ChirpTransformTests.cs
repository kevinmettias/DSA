using System.Numerics;
using DSAExperimentation.Domain.Mathematics.Algebra.Harmonic;

namespace DSAExperimentation.Tests.Domain.Mathematics.Algebra.Harmonic;

public sealed class ChirpTransformTests
{
    [Theory]
    [InlineData(1)]
    [InlineData(3)]
    [InlineData(8)]
    [InlineData(12)]
    [InlineData(101)]
    public void Forward_IsTheSumItStandsFor(int length)
    {
        var samples = Samples(length);
        var transform = ChirpTransform.Forward(samples);

        for (var frequency = 0; frequency < length; frequency++)
        {
            var sum = samples.Select((sample, index) => sample * Complex.FromPolarCoordinates(1, -2 * Math.PI * (frequency * index % length) / length)).Aggregate(Complex.Add);
            Assert.True((sum - transform[frequency]).Magnitude < 1e-12 * length);
        }
    }

    // For a long transform the square of an index leaves the whole numbers a double can hold unless it is reduced first.
    [Theory]
    [InlineData(6)]
    [InlineData(1009)]
    [InlineData(100_003)]
    public void Inverse_BringsTheSamplesBack(int length)
    {
        var samples = Samples(length);
        var back = ChirpTransform.Inverse(ChirpTransform.Forward(samples));

        Assert.True(samples.Zip(back, (sample, other) => (sample - other).Magnitude).Max() < 1e-12);
    }

    [Fact]
    public void Forward_OfNothingIsNothing() => Assert.Empty(ChirpTransform.Forward([]));

    private static Complex[] Samples(int length)
    {
        var random = new Random(length);

        return [.. Enumerable.Range(0, length).Select(_ => new Complex(random.NextDouble(), random.NextDouble()))];
    }
}
