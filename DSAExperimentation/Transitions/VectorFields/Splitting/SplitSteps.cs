namespace DSAExperimentation.Transitions.VectorFields.Splitting;

/// <summary>Where a motion is and how it goes on.</summary>
/// <param name="Position">The position.</param>
/// <param name="Momentum">The momentum.</param>
public readonly record struct PhasePoint(IReadOnlyList<double> Position, IReadOnlyList<double> Momentum);

// While only the position moves, or only the momentum, the motion is solved exactly, and every step made of such
// parts keeps what mechanics keeps: volumes of positions and momenta (Liouville). So the energy, though not
// exact, does not drift but swings about its value for as long as one cares to follow, where a method that is more
// accurate in each step loses or gains a little every time. The steps have to be even for that.
/// <summary>Follows a motion by letting its position drift and kicking its momentum in turn.</summary>
public static class SplitSteps
{
    /// <summary>Follows the motion from a point.</summary>
    /// <typeparam name="TSplitting">The parts of a step.</typeparam>
    /// <typeparam name="TMotion">The motion.</typeparam>
    /// <param name="motion">The motion.</param>
    /// <param name="start">Where it begins.</param>
    /// <param name="step">The length of a step; a negative one goes back the way it came.</param>
    /// <param name="steps">How many steps.</param>
    /// <returns>Where it ends.</returns>
    public static PhasePoint Integrate<TSplitting, TMotion>(TMotion motion, PhasePoint start, double step, int steps)
        where TSplitting : struct, ISplitting
        where TMotion : ISeparableMotion
    {
        ArgumentOutOfRangeException.ThrowIfNegative(steps);
        ArgumentOutOfRangeException.ThrowIfNotEqual(start.Position.Count, motion.Dimension, nameof(start));
        ArgumentOutOfRangeException.ThrowIfNotEqual(start.Momentum.Count, motion.Dimension, nameof(start));
        var (position, momentum, change) = (start.Position.ToArray(), start.Momentum.ToArray(), new double[motion.Dimension]);

        for (var index = 0; index < steps; index++)
        {
            for (var part = 0; part < TSplitting.Drifts.Length; part++)
            {
                motion.Velocity(momentum, change);
                Move(position, TSplitting.Drifts[part] * step, change);

                if (TSplitting.Kicks[part] != 0)
                {
                    motion.Force(position, change);
                    Move(momentum, TSplitting.Kicks[part] * step, change);
                }
            }
        }

        return new(position, momentum);
    }

    private static void Move(double[] point, double by, double[] change)
    {
        for (var index = 0; index < point.Length; index++)
        {
            point[index] += by * change[index];
        }
    }
}
