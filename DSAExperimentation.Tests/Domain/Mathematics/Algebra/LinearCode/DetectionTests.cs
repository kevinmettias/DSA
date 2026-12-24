using DSAExperimentation.Domain.Mathematics.Algebra.LinearCode;

namespace DSAExperimentation.Tests.Domain.Mathematics.Algebra.LinearCode;

public sealed class DetectionTests
{
    [Fact]
    public void Detection_UsesLikelihoodsAndPriors()
    {
        Assert.Equal(1, Detection.MaximumLikelihood([0.2, 0.3]));
        Assert.Equal(0, Detection.MaximumLikelihood([0.4, 0.1]));
        Assert.Equal(0, Detection.MaximumAposteriori([0.8, 0.2], [0.4, 0.3]));
        Assert.Equal(1, Detection.MaximumAposteriori([0.2, 0.8], [0.4, 0.3]));
        Assert.Equal(2, Detection.MaximumAposteriori([0.3, 0.3, 0.4], [0.2, 0.1, 0.3]));
    }

    // Against every way to answer each reception with a signal: none is right more often.
    [Fact]
    public void MaximumAposteriori_IsRightAtLeastAsOftenAsAnyRule()
    {
        double[] priors = [0.5, 0.3, 0.2];
        double[][] channel = [[0.6, 0.3, 0.1], [0.2, 0.5, 0.3], [0.1, 0.3, 0.6]];
        int[] rule = [.. Enumerable.Range(0, 3).Select(reception => Detection.MaximumAposteriori(priors, [.. channel.Select(row => row[reception])]))];

        var best = Enumerable.Range(0, 27).Select(code => new[] { code % 3, code / 3 % 3, code / 9 }).Max(RightWith);

        Assert.Equal(best, RightWith(rule), 1e-15);

        double RightWith(int[] answers) => answers.Select((signal, reception) => priors[signal] * channel[signal][reception]).Sum();
    }

    [Fact]
    public void Detection_RefusesNoSignalsAndNegativeLikelihoods()
    {
        Assert.Throws<ArgumentException>(() => Detection.MaximumLikelihood([]));
        Assert.Throws<ArgumentException>(() => Detection.MaximumLikelihood([0.5, -0.1]));
        Assert.Throws<ArgumentException>(() => Detection.MaximumAposteriori([1.0], [0.5, 0.1]));
        Assert.Throws<ArgumentException>(() => Detection.MaximumAposteriori([1.5, 0], [0.5, 0.1]));
    }
}
