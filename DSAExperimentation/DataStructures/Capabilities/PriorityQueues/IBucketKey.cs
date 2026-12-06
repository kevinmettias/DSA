using DSAExperimentation.DataStructures.Graphs.Dags.Trees.Heaps;

namespace DSAExperimentation.DataStructures.Capabilities.PriorityQueues;

// The integer a bucket queue files an element under. A bucket queue ranks by this key alone, so the
// projection must agree with the queue's TOrder - an element has priority over another exactly when its
// key is smaller - and every key must be non-negative; both are precondition laws a witness states and a
// test checks. A static-abstract witness, as IHeapOrder is: a pure function of the element.
/// <summary>Projects an element to the non-negative integer key a bucket queue ranks it by.</summary>
/// <typeparam name="Element">The element type projected.</typeparam>
public interface IBucketKey<Element>
{
    /// <summary>The element's key: non-negative, and smaller exactly when the element has priority.</summary>
    /// <param name="element">The element.</param>
    /// <returns>Its key.</returns>
    static abstract int Key(Element element);
}
