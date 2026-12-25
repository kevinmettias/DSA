using DSAExperimentation.Transitions.VectorFields;
using DSAExperimentation.Transitions.VectorFields.Implicit;
using DSAExperimentation.Transitions.VectorFields.RungeKutta;

namespace DSAExperimentation.Tests.Transitions.VectorFields.Implicit;

public sealed class ImplicitStepsTests
{
    // Pulled towards the cosine a thousand times faster than the cosine changes.
    private static readonly FieldOf Pulled = new(1, (time, state, velocity) => velocity[0] = (-1000 * (state[0] - Math.Cos(time))) - Math.Sin(time));

    [Fact]
    public void Integrate_IsStableWhereExplicitStepsExplode()
    {
        Assert.False(Math.Abs(EvenSteps.Integrate<ClassicTableau, FieldOf>(Pulled, 0, [0], 2, 100).End[0]) < 1e10);
        Assert.Equal(Math.Cos(2), ImplicitSteps.Integrate<BackwardEuler, FieldOf>(Pulled, 0, [0], 2, 100).End[0], 4);
    }

    [Fact]
    public void Integrate_GainsWithTheStepsWhatTheRulePromises()
    {
        Assert.InRange(OrderOf<BackwardEuler>(), 0.9, 1.1);
        Assert.InRange(OrderOf<ImplicitTrapezoid>(), 1.9, 2.1);

        static double OrderOf<TRule>()
            where TRule : struct, IImplicitRule =>
            Math.Log2(ErrorOf<TRule>(100) / ErrorOf<TRule>(200));

        // y' = -y² from 1 is 1/(1 + t).
        static double ErrorOf<TRule>(int steps)
            where TRule : struct, IImplicitRule =>
            Math.Abs(ImplicitSteps.Integrate<TRule, FieldOf>(new(1, (_, state, velocity) => velocity[0] = -state[0] * state[0]), 0, [1], 1, steps).End[0] - 0.5);
    }

    // Robertson's reaction (1966), the usual test of stiff solvers, whose rates differ by nine powers of ten. The values at
    // t = 40 are those printed in the documentation of LSODE.
    [Fact]
    public void Integrate_FollowsRobertsonsReaction()
    {
        var reaction = new FieldOf(3, (_, state, velocity) =>
        {
            var (slow, back, fast) = (0.04 * state[0], 1e4 * state[1] * state[2], 3e7 * state[1] * state[1]);
            (velocity[0], velocity[1], velocity[2]) = (back - slow, slow - back - fast, fast);
        });
        var path = ImplicitSteps.Integrate<ImplicitTrapezoid, FieldOf>(reaction, 0, [1, 0, 0], 40, 4000);

        Assert.True(path.HasArrived);
        Assert.Equal(0.7158, path.End[0], tolerance: 1e-4);
        Assert.Equal(9.185e-6, path.End[1], tolerance: 1e-9);
        Assert.Equal(0.2842, path.End[2], tolerance: 1e-4);
        Assert.Equal(1, path.End.Sum(), 9);
    }

    [Fact]
    public void Integrate_StopsWhereAStepHasNoEnd()
    {
        // y' = 1 + y² reaches infinity at π/2, and a step past it has nowhere to end.
        var path = ImplicitSteps.Integrate<BackwardEuler, FieldOf>(new(1, (_, state, velocity) => velocity[0] = 1 + (state[0] * state[0])), 0, [0], 3, 30);

        Assert.False(path.HasArrived);
        Assert.InRange(path.Times[^1], 1, 1.7);
    }
}
