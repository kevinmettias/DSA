namespace DSAExperimentation.Transitions.VectorFields.RungeKutta;

/// <summary>Follows a field in steps of equal length.</summary>
public static class EvenSteps
{
    /// <summary>Follows the field from a point.</summary>
    /// <typeparam name="TTableau">The method.</typeparam>
    /// <typeparam name="TField">The field.</typeparam>
    /// <param name="field">The field.</param>
    /// <param name="start">The time at the point.</param>
    /// <param name="state">The point.</param>
    /// <param name="end">The time to arrive at, which may be earlier.</param>
    /// <param name="steps">How many steps.</param>
    /// <returns>All the points; it always arrives, however far off.</returns>
    public static Trajectory Integrate<TTableau, TField>(TField field, double start, ReadOnlySpan<double> state, double end, int steps)
        where TTableau : struct, IButcherTableau
        where TField : ITimeVaryingField
    {
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(steps);
        ArgumentOutOfRangeException.ThrowIfNotEqual(state.Length, field.Dimension, nameof(state));
        var stepper = new RungeKuttaStepper<TTableau, TField>(field);
        double[] times = [.. Enumerable.Range(0, steps + 1).Select(index => start + ((end - start) * index / steps))];
        var states = new double[steps + 1][];
        states[0] = state.ToArray();

        for (var index = 0; index < steps; index++)
        {
            states[index + 1] = new double[state.Length];
            stepper.Step(times[index], states[index], times[index + 1] - times[index], states[index + 1]);
            stepper.Accept();
        }

        return new(times, states, stepper.Evaluations, HasArrived: true);
    }
}
