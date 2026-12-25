using DSAExperimentation.DataStructures.Sequences.Arrays;
using DSAExperimentation.Relations.Orders.PriorityQueues;

namespace DSAExperimentation.Relations.Graphs.Acyclic.Forests.Trees.Complete.Heaps;

// The heap's maintenance operation as a strategy surface (program S, S2; ARCHITECTURE 21.10): how a heap
// restores its order after a push (sift up) and a pop (sift down), swapped without changing the heap's
// storage, priority order or branching factor, which stay the other type arguments of ComposedHeap. So
// two sifting implementations are compared with everything else held equal - the comparison the owner
// named - where DaryHeap and Heap each write their sift into the class.
//
// The replacement contract every strategy keeps: after SiftUp from a position, or SiftDown from one, the
// array is a heap under the order again, holding the same elements. The three strategies here keep a
// stronger one, which their tests hold them to: from the same array they leave the same array, since they
// compare along the same path and stop at the same node; they differ only in how many element writes and
// comparisons they make on the way.
/// <summary>A heap's maintenance strategy: restores heap order after a push or a pop, over any shape, storage and order.</summary>
public interface IHeapMaintenance
{
    /// <summary>Moves the element at a position up until its parent does not rank below it.</summary>
    /// <typeparam name="Element">The element type.</typeparam>
    /// <typeparam name="TOrder">The priority order.</typeparam>
    /// <typeparam name="TTree">The complete tree's shape.</typeparam>
    /// <typeparam name="TStorage">The buffer holding the elements level by level.</typeparam>
    /// <param name="tree">The shape.</param>
    /// <param name="store">The elements; all but the one at <paramref name="index"/> already form a heap.</param>
    /// <param name="index">The position of the element that may rank above its ancestors.</param>
    static abstract void SiftUp<Element, TOrder, TTree, TStorage>(TTree tree, TStorage store, int index)
        where TOrder : struct, IHeapOrder<Element>
        where TTree : struct, ICompleteTreeIndex
        where TStorage : struct, IIndexedBuffer<Element>;

    /// <summary>Moves the element at a position down until no child outranks it.</summary>
    /// <typeparam name="Element">The element type.</typeparam>
    /// <typeparam name="TOrder">The priority order.</typeparam>
    /// <typeparam name="TTree">The complete tree's shape.</typeparam>
    /// <typeparam name="TStorage">The buffer holding the elements level by level.</typeparam>
    /// <param name="tree">The shape.</param>
    /// <param name="store">The elements; both subtrees below <paramref name="index"/> already form heaps.</param>
    /// <param name="index">The position of the element that may rank below its descendants.</param>
    static abstract void SiftDown<Element, TOrder, TTree, TStorage>(TTree tree, TStorage store, int index)
        where TOrder : struct, IHeapOrder<Element>
        where TTree : struct, ICompleteTreeIndex
        where TStorage : struct, IIndexedBuffer<Element>;
}
