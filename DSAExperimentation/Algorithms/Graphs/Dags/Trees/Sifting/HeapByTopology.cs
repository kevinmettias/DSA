using DSAExperimentation.Algorithms.Graphs.Traversal.TopDown;
using DSAExperimentation.DataStructures.Graphs;
using DSAExperimentation.DataStructures.Graphs.Dags.Trees;
using DSAExperimentation.DataStructures.Sequences.Arrays;
using DSAExperimentation.Relations.Graphs.Acyclic.Forests.Trees.Complete;
using DSAExperimentation.Relations.Graphs.Acyclic.Forests.Trees.Complete.Heaps;
using DSAExperimentation.Relations.Orders.PriorityQueues;

namespace DSAExperimentation.Algorithms.Graphs.Dags.Trees.Sifting;

// Heap's sift derived on the general top-down walk, beside the hand-written one (ARCHITECTURE 13.7,
// 21.9, P2.6-W2). The public surface is Heap's own; only the sift differs. Sifting up is a walk from
// the new slot over a path whose one successor is the parent while the moved element outranks it;
// sifting down is a walk from the root over a path whose one successor is the highest-priority child
// while it outranks the moved element. Each Descend swaps the two positions, and the successor is
// chosen before the walk enters it, so the vertices on the path are exactly the positions Heap's
// SiftUp/SiftDown visit, in the same order.
//
// It is filed here rather than beside the heaps in Relations/ because ARCHITECTURE 13.5's tier override says
// a type that would belong with a structure but composes an Algorithms/ engine moves up to
// Algorithms/, tier 1 reading no tier 2 - the same reason HammingDistances and CompressedCoordinates
// are filed this way. It composes the heap array (HeapArray) with the general walk (TopDownTraversal).
//
// The down path reads its children from W1a's HeapArraySuccessors rather than from the arithmetic,
// so the derivation is over the witness the tree tier declares: removing ITreeSuccessors from the
// witness leaves SiftDownPath's type argument without its constraint and this file stops compiling.
// The witness builds its child table from the storage's Count at construction, so TryPop rebuilds it
// once per removal - the general form's cost, which the phase measurement records against Heap.
// Sifting up needs no child table, only the parent step HeapArrayIndex names.
/// <summary>
/// A binary heap whose sift is the general top-down walk over the heap array's own tree witness, held beside
/// <see cref="Heap{Element, TOrder}"/>'s hand-written sift.
/// </summary>
/// <typeparam name="Element">The element type the heap holds.</typeparam>
/// <typeparam name="TOrder">The priority rule that ranks the elements.</typeparam>
public sealed class HeapByTopology<Element, TOrder> : IPriorityQueue<Element, TOrder>
    where TOrder : struct, IHeapOrder<Element>
{
    private readonly HeapArray<Element> _store = new();

    /// <summary>The number of elements in the heap.</summary>
    public int Count => _store.Count;

    /// <summary>Adds an element to the heap by sifting it up the general top-down walk.</summary>
    /// <param name="item">The element to add.</param>
    public void Push(Element item)
    {
        _store.Add(item);

        TopDownTraversal.Walk<SiftUpPath, int, OffsetChildren, SiftHooks, HeapArray<Element>>(
            new SiftUpPath(_store), _store.Count - 1, _store);
    }

    /// <summary>Reads the highest-priority element without removing it.</summary>
    /// <param name="item">The highest-priority element, or <c>default</c> when the heap is empty.</param>
    /// <returns>true when the heap holds an element; false when it is empty.</returns>
    public bool TryPeek(out Element item)
    {
        if (Count == 0)
        {
            // presumption: allow -- item is only meaningful when this returns true, the standard
            // TryGetValue/TryParse out-parameter contract this mirrors.
            item = default!;
            return false;
        }

        item = _store.Get(0);
        return true;
    }

    /// <summary>Removes the highest-priority element by sifting the last one down the general top-down walk.</summary>
    /// <param name="item">The removed element, or <c>default</c> when the heap is empty.</param>
    /// <returns>true when an element was removed; false when the heap is empty.</returns>
    public bool TryPop(out Element item)
    {
        if (!TryPeek(out item))
        {
            return false;
        }

        _store.Swap(0, _store.Count - 1);
        _store.RemoveLast();

        if (_store.Count > 0)
        {
            TopDownTraversal.Walk<
                SiftDownPath<HeapArraySuccessors<Element>>, int, OffsetChildren, SiftHooks, HeapArray<Element>>(
                new SiftDownPath<HeapArraySuccessors<Element>>(_store, new HeapArraySuccessors<Element>(_store)),
                0,
                _store);
        }

        return true;
    }

    // The up path: a slot's one successor is its parent while the element there outranks the element
    // at the slot. The walk's vertex is a slot, so the successor is computed when the walk reaches it,
    // after Descend has swapped the two elements.
    // Realization (ARCHITECTURE.md §21.7): construction-preserved - every step goes to a strictly
    // smaller parent index, so the path cannot cycle or have two parents.
    private readonly struct SiftUpPath : ITreeSuccessors<int, OffsetChildren>
    {
        private readonly HeapArray<Element> _store;

        private readonly int[] _one;

        public SiftUpPath(HeapArray<Element> store)
        {
            _store = store;
            _one = new int[1];
        }

        // Explicit: a path witness is this walk's own plumbing, reached only through the contract it
        // keeps, never as a public member of the class it is nested in.
        OffsetChildren ISuccessors<int, OffsetChildren>.Successors(int vertex)
        {
            if (vertex == 0)
            {
                return new OffsetChildren(Array.Empty<int>(), 0, 0);
            }

            var parent = HeapArrayIndex.Parent(vertex);

            if (!TOrder.HasPriority(_store.Get(vertex), _store.Get(parent)))
            {
                return new OffsetChildren(Array.Empty<int>(), 0, 0);
            }

            _one[0] = parent;

            return new OffsetChildren(_one, 0, 1);
        }
    }

    // The down path: a slot's one successor is the highest-priority child while it outranks the
    // element at the slot. The child table is the witness's, read in place; the priority is read from
    // the storage live, after the previous step's swap.
    // Realization (ARCHITECTURE.md §21.7): construction-preserved - every step goes to a strictly
    // larger child index, so the path cannot cycle or have two parents.
    private readonly struct SiftDownPath<TSuccessors> : ITreeSuccessors<int, OffsetChildren>
        where TSuccessors : struct, ITreeSuccessors<int, OffsetChildren>
    {
        private readonly HeapArray<Element> _store;

        private readonly TSuccessors _children;

        private readonly int[] _one;

        public SiftDownPath(HeapArray<Element> store, TSuccessors children)
        {
            _store = store;
            _children = children;
            _one = new int[1];
        }

        OffsetChildren ISuccessors<int, OffsetChildren>.Successors(int vertex)
        {
            var children = _children.Successors(vertex);
            var highestPriority = vertex;

            for (var position = 0; position < children.Count; position++)
            {
                var child = children.Get(position);

                if (TOrder.HasPriority(_store.Get(child), _store.Get(highestPriority)))
                {
                    highestPriority = child;
                }
            }

            if (highestPriority == vertex)
            {
                return new OffsetChildren(Array.Empty<int>(), 0, 0);
            }

            _one[0] = highestPriority;

            return new OffsetChildren(_one, 0, 1);
        }
    }

    // Both paths swap the parent and the child the walk is entering; that is the whole of the sift's
    // work, so Visit has nothing to do and the storage travels down as the state.
    private readonly struct SiftHooks : ITopDownHooks<int, HeapArray<Element>>
    {
        static void ITopDownHooks<int, HeapArray<Element>>.Visit(
            int node, HeapArray<Element> state, int depth, NodePosition position)
        {
        }

        static HeapArray<Element> ITopDownHooks<int, HeapArray<Element>>.Descend(
            int parent, HeapArray<Element> parentState, int child)
        {
            parentState.Swap(parent, child);

            return parentState;
        }
    }
}
