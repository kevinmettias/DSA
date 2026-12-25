using DSAExperimentation.Transformations.RealFunctions.Roots;

namespace DSAExperimentation.Transitions.VectorFields.Implicit;

// Where a field pulls hard towards a slow path, a step that only knows where it starts overshoots unless it is as
// short as the pull is hard, however smooth the path. A step that asks where to end so that the velocity there
// leads back is stable at any length, and costs the solution of equations.
/// <summary>Follows a field in even steps, each of which solves for its end.</summary>
public static class ImplicitSteps
{
    /// <summary>Follows the field from a point.</summary>
    /// <typeparam name="TRule">What the velocities at both ends count for.</typeparam>
    /// <typeparam name="TField">The field.</typeparam>
    /// <param name="field">The field.</param>
    /// <param name="start">The time at the point.</param>
    /// <param name="state">The point.</param>
    /// <param name="end">The time to arrive at.</param>
    /// <param name="steps">How many steps.</param>
    /// <returns>The points, up to the first whose equations could not be solved.</returns>
    public static Trajectory Integrate<TRule, TField>(TField field, double start, ReadOnlySpan<double> state, double end, int steps)
        where TRule : struct, IImplicitRule
        where TField : ITimeVaryingField
    {
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(steps);
        ArgumentOutOfRangeException.ThrowIfNotEqual(state.Length, field.Dimension, nameof(state));
        var evaluations = 0;
        List<double> times = [start];
        List<double[]> states = [state.ToArray()];

        for (var index = 1; index <= steps; index++)
        {
            var (time, from, next) = (times[^1], states[^1], start + ((end - start) * index / steps));
            var step = next - time;
            var known = VelocityAt(time, from);
            double[] fixedPart = [.. from.Zip(known, (value, velocity) => value + (step * (1 - TRule.ShareOfTheEnd) * velocity))];
            var root = NewtonSystem.Solve(point => LeftOver(point, VelocityAt(next, point), fixedPart, step * TRule.ShareOfTheEnd), from);

            if (!root.HasConverged)
            {
                break;
            }

            times.Add(next);
            states.Add([.. root.Values]);
        }

        return new(times, states, evaluations, times.Count == steps + 1);

        double[] VelocityAt(double time, double[] point)
        {
            var velocity = new double[point.Length];
            field.Velocity(time, point, velocity);
            evaluations++;

            return velocity;
        }
    }

    private static double[] LeftOver(double[] point, double[] velocity, double[] fixedPart, double step) =>
        [.. point.Select((value, index) => value - fixedPart[index] - (step * velocity[index]))];
}
