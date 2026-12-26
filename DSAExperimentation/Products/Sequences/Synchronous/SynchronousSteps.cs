namespace DSAExperimentation.Products.Sequences.Synchronous;

// A step may not write where it still reads, or a position would see its neighbor's new value. So two arrays take turns, and a
// thousand steps allocate no more than one does. Automata, walks on a graph and smoothing differ in the step only.
/// <summary>Repeats a synchronous step.</summary>
public static class SynchronousSteps
{
    /// <summary>Takes a number of steps from a start.</summary>
    /// <typeparam name="Element">The type of the values.</typeparam>
    /// <typeparam name="TStep">The step.</typeparam>
    /// <param name="step">The step that is repeated.</param>
    /// <param name="start">The value at each position before the first step. It is left as it is.</param>
    /// <param name="count">How many steps to take, zero or more.</param>
    /// <returns>A new array with the value at each position after the last step.</returns>
    public static Element[] After<Element, TStep>(TStep step, ReadOnlySpan<Element> start, int count)
        where TStep : ISynchronousStep<Element>
    {
        ArgumentOutOfRangeException.ThrowIfNegative(count);
        var current = start.ToArray();
        var next = count == 0 ? [] : new Element[current.Length];

        for (var taken = 0; taken < count; taken++)
        {
            step.Step(current, next);
            (current, next) = (next, current);
        }

        return current;
    }
}
