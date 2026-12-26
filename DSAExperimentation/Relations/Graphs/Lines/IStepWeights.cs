namespace DSAExperimentation.Relations.Graphs.Lines;

/// <summary>What it is worth to come to a place on a line by a step of a given length.</summary>
/// <typeparam name="TValue">The weight type.</typeparam>
public interface IStepWeights<TValue>
{
    /// <summary>The length of the longest step there is, at least 1.</summary>
    int Longest { get; }

    /// <summary>The weight of one step.</summary>
    /// <param name="place">The place the step leads to, counted from the beginning of the line, which is 0.</param>
    /// <param name="length">How many places back it comes from, at least 1 and at most both the place and <see cref="Longest"/>.</param>
    /// <returns>The weight, or the semiring's zero for a step that may not be taken.</returns>
    TValue Of(int place, int length);
}
