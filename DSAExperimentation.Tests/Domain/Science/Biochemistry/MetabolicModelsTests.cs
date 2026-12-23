using DSAExperimentation.Domain.Science.Biochemistry;

namespace DSAExperimentation.Tests.Domain.Science.Biochemistry;

public sealed class MetabolicModelsTests
{
    [Fact]
    public void MetabolicModels_CheckSteadyStateAndGhkVoltage()
    {
        double[,] stoichiometry =
        {
            { -1, 1, 0 },
            { 0, -1, 1 },
        };
        Assert.True(MetabolicModels.IsSteadyState(stoichiometry, [1, 1, 1]));
        Assert.False(MetabolicModels.IsSteadyState(stoichiometry, [1, 2, 1]));

        // The first metabolite balances and the second does not.
        Assert.False(MetabolicModels.IsSteadyState(stoichiometry, [1, 1, 2]));

        var voltage = MetabolicModels.GhkVoltageMv(
            37,
            1.0, 5, 140,
            0.05, 145, 12,
            0.45, 110, 10);
        Assert.InRange(voltage, -90, -20);
    }
}
