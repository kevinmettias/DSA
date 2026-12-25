using DSAExperimentation.Transitions.VectorFields;
using DSAExperimentation.Transitions.VectorFields.RungeKutta;

namespace DSAExperimentation.Tests.Transitions.VectorFields.RungeKutta;

public sealed class EvenStepsTests
{
    // y' = y cos t from y(0) = 1 is e^(sin t): the time counts, and it is not linear in it.
    private static readonly FieldOf Swinging = new(1, (time, state, velocity) => velocity[0] = state[0] * Math.Cos(time));

    [Fact]
    public void Integrate_GainsWithTheStepsWhatTheOrderPromises()
    {
        AssertOrder<EulerTableau>(2000);
        AssertOrder<MidpointTableau>(200);
        AssertOrder<ClassicTableau>(50);
        AssertOrder<BogackiShampineTableau>(100);
        AssertOrder<DormandPrinceTableau>(40);

        static void AssertOrder<TTableau>(int steps)
            where TTableau : struct, IButcherTableau
        {
            var ratio = ErrorOf<TTableau>(steps) / ErrorOf<TTableau>(2 * steps);
            Assert.InRange(Math.Log2(ratio), TTableau.Order - 0.15, TTableau.Order + 0.15);
        }

        static double ErrorOf<TTableau>(int steps)
            where TTableau : struct, IButcherTableau =>
            Math.Abs(EvenSteps.Integrate<TTableau, FieldOf>(Swinging, 0, [1], 2, steps).End[0] - Math.Exp(Math.Sin(2)));
    }

    // One step of each for y' = y is the start of the exponential series.
    [Fact]
    public void Integrate_InOneStepTakesTheSeriesOfTheExponential()
    {
        var growth = new FieldOf(1, (_, state, velocity) => velocity[0] = state[0]);

        Assert.Equal(2, EvenSteps.Integrate<EulerTableau, FieldOf>(growth, 0, [1], 1, 1).End[0], 14);
        Assert.Equal(2.5, EvenSteps.Integrate<MidpointTableau, FieldOf>(growth, 0, [1], 1, 1).End[0], 14);
        Assert.Equal(1 + 1 + (1.0 / 2) + (1.0 / 6) + (1.0 / 24), EvenSteps.Integrate<ClassicTableau, FieldOf>(growth, 0, [1], 1, 1).End[0], 14);
    }

    // A method whose last look is where the next step begins looks once less in every step.
    [Fact]
    public void Integrate_LooksOnceWhereTwoStepsMeet()
    {
        Assert.Equal((6 * 10) + 1, EvenSteps.Integrate<DormandPrinceTableau, FieldOf>(Swinging, 0, [1], 1, 10).Evaluations);
        Assert.Equal(4 * 10, EvenSteps.Integrate<ClassicTableau, FieldOf>(Swinging, 0, [1], 1, 10).Evaluations);
    }

    [Fact]
    public void Integrate_GivesEveryPointAndGoesBackwardsToo()
    {
        var there = EvenSteps.Integrate<ClassicTableau, FieldOf>(Swinging, 0, [1], 2, 100);
        var back = EvenSteps.Integrate<ClassicTableau, FieldOf>(Swinging, 2, [.. there.End], 0, 100);

        Assert.Equal(101, there.Times.Count);
        Assert.Equal(Math.Exp(Math.Sin(1)), there.States[50][0], 7);
        Assert.Equal(1, back.End[0], 8);
        Assert.Equal((0, 2), (back.Times[^1], back.Times[0]));
    }
}
