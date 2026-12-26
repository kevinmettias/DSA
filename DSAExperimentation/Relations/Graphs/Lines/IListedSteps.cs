namespace DSAExperimentation.Relations.Graphs.Lines;

/// <summary>A list of steps along a line, the shortest first, with what it is worth to take each.</summary>
/// <typeparam name="TValue">The weight type.</typeparam>
public interface IListedSteps<TValue>
{
    /// <summary>How many steps there are.</summary>
    int Count { get; }

    /// <summary>How far a step reaches.</summary>
    /// <param name="step">The step's place in the list.</param>
    /// <returns>The length, at least 1 and at least the length of the step before it.</returns>
    int LengthOf(int step);

    /// <summary>The weight of one step.</summary>
    /// <param name="place">The place the step leads to, counted from the beginning of the line, which is 0.</param>
    /// <param name="step">The step's place in the list. It reaches no farther back than the beginning.</param>
    /// <returns>The weight, or the semiring's zero for a step that may not be taken there.</returns>
    TValue Of(int place, int step);
}
