using DSAExperimentation.Operations.Measures.Entropy;
using DSAExperimentation.Transformations.Codes.Channels;

namespace DSAExperimentation.Tests.Transformations.Codes.Channels;

public sealed class BlahutArimotoTests
{
    // The channel that garbles a 1 half of the time carries log2(5/4) bits, with a 1 sent in two of five uses. A typewriter that
    // prints the letter or the next one, as often, carries 13 letters without any doubt.
    [Fact]
    public void Capacity_KnownChannels_IsTheClosedForm()
    {
        var garbled = BlahutArimoto.Capacity([[1, 0], [0.5, 0.5]]);
        Assert.Equal(Math.Log2(1.25), garbled.LowerBound, 1e-9);
        Assert.Equal(0.4, garbled.Input[1], 1e-4);

        double[][] typewriter = [.. Enumerable.Range(0, 26).Select(key => Enumerable.Range(0, 26).Select(letter => letter == key || letter == (key + 1) % 26 ? 0.5 : 0).ToArray())];
        Assert.Equal(Math.Log2(13), BlahutArimoto.Capacity(typewriter).LowerBound, 1e-9);

        Assert.All((double[])[0, 0.03, 0.11, 0.5, 0.9], chance =>
        {
            Assert.Equal(InformationMeasures.BinarySymmetricCapacity(new(chance)), BlahutArimoto.Capacity(CommunicationChannels.BinarySymmetric(new(chance))).LowerBound, 1e-9);
            Assert.Equal(1 - chance, BlahutArimoto.Capacity(CommunicationChannels.BinaryErasure(new(chance))).LowerBound, 1e-9);
        });
        Assert.Equal(0, BlahutArimoto.Capacity([[0.3, 0.7], [0.3, 0.7]]).UpperBound, 1e-12);
        Assert.Throws<ArgumentException>(() => BlahutArimoto.Capacity([[0.3, 0.6]]));
    }

    // The bounds are bounds: the input found carries the lower one, and other inputs do not carry more than the upper one.
    [Fact]
    public void Capacity_RandomChannels_IsReachedAndNotExceeded()
    {
        var random = new Random(1972);

        for (var round = 0; round < 60; round++)
        {
            double[][] channel = [.. Enumerable.Range(0, random.Next(1, 6)).Select(_ => Law(random, 4))];
            var capacity = BlahutArimoto.Capacity(channel, 1e-7);

            Assert.InRange(capacity.UpperBound - capacity.LowerBound, 0, 1e-7);
            Assert.Equal(capacity.LowerBound, Carried(capacity.Input, channel), 1e-9);
            Assert.All(Enumerable.Range(0, 50), _ => Assert.True(Carried(Law(random, channel.Length), channel) <= capacity.UpperBound + 1e-12));
        }
    }

    // A coin that shows 1 with chance p, where a wrong symbol costs 1: the rate is H(p) − H(D) up to D = p, and then 0. The slope
    // at D is log2((1 − D)/D).
    [Fact]
    public void RateDistortion_ALoadedCoin_IsTheDifferenceOfEntropies()
    {
        foreach (var chance in (double[])[0.5, 0.3, 0.1])
        {
            foreach (var wrong in (double[])[0.01, 0.05, 0.2, 0.4])
            {
                var point = BlahutArimoto.RateDistortion([1 - chance, chance], [[0, 1], [1, 0]], Math.Log2((1 - wrong) / wrong));
                var expected = Math.Min(wrong, chance);

                Assert.Equal(expected, point.Distortion, 1e-6);
                Assert.Equal(InformationMeasures.BinaryEntropy(new(chance)) - InformationMeasures.BinaryEntropy(new(expected)), point.Rate, 1e-6);
            }
        }
    }

    // The point has the least rate plus slope times distortion, so no random choice of symbols has less.
    [Fact]
    public void RateDistortion_RandomSources_LiesOnTheTangent()
    {
        var random = new Random(1973);

        for (var round = 0; round < 60; round++)
        {
            var source = Law(random, random.Next(1, 5));
            double[][] distortion = [.. source.Select(_ => Enumerable.Range(0, 4).Select(_ => random.NextDouble() * 5).ToArray())];
            var slope = random.NextDouble() * 4;
            var point = BlahutArimoto.RateDistortion(source, distortion, slope, 1e-7);
            var least = point.Rate + (slope * point.Distortion);

            Assert.Equal(point.Rate, Carried(source, point.Reproduction), 1e-9);

            for (var trial = 0; trial < 50; trial++)
            {
                // Half of the choices are close to the one found, where a mistake would show first.
                var part = trial % 2 == 0 ? 1 : 0.02;
                double[][] other = [.. point.Reproduction.Select(row => row.Zip(Law(random, 4), (own, some) => ((1 - part) * own) + (part * some)).ToArray())];
                var mean = source.Select((weight, from) => weight * other[from].Zip(distortion[from], (share, bad) => share * bad).Sum()).Sum();
                Assert.True(Carried(source, other) + (slope * mean) >= least - 2e-7);
            }
        }
    }

    private static double Carried(double[] input, double[][] channel)
    {
        var joint = new double[input.Length, channel[0].Length];

        for (var row = 0; row < input.Length; row++)
        {
            for (var column = 0; column < channel[0].Length; column++)
            {
                joint[row, column] = input[row] * channel[row][column];
            }
        }

        return InformationMeasures.MutualInformation(joint);
    }

    private static double[] Law(Random random, int size)
    {
        double[] weights = [.. Enumerable.Range(0, size).Select(place => place > 0 && random.Next(4) == 0 ? 0 : random.NextDouble() + 0.001)];
        return [.. weights.Select(weight => weight / weights.Sum())];
    }
}
