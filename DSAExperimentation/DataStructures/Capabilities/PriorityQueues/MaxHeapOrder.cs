using DSAExperimentation.DataStructures.Graphs.Dags.Trees.Heaps;
using DSAExperimentation.Domain.Mathematics.Relation;

namespace DSAExperimentation.DataStructures.Capabilities.PriorityQueues;

/// <summary>The max-heap order: a larger element outranks a smaller one.</summary>
public readonly struct MaxHeapOrder<Element> : IHeapOrder<Element>, IStrictOrder<Element>
    where Element : IComparable<Element>
{
    public static bool HasPriority(Element candidate, Element incumbent) => candidate.CompareTo(incumbent) > 0;

    /// <inheritdoc/>
    public static bool LessThan(Element left, Element right) => left.CompareTo(right) > 0;
}
