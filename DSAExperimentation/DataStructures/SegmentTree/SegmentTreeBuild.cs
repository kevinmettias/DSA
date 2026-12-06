using DSAExperimentation.DataStructures.Graph.Dags.Trees;
using DSAExperimentation.DataStructures.Graph.Dags.Trees.Arrays;
using DSAExperimentation.Domain.Mathematics.Algebra;

namespace DSAExperimentation.DataStructures.SegmentTree;

// How the segment tree builds: a fold over its arena (BinaryCutFold over SegmentRangeSplit) that
// settles every leaf with its element from the source and stores each internal node's combination of
// its two children - the same split the query and update folds descend by, which is what makes every
// node this writes a node those folds later read.
//
// Free-standing rather than a method on SegmentTreeArray<Element>: that type's own doc comment scopes
// it to a pure O(1) Get/Set Representation, and a fold that consults IMonoid is not the array's
// business (ARCHITECTURE.md §5 step 3, §17.6's tier split between a Representation and the Algorithm
// that populates it).
internal static class SegmentTreeBuild
{
    // TOperation is an explicit witness argument rather than inferable: Element and TOperation are
    // both unconstrained by the arguments, and the caller's own generic parameters are the only
    // place the pair is known.
    public static void Fill<Element, TOperation>(
        SegmentTreeArray<Element> values,
        SegmentRange range,
        IReadOnlyList<Element> initial)
        where TOperation : struct, IMonoid<Element>
        => _ = BinaryCutFold.Fold<SegmentRange, SegmentRangeSplit, Filling<Element, TOperation>, Element>(
            range, default, new Filling<Element, TOperation>(values, initial));

    // A leaf is settled by its element, and an internal node stores its children's combination.
    private readonly struct Filling<Element, TOperation>(SegmentTreeArray<Element> values, IReadOnlyList<Element> initial)
        : IBinaryCutAlgebra<SegmentRange, Element>
        where TOperation : struct, IMonoid<Element>
    {
        public bool TryCut(SegmentRange vertex, out Element result)
        {
            if (vertex.Start != vertex.End)
            {
                result = default!;
                return false;
            }

            result = initial[vertex.Start];
            values.Set(vertex.Node, result);
            return true;
        }

        public void Enter(SegmentRange vertex)
        {
        }

        public Element Combine(SegmentRange vertex, Element left, Element right)
        {
            var combined = TOperation.Combine(left, right);
            values.Set(vertex.Node, combined);
            return combined;
        }
    }
}
