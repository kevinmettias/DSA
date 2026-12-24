using DSAExperimentation.Domain.Mathematics.Algebra.Representations;

namespace DSAExperimentation.Domain.Mathematics.Algebra.Lie;

// The joints of an arm in the order they are met from the base, each written down once for the arm at rest. A joint
// moves everything after it, so the pose of the hand is the product of the joints' motions applied to its pose at rest.
// Turning one joint a little multiplies the pose by that joint's generator, carried along by the joints before it.
/// <summary>A linked arm, as a product of the exponentials of its joints.</summary>
/// <param name="joints">The joints from the base to the hand, placed as they are when every amount is 0.</param>
/// <param name="rest">The pose of the hand when every amount is 0, as a 4 by 4 matrix.</param>
public sealed class ScrewChain(IReadOnlyList<Screw> joints, double[,] rest)
{
    private const int MaximumSteps = 1_000;
    private const double LeastDamping = 1e-10;
    private const double GreatestDamping = 1e10;

    /// <summary>Where the hand is and how it is turned.</summary>
    /// <param name="amounts">The amount of each joint: radians for a turn, a length for a slide.</param>
    /// <returns>The pose as a 4 by 4 matrix that takes the hand's coordinates to the base's.</returns>
    public double[,] Pose(IReadOnlyList<double> amounts) => RealMatrix.Product(MotionsBefore(amounts)[^1], rest);

    /// <summary>How the pose changes with each joint.</summary>
    /// <param name="amounts">The amount of each joint.</param>
    /// <returns>The derivative of the pose by each amount, a 4 by 4 matrix for each joint.</returns>
    public IReadOnlyList<double[,]> Velocities(IReadOnlyList<double> amounts)
    {
        var before = MotionsBefore(amounts);
        var after = new double[joints.Count + 1][,];
        after[joints.Count] = rest;
        for (var joint = joints.Count - 1; joint >= 0; joint--)
        {
            after[joint] = RealMatrix.Product(joints[joint].Motion(amounts[joint]), after[joint + 1]);
        }

        return [.. joints.Select((screw, joint) =>
            RealMatrix.Product(before[joint], RealMatrix.Product(screw.Generator, after[joint])))];
    }

    /// <summary>Finds amounts that bring the hand to a pose, by damped least squares from a first guess.</summary>
    /// <param name="target">The wanted pose.</param>
    /// <param name="start">The first guess, which decides between several solutions.</param>
    /// <param name="tolerance">How far an entry of the pose may be from the target's.</param>
    /// <returns>The amounts, or <see langword="null"/> when the steps from this guess do not reach the pose.</returns>
    public double[]? Reach(double[,] target, IReadOnlyList<double> start, double tolerance = 1e-10)
    {
        ArgumentNullException.ThrowIfNull(target);
        ArgumentNullException.ThrowIfNull(start);
        double[] amounts = [.. start];
        var missing = Missing(target, amounts);
        var damping = 1e-2;

        for (var step = 0; step < MaximumSteps && damping < GreatestDamping; step++)
        {
            if (missing.All(entry => Math.Abs(entry) <= tolerance))
            {
                return amounts;
            }

            var moved = Moved(amounts, missing, damping);
            var left = moved is null ? missing : Missing(target, moved);
            if (moved is not null && SquaredLength(left) < SquaredLength(missing))
            {
                (amounts, missing, damping) = (moved, left, Math.Max(damping / 10.0, LeastDamping));
            }
            else
            {
                damping *= 10.0;
            }
        }

        return null;
    }

    // The motion of the joints before each one, and last the motion of them all.
    private double[][,] MotionsBefore(IReadOnlyList<double> amounts)
    {
        ArgumentNullException.ThrowIfNull(amounts);
        if (amounts.Count != joints.Count)
        {
            throw new ArgumentException("Every joint needs an amount.", nameof(amounts));
        }

        var before = new double[joints.Count + 1][,];
        before[0] = RealMatrix.Tabulate(4, 4, (row, column) => row == column ? 1.0 : 0.0);
        for (var joint = 0; joint < joints.Count; joint++)
        {
            before[joint + 1] = RealMatrix.Product(before[joint], joints[joint].Motion(amounts[joint]));
        }

        return before;
    }

    private double[] Missing(double[,] target, double[] amounts) =>
        [.. target.Cast<double>().Zip(Pose(amounts).Cast<double>(), (wanted, held) => wanted - held)];

    // The step that would make up what is missing if the pose were linear in the amounts, held short by the damping.
    private double[]? Moved(double[] amounts, double[] missing, double damping)
    {
        var slopes = Velocities(amounts).Select(velocity => velocity.Cast<double>().ToArray()).ToArray();
        var step = LinearSystem.Solve(
            RealMatrix.Tabulate(slopes.Length, slopes.Length, (row, column) =>
                Dot(slopes[row], slopes[column]) + (row == column ? damping : 0.0)),
            [.. slopes.Select(slope => Dot(slope, missing))]);

        return step is null ? null : [.. amounts.Zip(step, (amount, change) => amount + change)];
    }

    private static double Dot(double[] left, double[] right) => left.Zip(right, (one, other) => one * other).Sum();

    private static double SquaredLength(double[] vector) => Dot(vector, vector);
}
