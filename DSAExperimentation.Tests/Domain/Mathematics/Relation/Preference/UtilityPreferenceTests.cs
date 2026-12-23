using DSAExperimentation.Domain.Mathematics.Relation.Preference;

namespace DSAExperimentation.Tests.Domain.Mathematics.Relation.Preference;

// Preferences are reflexive and transitive.
public sealed class UtilityPreferenceTests
{
    [Fact]
    public void UtilityPreference_IsReflexiveAndTransitive()
    {
        IPreference<double> preference = new UtilityPreference<double>(new LinearUtility());
        double[] items = [1, 2, 3];

        foreach (var left in items)
        {
            Assert.True(preference.AtLeastAsGoodAs(left, left));

            foreach (var middle in items)
            {
                foreach (var right in items)
                {
                    if (preference.AtLeastAsGoodAs(left, middle) && preference.AtLeastAsGoodAs(middle, right))
                    {
                        Assert.True(preference.AtLeastAsGoodAs(left, right));
                    }
                }
            }
        }
    }

    private sealed class LinearUtility : IUtility<double>
    {
        public double Utility(double item) => item;
    }
}
