using DSAExperimentation.DataStructures.Graphs.Dags.Trees.Binary.Segment;
using DSAExperimentation.DataStructures.Graphs.Dags.Trees;
using DSAExperimentation.DataStructures.Sequences.Aggregates;
using DSAExperimentation.Domain.Mathematics.Algebra.Monoids;

namespace DSAExperimentation.Tests.DataStructures.Capabilities.Ancestry;

// The lowest-common-ancestor configurations, each running LowestCommonAncestorsContractTests (program S), from general
// to minimal: the tour's range minimum in a sparse table and in a bottom-up segment tree, the tour hard-wired to its
// segment tree, the jump pointers, and the climb.
public static partial class LowestCommonAncestorsContracts
{
    /// <summary>The tour's range minimum in a sparse table.</summary>
    public sealed class TourOverSparseTable : LowestCommonAncestorsContractTests<TourAncestors<SparseTable<int, Minimum<int>>>>
    {
        protected override TourAncestors<SparseTable<int, Minimum<int>>> Create(PreOrderTour tour) => new(tour, positions => new(positions));
    }

    /// <summary>The tour's range minimum in a bottom-up segment tree.</summary>
    public sealed class TourOverBottomUpSegmentTree : LowestCommonAncestorsContractTests<TourAncestors<BottomUpSegmentTree<int, Minimum<int>>>>
    {
        protected override TourAncestors<BottomUpSegmentTree<int, Minimum<int>>> Create(PreOrderTour tour) => new(tour, positions => new(positions));
    }

    /// <summary>The tour's range minimum in the recursive segment tree the hard-wired tour fixes, injected.</summary>
    public sealed class TourOverRecursiveSegmentTree : LowestCommonAncestorsContractTests<TourAncestors<SegmentTree<int, Minimum<int>>>>
    {
        protected override TourAncestors<SegmentTree<int, Minimum<int>>> Create(PreOrderTour tour) => new(tour, positions => new(positions));
    }

    /// <summary>The tour hard-wired to its segment tree.</summary>
    public sealed class PreOrderSegmentTree : LowestCommonAncestorsContractTests<PreOrderLowestCommonAncestor>
    {
        protected override PreOrderLowestCommonAncestor Create(PreOrderTour tour) => new(tour);
    }

    /// <summary>Jump pointers at every power-of-two distance.</summary>
    public sealed class JumpPointers : LowestCommonAncestorsContractTests<JumpPointerAncestors>
    {
        protected override JumpPointerAncestors Create(PreOrderTour tour) => new(tour);
    }

    /// <summary>Parent links climbed from both nodes.</summary>
    public sealed class Climbing : LowestCommonAncestorsContractTests<ClimbingAncestors>
    {
        protected override ClimbingAncestors Create(PreOrderTour tour) => new(tour);
    }
}
