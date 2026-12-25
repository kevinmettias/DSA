using DSAExperimentation.Relations.Orders.Preferences;

namespace DSAExperimentation.Tests.Relations.Orders.Preferences;

public sealed class AllaisParadoxTests
{
    [Fact]
    public void Choices_TogetherHaveNoUtility_ThoughEachAloneHasOne()
    {
        Assert.Null(RevealedExpectation.Utilities(AllaisParadox.Choices));
        Assert.All(AllaisParadox.Choices, choice => Assert.NotNull(RevealedExpectation.Utilities([choice])));
        Assert.NotNull(RevealedExpectation.Utilities([AllaisParadox.Choices[0], Reversed(AllaisParadox.Choices[1])]));

        static (double[] Taken, double[] Left) Reversed((double[] Taken, double[] Left) choice) => (choice.Left, choice.Taken);
    }

    // With the chances distorted as in prospect theory, and utility that rises slowly, one chooser makes both choices.
    [Theory]
    [InlineData(0.61, true)]
    [InlineData(1.0, false)]
    public void Choices_AreMadeByAChooserWhoDistortsChances(double distortion, bool expected)
    {
        var chooser = new ProspectPreference(0.2, 1.0, distortion, distortion);

        Assert.Equal(expected, AllaisParadox.Choices.All(choice => Worth(choice.Taken) > Worth(choice.Left)));

        double Worth(double[] chances) => chooser.Evaluate([.. AllaisParadox.Outcomes.Zip(chances)]);
    }
}
