namespace DSAExperimentation.Relations.Graphs.Lines;

// LineOfSteps has a step of every length up to a longest. Here the steps are a list, so a few long ones cost no more than a few
// short ones, and two of the same length may stand beside each other: the coins of a currency, or the words of a dictionary.
/// <summary>A line of places as a graph, each with an edge to every place that a step of a list can come from.</summary>
/// <typeparam name="TValue">The weight type.</typeparam>
/// <typeparam name="TSteps">The steps.</typeparam>
/// <param name="steps">The steps.</param>
public readonly struct LineOfListedSteps<TValue, TSteps>(TSteps steps) : IWeightedSuccessors<int, ListedStepsBack<TValue, TSteps>, TValue>
    where TSteps : struct, IListedSteps<TValue>
{
    /// <inheritdoc/>
    public ListedStepsBack<TValue, TSteps> Successors(int vertex) => new(vertex, steps);
}
