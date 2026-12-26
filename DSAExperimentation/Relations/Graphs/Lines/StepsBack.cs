namespace DSAExperimentation.Relations.Graphs.Lines;

/// <summary>The steps that lead to one place, each as an edge to where it comes from, the shortest first.</summary>
/// <typeparam name="TValue">The weight type.</typeparam>
/// <typeparam name="TSteps">The weights of the steps.</typeparam>
/// <param name="place">The place.</param>
/// <param name="steps">The weights of the steps.</param>
public readonly struct StepsBack<TValue, TSteps>(int place, TSteps steps) : IEdges<int, TValue>
    where TSteps : struct, IStepWeights<TValue>
{
    /// <inheritdoc/>
    public int Count => Math.Min(place, steps.Longest);

    /// <inheritdoc/>
    public (TValue Data, int Target) Get(int index) => (steps.Of(place, index + 1), place - index - 1);
}
