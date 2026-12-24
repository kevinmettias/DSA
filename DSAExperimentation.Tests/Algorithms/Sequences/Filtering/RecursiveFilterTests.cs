using System.Numerics;
using DSAExperimentation.Algorithms.Sequences.Filtering;

namespace DSAExperimentation.Tests.Algorithms.Sequences.Filtering;

public sealed class RecursiveFilterTests
{
    [Fact]
    public void Next_MixesInputsAndOutputsAsTheEquationSays()
    {
        double[] fromInputs = [0.5, -1, 2, 0.25];
        double[] fromOutputs = [2, -0.6, 0.3];
        double[] inputs = [1, -2, 0.5, 3, 0, 0, 1, 4, -1, 2];
        var outputs = new double[inputs.Length];

        for (var index = 0; index < inputs.Length; index++)
        {
            outputs[index] = (fromInputs.Where((_, back) => back <= index).Select((weight, back) => weight * inputs[index - back]).Sum()
                - fromOutputs.Skip(1).Where((_, back) => back + 1 <= index).Select((weight, back) => weight * outputs[index - back - 1]).Sum()) / 2;
        }

        var filter = new RecursiveFilter(fromInputs, fromOutputs);

        Assert.All(inputs.Zip(outputs), pair => Assert.Equal(pair.Second, filter.Next(pair.First), 12));
        filter.Reset();
        Assert.Equal(outputs[0], filter.Next(inputs[0]), 12);
    }

    // A steady wave comes out as steady, as much larger and later as the response says.
    [Fact]
    public void Response_IsWhatBecomesOfASteadyWave()
    {
        const double Frequency = 0.07;
        var filter = new RecursiveFilter([1, 0.5], [1, -0.8, 0.2]);
        var response = filter.Response(Frequency);
        double[] outputs = [.. Enumerable.Range(0, 400).Select(index => filter.Next(Math.Cos(2 * Math.PI * Frequency * index)))];

        Assert.Equal((response * Complex.FromPolarCoordinates(1, 2 * Math.PI * Frequency * 399)).Real, outputs[^1], 12);
    }

    [Fact]
    public void Constructor_RefusesAFilterThatSaysNothing()
    {
        Assert.Throws<ArgumentException>(() => new RecursiveFilter([], [1]));
        Assert.Throws<ArgumentException>(() => new RecursiveFilter([1], []));
        Assert.Throws<ArgumentException>(() => new RecursiveFilter([1], [0, 1]));
    }
}
