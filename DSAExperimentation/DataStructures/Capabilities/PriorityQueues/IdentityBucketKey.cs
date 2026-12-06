using DSAExperimentation.DataStructures.Graphs.Dags.Trees.Heaps;

namespace DSAExperimentation.DataStructures.Capabilities.PriorityQueues;

// A non-negative integer is its own key: the key that agrees with MinHeapOrder<int>.
/// <summary>The bucket key of a non-negative integer: the integer itself.</summary>
public readonly struct IdentityBucketKey : IBucketKey<int>
{
    /// <summary>The integer itself.</summary>
    /// <param name="element">A non-negative integer.</param>
    /// <returns>The same integer.</returns>
    public static int Key(int element) => element;
}
