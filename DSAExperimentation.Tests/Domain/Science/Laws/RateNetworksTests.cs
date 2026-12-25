using DSAExperimentation.Domain.Science.Laws;
using DSAExperimentation.Transitions.VectorFields;
using DSAExperimentation.Transitions.VectorFields.RungeKutta;

namespace DSAExperimentation.Tests.Domain.Science.Laws;

public sealed class RateNetworksTests
{
    private static IReadOnlyList<double> EulerStep(MassActionField field, double step, params double[] state) =>
        EvenSteps.Integrate<EulerTableau, MassActionField>(field, 0.0, state, step, 1).End;

    private static IReadOnlyList<double> Follow(MassActionField field, double time, params double[] state) =>
        EvenSteps.Integrate<ClassicTableau, MassActionField>(field, 0.0, state, time, 4000).End;

    [Fact]
    public void LimitedGrowth_AtItsCapacity_StandsStill()
    {
        Assert.Equal(100.0, EulerStep(RateNetworks.LimitedGrowth(0.5, 100.0), 0.1, 100.0)[0], 12);
        Assert.Equal(10.45, EulerStep(RateNetworks.LimitedGrowth(0.5, 100.0), 0.1, 10.0)[0], 12);
    }

    // The solution is known: K / (1 + (K/x − 1)·e^(−rt)).
    [Fact]
    public void LimitedGrowth_FollowedAccurately_IsTheKnownCurve() => Assert.Equal(
        100.0 / (1.0 + (9.0 * Math.Exp(-2.0))), Follow(RateNetworks.LimitedGrowth(0.5, 100.0), 4.0, 10.0)[0], 8);

    [Fact]
    public void PredatorAndPrey_AtTheirBalance_StandStill()
    {
        Assert.Equal([1.0, 1.0], EulerStep(RateNetworks.PredatorAndPrey(1.0, 1.0, 1.0, 1.0), 0.1, 1.0, 1.0));

        var grown = EulerStep(RateNetworks.PredatorAndPrey(1.0, 0.5, 0.5, 0.2), 0.1, 2.0, 0.5);
        Assert.Equal(2.15, grown[0], 12);
        Assert.Equal(0.54, grown[1], 12);
    }

    // Volterra found the quantity that stays the same all the way round.
    [Fact]
    public void PredatorAndPrey_AllTheWayRound_KeepVolterrasQuantity()
    {
        static double Kept(IReadOnlyList<double> state) => state[0] - Math.Log(state[0]) + state[1] - Math.Log(state[1]);
        double[] start = [2.0, 0.5];

        Assert.Equal(Kept(start), Kept(Follow(RateNetworks.PredatorAndPrey(1.0, 1.0, 1.0, 1.0), 20.0, start)), 8);
    }

    [Fact]
    public void Epidemic_AtEveryStep_LosesNobody()
    {
        var next = EulerStep(RateNetworks.Epidemic(0.5, 0.2), 0.1, 0.9, 0.1, 0.0);

        Assert.Equal(1.0, next.Sum(), 12);
        Assert.Equal(0.1025, next[1], 12);
        Assert.Equal(0.002, next[2], 12);
    }

    [Fact]
    public void Compartment_WithAnEvenInflow_FillsToWhereAsMuchLeaves()
    {
        Assert.Equal(2.0, EulerStep(RateNetworks.Compartment(2.0, 1.0), 1.0, 1.0)[0], 12);
        Assert.Equal(2.0 - Math.Exp(-1.0), Follow(RateNetworks.Compartment(2.0, 1.0), 1.0, 1.0)[0], 9);
    }
}
