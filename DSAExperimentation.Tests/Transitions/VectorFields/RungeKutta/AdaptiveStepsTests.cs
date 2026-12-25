using DSAExperimentation.Transitions.VectorFields;
using DSAExperimentation.Transitions.VectorFields.RungeKutta;

namespace DSAExperimentation.Tests.Transitions.VectorFields.RungeKutta;

public sealed class AdaptiveStepsTests
{
    // Arenstorf's orbit (1963), from Hairer, Nørsett and Wanner: a small body between the earth and the moon that comes
    // back to where it began, but only when every passage by the moon is followed closely.
    private const double Moon = 0.012277471;
    private const double Period = 17.0652165601579625588917206249;
    private static readonly double[] Launch = [0.994, 0, 0, -2.00158510637908252240537862224];

    private static readonly FieldOf BetweenEarthAndMoon = new(4, (_, state, velocity) =>
    {
        var (x, y, u, v) = (state[0], state[1], state[2], state[3]);
        var toEarth = Math.Pow(((x + Moon) * (x + Moon)) + (y * y), 1.5);
        var toMoon = Math.Pow(((x - 1 + Moon) * (x - 1 + Moon)) + (y * y), 1.5);
        velocity[0] = u;
        velocity[1] = v;
        velocity[2] = x + (2 * v) - ((1 - Moon) * (x + Moon) / toEarth) - (Moon * (x - 1 + Moon) / toMoon);
        velocity[3] = y - (2 * u) - ((1 - Moon) * y / toEarth) - (Moon * y / toMoon);
    });

    [Fact]
    public void Integrate_ClosesArenstorfsOrbit()
    {
        var orbit = AdaptiveSteps.Integrate<DormandPrinceTableau, FieldOf>(BetweenEarthAndMoon, 0, Launch, Period, 1e-12, 1e-12);
        var steps = orbit.Times.Zip(orbit.Times.Skip(1), (time, next) => next - time).ToArray();

        Assert.True(orbit.HasArrived);
        Assert.Equal(Launch[0], orbit.End[0], 5);
        Assert.Equal(Launch[1], orbit.End[1], 5);
        Assert.True(steps.Max() > 100 * steps.Min(), "long steps between passages and short ones by the moon");
        Assert.InRange(orbit.Evaluations, 1000, 30_000);
    }

    // A tolerance a thousand times smaller makes the error about as much smaller.
    [Fact]
    public void Integrate_ComesNearerWithTheTolerance()
    {
        AssertFollows<DormandPrinceTableau>();
        AssertFollows<BogackiShampineTableau>();

        static void AssertFollows<TTableau>()
            where TTableau : struct, IEmbeddedTableau
        {
            var (rough, fine) = (ErrorOf<TTableau>(1e-5), ErrorOf<TTableau>(1e-8));
            Assert.InRange(rough, 1e-8, 1e-3);
            Assert.InRange(rough / fine, 100, 10_000);
        }

        static double ErrorOf<TTableau>(double tolerance)
            where TTableau : struct, IEmbeddedTableau
        {
            var spring = new FieldOf(2, (_, state, velocity) => (velocity[0], velocity[1]) = (state[1], -state[0]));
            var end = AdaptiveSteps.Integrate<TTableau, FieldOf>(spring, 0, [1, 0], 20, tolerance, tolerance).End;
            return double.Hypot(end[0] - Math.Cos(20), end[1] + Math.Sin(20));
        }
    }

    // y' = y² from 1 is 1/(1 - t), which is gone at t = 1. The method gets there and no farther.
    [Fact]
    public void Integrate_SaysWhereAPathLeavesForInfinity()
    {
        var path = AdaptiveSteps.Integrate<DormandPrinceTableau, FieldOf>(new(1, (_, state, velocity) => velocity[0] = state[0] * state[0]), 0, [1], 2);

        Assert.False(path.HasArrived);
        Assert.Equal(1, path.Times[^1], 6);
    }

    // y' = -√y from 1 is (1 - t/2)², all but gone at the end. Steps chosen roughly look below 0, where there is no root,
    // and are taken back.
    [Fact]
    public void Integrate_TakesBackAStepOutOfTheFieldsDomain()
    {
        var looksOutside = 0;
        var emptying = new FieldOf(1, (_, state, velocity) =>
        {
            looksOutside += state[0] >= 0 ? 0 : 1;
            velocity[0] = -Math.Sqrt(state[0]);
        });
        var path = AdaptiveSteps.Integrate<DormandPrinceTableau, FieldOf>(emptying, 0, [1], 1.9, 1e-3, 1e-3);

        Assert.True(looksOutside > 0);
        Assert.True(path.HasArrived);
        Assert.InRange(path.End[0], 0.0024, 0.0028);
    }

    [Fact]
    public void Integrate_GoesBackwardsAndNowhere()
    {
        var growth = new FieldOf(1, (_, state, velocity) => velocity[0] = state[0]);
        var nowhere = AdaptiveSteps.Integrate<DormandPrinceTableau, FieldOf>(growth, 3, [5], 3);

        Assert.Equal(Math.Exp(-3), AdaptiveSteps.Integrate<DormandPrinceTableau, FieldOf>(growth, 3, [1], 0).End[0], 7);
        Assert.True(nowhere.HasArrived);
        Assert.Equal([5.0], nowhere.End);
    }
}
