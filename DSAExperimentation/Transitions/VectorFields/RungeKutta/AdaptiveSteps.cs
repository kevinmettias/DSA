using DSAExperimentation.Domain.Computing.FloatingPoint;

namespace DSAExperimentation.Transitions.VectorFields.RungeKutta;

// Two methods from the same looks differ by about the error of the weaker one in this step. When that is more
// than allowed the step is tried again, shorter, and when it is less the next one is longer, by the length at which
// the error, which grows as the step to the power of the order, would be just allowed. What is held is the error of
// each step; how the errors add up over a journey is the field's doing, and where neighboring paths part quickly
// they grow with them.
/// <summary>Follows a field in steps as long as a wanted accuracy allows.</summary>
public static class AdaptiveSteps
{
    private const double UsualTolerance = 1e-8;
    private const double Caution = 0.9;
    private const double MostShrinking = 0.2;
    private const double MostGrowth = 5;
    private const double FirstShare = 0.01;
    private const double SmallestFirstStep = 1e-6;
    private const double ShortestRelativeStep = 16 * Binary64.MachineEpsilon;
    private const int MostTries = 1_000_000;

    /// <summary>Follows the field from a point.</summary>
    /// <typeparam name="TTableau">The method.</typeparam>
    /// <typeparam name="TField">The field.</typeparam>
    /// <param name="field">The field.</param>
    /// <param name="start">The time at the point.</param>
    /// <param name="state">The point.</param>
    /// <param name="end">The time to arrive at, which may be earlier.</param>
    /// <param name="relative">The error allowed in each step, as a part of each coordinate.</param>
    /// <param name="absolute">The error allowed besides, which counts for coordinates near 0.</param>
    /// <returns>The points at the ends of the steps. Where a path leaves for infinity it ends short of the time.</returns>
    public static Trajectory Integrate<TTableau, TField>(
        TField field, double start, ReadOnlySpan<double> state, double end, double relative = UsualTolerance, double absolute = UsualTolerance)
        where TTableau : struct, IEmbeddedTableau
        where TField : ITimeVaryingField
    {
        ArgumentOutOfRangeException.ThrowIfNotEqual(state.Length, field.Dimension, nameof(state));
        ArgumentOutOfRangeException.ThrowIfNegative(relative);
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(absolute);
        var stepper = new RungeKuttaStepper<TTableau, TField>(field);
        var allowed = new Allowance(relative, absolute);
        List<double> times = [start];
        List<double[]> states = [state.ToArray()];
        var step = FirstStep(field, start, states[0], end, allowed);
        var difference = new double[state.Length];
        var mostGrowth = MostGrowth;

        for (var tries = 0; times[^1] != end && tries < MostTries; tries++)
        {
            var (time, from) = (times[^1], states[^1]);
            var isLast = Math.Abs(step) >= Math.Abs(end - time);
            step = isLast ? end - time : step;

            if (Math.Abs(step) <= ShortestRelativeStep * Math.Abs(time) || step == 0)
            {
                break;
            }

            var next = new double[state.Length];
            stepper.Step(time, from, step, next);
            stepper.Mix(new double[state.Length], step, TTableau.ErrorWeights, difference);
            var error = allowed.Measure(difference, from, next);
            var isAccepted = error <= 1;

            if (isAccepted)
            {
                times.Add(isLast ? end : time + step);
                states.Add(next);
                stepper.Accept();
            }

            // An error that is not a number comes from a point outside the field's domain: the step was far too long.
            step *= double.IsFinite(error) ? Math.Clamp(Caution * Math.Pow(error, -1.0 / TTableau.Order), MostShrinking, mostGrowth) : MostShrinking;
            mostGrowth = isAccepted ? MostGrowth : 1;
        }

        return new(times, states, stepper.Evaluations + 1, times[^1] == end);
    }

    // So long that going straight on changes the point by a hundredth of its size.
    private static double FirstStep<TField>(TField field, double start, double[] state, double end, Allowance allowed)
        where TField : ITimeVaryingField
    {
        var velocity = new double[state.Length];
        field.Velocity(start, state, velocity);
        var (size, speed) = (allowed.Measure(state, state, state), allowed.Measure(velocity, state, state));
        var length = size > 0 && speed > 0 && double.IsFinite(speed) ? FirstShare * size / speed : SmallestFirstStep;

        return Math.CopySign(Math.Max(length, SmallestFirstStep * Math.Abs(end - start)), end - start);
    }

    private readonly record struct Allowance(double Relative, double Absolute)
    {
        // The root of the mean square, each coordinate in units of what it is allowed.
        public double Measure(double[] difference, double[] from, double[] to)
        {
            var sum = 0.0;

            for (var index = 0; index < difference.Length; index++)
            {
                var share = difference[index] / (Absolute + (Relative * Math.Max(Math.Abs(from[index]), Math.Abs(to[index]))));
                sum += share * share;
            }

            return Math.Sqrt(sum / Math.Max(1, difference.Length));
        }
    }
}
