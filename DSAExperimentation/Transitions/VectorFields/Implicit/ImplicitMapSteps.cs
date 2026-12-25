using DSAExperimentation.Transformations.LinearMaps;
using DSAExperimentation.Transformations.LinearMaps.Krylov;

namespace DSAExperimentation.Transitions.VectorFields.Implicit;

// For a linear field the equations of a step are linear too, and for one that dies out along every direction, as
// heat does on a grid, conjugate gradients solve them with the map alone, however many cells there are.
/// <summary>Follows x' = source - rate · Ax in even steps, each of which solves for its end.</summary>
public static class ImplicitMapSteps
{
    private const double SolverTolerance = 1e-12;

    /// <summary>Follows the field from a point.</summary>
    /// <typeparam name="TRule">What the velocities at both ends count for.</typeparam>
    /// <typeparam name="TMap">The map.</typeparam>
    /// <param name="map">The map A, symmetric and with no negative direction.</param>
    /// <param name="rate">The rate, 0 or more: for heat, the conductivity.</param>
    /// <param name="state">The point.</param>
    /// <param name="step">The length of a step.</param>
    /// <param name="steps">How many steps.</param>
    /// <param name="source">What is added all the time, or null for nothing.</param>
    /// <returns>Where it ends.</returns>
    /// <exception cref="InvalidOperationException">The equations of a step could not be solved.</exception>
    public static double[] Integrate<TRule, TMap>(
        TMap map, double rate, ReadOnlySpan<double> state, double step, int steps, IReadOnlyList<double>? source = null)
        where TRule : struct, IImplicitRule
        where TMap : ILinearMap
    {
        ArgumentOutOfRangeException.ThrowIfNegative(rate);
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(step);
        ArgumentOutOfRangeException.ThrowIfNegative(steps);
        ArgumentOutOfRangeException.ThrowIfNotEqual(source?.Count ?? state.Length, state.Length, nameof(source));
        var point = state.ToArray();
        var change = new double[point.Length];
        var toSolve = new ShiftedMap<TMap>(map, scale: step * TRule.ShareOfTheEnd * rate, shift: 1);

        for (var index = 0; index < steps; index++)
        {
            map.Apply(point, change);

            for (var cell = 0; cell < change.Length; cell++)
            {
                change[cell] = step * ((source?[cell] ?? 0) - (rate * change[cell]));
            }

            // Solved for the change, which is small, and so is what the solver leaves over.
            var solution = ConjugateGradient.Solve(toSolve, change, SolverTolerance);

            if (!solution.HasConverged)
            {
                throw new InvalidOperationException("The equations of a step could not be solved.");
            }

            for (var cell = 0; cell < point.Length; cell++)
            {
                point[cell] += solution.Values[cell];
            }
        }

        return point;
    }
}
