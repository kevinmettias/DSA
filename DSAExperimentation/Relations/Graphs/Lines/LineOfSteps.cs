namespace DSAExperimentation.Relations.Graphs.Lines;

// The places are 0, 1, 2 and so on, and one comes from a place to a later one by steps of a bounded length. The edges lead
// back, so a place's result rests on those before it, and the beginning is the only end of a walk.
/// <summary>A line of places as a graph, each with an edge to every place one step can come from.</summary>
/// <typeparam name="TValue">The weight type.</typeparam>
/// <typeparam name="TSteps">The weights of the steps.</typeparam>
/// <param name="steps">The weights of the steps.</param>
public readonly struct LineOfSteps<TValue, TSteps>(TSteps steps) : IWeightedSuccessors<int, StepsBack<TValue, TSteps>, TValue>
    where TSteps : struct, IStepWeights<TValue>
{
    /// <inheritdoc/>
    public StepsBack<TValue, TSteps> Successors(int vertex) => new(vertex, steps);
}
