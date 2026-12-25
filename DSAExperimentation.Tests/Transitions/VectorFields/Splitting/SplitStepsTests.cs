using DSAExperimentation.Transitions.VectorFields.Splitting;

namespace DSAExperimentation.Tests.Transitions.VectorFields.Splitting;

public sealed class SplitStepsTests
{
    private const double Eccentricity = 0.6;

    // A planet around a sun, at its nearest: the orbit takes 2π, and its energy is -1/2.
    private static readonly PhasePoint Nearest = new([1 - Eccentricity, 0], [0, Math.Sqrt((1 + Eccentricity) / (1 - Eccentricity))]);

    // Measured a third of the way round: over a whole orbit the first order's error cancels.
    [Fact]
    public void Integrate_GainsWithTheStepsWhatTheOrderPromises()
    {
        AssertOrder<DriftKick>(4000);
        AssertOrder<Leapfrog>(1000);
        AssertOrder<TripleLeapfrog>(400);

        static void AssertOrder<TSplitting>(int steps)
            where TSplitting : struct, ISplitting
        {
            var order = Math.Log2(ErrorOf<TSplitting>(steps) / ErrorOf<TSplitting>(2 * steps));
            Assert.InRange(order, TSplitting.Order - 0.2, TSplitting.Order + 0.2);
        }

        static double ErrorOf<TSplitting>(int steps)
            where TSplitting : struct, ISplitting
        {
            const int MostSteps = 20_000;
            var exact = SplitSteps.Integrate<TripleLeapfrog, Planet>(default, Nearest, 2.0 / MostSteps, MostSteps);
            var end = SplitSteps.Integrate<TSplitting, Planet>(default, Nearest, 2.0 / steps, steps);
            return double.Hypot(end.Position[0] - exact.Position[0], end.Position[1] - exact.Position[1]);
        }
    }

    // After a thousand orbits the energy is off by no more than in the first, though the planet is long out of time.
    [Fact]
    public void Integrate_KeepsTheEnergyForAsLongAsOneLikes()
    {
        const int StepsInAnOrbit = 200;
        var (point, worstOfTheFirst, worstOfTheLast) = (Nearest, 0.0, 0.0);

        for (var orbit = 0; orbit < 1000; orbit++)
        {
            for (var part = 0; part < 10; part++)
            {
                point = SplitSteps.Integrate<Leapfrog, Planet>(default, point, 2 * Math.PI / StepsInAnOrbit, StepsInAnOrbit / 10);
                var error = Math.Abs(EnergyOf(point) + 0.5);
                worstOfTheFirst = orbit < 10 ? Math.Max(worstOfTheFirst, error) : worstOfTheFirst;
                worstOfTheLast = orbit >= 990 ? Math.Max(worstOfTheLast, error) : worstOfTheLast;
            }
        }

        Assert.InRange(worstOfTheFirst, 1e-4, 1e-1);
        Assert.InRange(worstOfTheLast, 0, 1.5 * worstOfTheFirst);
        Assert.Equal(TurnOf(Nearest), TurnOf(point), 10);
    }

    [Fact]
    public void Integrate_BackwardsReturnsTheWayItCame()
    {
        AssertReturns<Leapfrog>();
        AssertReturns<TripleLeapfrog>();

        static void AssertReturns<TSplitting>()
            where TSplitting : struct, ISplitting
        {
            var there = SplitSteps.Integrate<TSplitting, Planet>(default, Nearest, 0.01, 500);
            var back = SplitSteps.Integrate<TSplitting, Planet>(default, there, -0.01, 500);

            Assert.True(Math.Abs(there.Position[0] - Nearest.Position[0]) > 0.1);
            Assert.Equal(Nearest.Position[0], back.Position[0], 10);
            Assert.Equal(Nearest.Momentum[1], back.Momentum[1], 10);
        }
    }

    [Fact]
    public void Drifts_AndKicksEachMakeAWholeStep()
    {
        Assert.Equal((1, 1), (DriftKick.Drifts.ToArray().Sum(), DriftKick.Kicks.ToArray().Sum()));
        Assert.Equal((1, 1), (Leapfrog.Drifts.ToArray().Sum(), Leapfrog.Kicks.ToArray().Sum()));
        Assert.Equal(1, TripleLeapfrog.Drifts.ToArray().Sum(), 14);
        Assert.Equal(1, TripleLeapfrog.Kicks.ToArray().Sum(), 14);

        // What makes the errors of the third power cancel.
        Assert.Equal(0, TripleLeapfrog.Kicks.ToArray().Sum(kick => kick * kick * kick), 14);
    }

    private static double EnergyOf(PhasePoint point) =>
        (((point.Momentum[0] * point.Momentum[0]) + (point.Momentum[1] * point.Momentum[1])) / 2) - (1 / double.Hypot(point.Position[0], point.Position[1]));

    private static double TurnOf(PhasePoint point) => (point.Position[0] * point.Momentum[1]) - (point.Position[1] * point.Momentum[0]);

    private readonly struct Planet : ISeparableMotion
    {
        public int Dimension => 2;

        public void Velocity(ReadOnlySpan<double> momentum, Span<double> velocity) => momentum.CopyTo(velocity);

        public void Force(ReadOnlySpan<double> position, Span<double> force)
        {
            var distance = double.Hypot(position[0], position[1]);
            force[0] = -position[0] / (distance * distance * distance);
            force[1] = -position[1] / (distance * distance * distance);
        }
    }
}
