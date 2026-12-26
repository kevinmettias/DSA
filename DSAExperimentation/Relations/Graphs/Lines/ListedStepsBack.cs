namespace DSAExperimentation.Relations.Graphs.Lines;

/// <summary>The listed steps that lead to one place, each as an edge to where it comes from, the shortest first.</summary>
/// <typeparam name="TValue">The weight type.</typeparam>
/// <typeparam name="TSteps">The steps.</typeparam>
/// <param name="place">The place.</param>
/// <param name="steps">The steps.</param>
public readonly struct ListedStepsBack<TValue, TSteps>(int place, TSteps steps) : IEdges<int, TValue>
    where TSteps : struct, IListedSteps<TValue>
{
    // The steps are in the order of their lengths, so those that fit stand in front of those that do not.
    /// <inheritdoc/>
    public int Count
    {
        get
        {
            var (fitting, tooLong) = (0, steps.Count);

            while (fitting < tooLong)
            {
                var middle = fitting + ((tooLong - fitting) / 2);
                (fitting, tooLong) = steps.LengthOf(middle) <= place ? (middle + 1, tooLong) : (fitting, middle);
            }

            return fitting;
        }
    }

    /// <inheritdoc/>
    public (TValue Data, int Target) Get(int index) => (steps.Of(place, index), place - steps.LengthOf(index));
}
