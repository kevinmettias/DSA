using System.Numerics;

namespace DSAExperimentation.Relations.Graphs.Searching;

// It adds with the type's own operator and checks nothing: a sum past the largest integer wraps, as ShortestPath states.
/// <summary>A way worth the sum of its weights.</summary>
/// <typeparam name="TWeight">The number the weights are.</typeparam>
public readonly struct WeightSum<TWeight> : IWayExtension<TWeight, TWeight>
    where TWeight : IAdditionOperators<TWeight, TWeight, TWeight>
{
    /// <inheritdoc/>
    public bool TryExtend(TWeight way, TWeight edge, out TWeight longer)
    {
        longer = way + edge;
        return true;
    }
}
