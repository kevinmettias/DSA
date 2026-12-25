using DSAExperimentation.Relations.Orders.Preferences;

namespace DSAExperimentation.Tests.Relations.Orders.Preferences;

// The expected values were computed apart from the library, with fifty digits.
public sealed class ProspectPreferenceTests
{
    [Theory]
    [InlineData(0.01, 0.0552661368)]
    [InlineData(0.1, 0.1863025664)]
    [InlineData(0.5, 0.4206393543)]
    [InlineData(0.9, 0.7117160639)]
    [InlineData(0.99, 0.9115837526)]
    [InlineData(0.0, 0.0)]
    [InlineData(1.0, 1.0)]
    public void Weight_FollowsTheMeasuredCurve(double probability, double expected) =>
        Assert.Equal(expected, ProspectPreference.Weight(new(probability), 0.61), 9);

    [Fact]
    public void Gambles_HaveTheValuesOfTheMeasuredMedians()
    {
        var chooser = ProspectPreference.Measured;

        Assert.Equal(57.5439937337, chooser.Value(100.0), 9);
        Assert.Equal(-129.4739859009, chooser.Value(-100.0), 9);
        Assert.Equal(-34.5743092162, chooser.Evaluate((100.0, 0.5), (-100.0, 0.5)), 9);
        Assert.Equal(37.2137494438, chooser.Evaluate((100.0, 0.3), (-50.0, 0.2), (200.0, 0.5)), 9);
        Assert.Equal(-111.1042094423, chooser.Evaluate((-100.0, 0.5), (-200.0, 0.2), (-10.0, 0.3)), 9);
    }

    [Fact]
    public void OnePerson_BuysALotteryTicketAndInsurance()
    {
        var chooser = ProspectPreference.Measured;

        Assert.True(chooser.Evaluate((5000.0, 0.001), (0.0, 0.999)) > chooser.Value(5.0));
        Assert.True(chooser.Evaluate((-5000.0, 0.001), (0.0, 0.999)) < chooser.Value(-5.0));
    }

    // No expected utility prefers the certain million and also the smaller chance of five.
    [Theory]
    [InlineData(0.61, true)]
    [InlineData(1.0, false)]
    public void TheAllaisChoices_NeedDistortedProbabilities(double distortion, bool expected)
    {
        var chooser = new ProspectPreference(0.2, 1.0, distortion, distortion);

        var prefersCertainty = chooser.Value(1.0) > chooser.Evaluate((5.0, 0.10), (1.0, 0.89), (0.0, 0.01));
        var prefersSmallerChance = chooser.Evaluate((5.0, 0.10), (0.0, 0.90)) > chooser.Evaluate((1.0, 0.11), (0.0, 0.89));

        Assert.Equal(expected, prefersCertainty && prefersSmallerChance);
    }

    [Fact]
    public void WithAllParametersOne_TheValueIsTheMean() =>
        Assert.Equal(-0.5, new ProspectPreference(1.0, 1.0, 1.0, 1.0).Evaluate((10.0, 0.25), (-6.0, 0.5), (0.0, 0.25)), 12);

    [Fact]
    public void ProbabilitiesThatDoNotAddUp_AreRefused() =>
        Assert.Throws<ArgumentException>(() => ProspectPreference.Measured.Evaluate((1.0, 0.5)));
}
