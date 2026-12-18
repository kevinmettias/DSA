using DSAExperimentation.LeetCode.Solutions.CapacityToShipPackagesWithinDDays;
using DSAExperimentation.LeetCode.Solutions.FindFirstAndLastPositionOfElementInSortedArray;
using DSAExperimentation.LeetCode.Solutions.FirstBadVersion;
using DSAExperimentation.LeetCode.Solutions.KokoEatingBananas;
using DSAExperimentation.LeetCode.Solutions.SearchInsertPosition;
using DSAExperimentation.LeetCode.Solutions.SplitArrayLargestSum;
using DSAExperimentation.LeetCode.Solutions.SqrtX;
using DSAExperimentation.Learning.Concepts;
using DSAExperimentation.Learning.Model;

namespace DSAExperimentation.Learning.Relationships;

// The monotone boundary search slice (ARCHITECTURE 21.4, P1.3): every strategy of the seven problems
// that apply the concept reduces to it with the variation it takes. A strategy states its ends with
// typeof and nameof, so a rename breaks the build; the variation names the sequence the search reads.
internal static class BoundaryMaintenanceRelationships
{
    private const string SearchInsertSource =
        "DSAExperimentation.LeetCode.Solutions/SearchInsertPosition/SearchInsertPositionSolution.cs";

    private const string SearchRangeSource =
        "DSAExperimentation.LeetCode.Solutions/FindFirstAndLastPositionOfElementInSortedArray/"
        + "FindFirstAndLastPositionOfElementInSortedArraySolution.cs";

    private const string SqrtSource =
        "DSAExperimentation.LeetCode.Solutions/SqrtX/SqrtXSolution.cs";

    private const string FirstBadVersionSource =
        "DSAExperimentation.LeetCode.Solutions/FirstBadVersion/FirstBadVersionSolution.cs";

    private const string KokoSource =
        "DSAExperimentation.LeetCode.Solutions/KokoEatingBananas/KokoEatingBananasSolution.cs";

    private const string CapacitySource =
        "DSAExperimentation.LeetCode.Solutions/CapacityToShipPackagesWithinDDays/"
        + "CapacityToShipPackagesWithinDDaysSolution.cs";

    private const string SplitArraySource =
        "DSAExperimentation.LeetCode.Solutions/SplitArrayLargestSum/SplitArrayLargestSumSolution.cs";

    private const string MonotonePredicateSearchSource =
        "DSAExperimentation/Algorithms/Sequences/Searching/MonotonePredicateSearch.cs";

    private const string StaticOrderedSetSource =
        "DSAExperimentation.Learning/Concepts/OrderedSet.cs";

    internal static IReadOnlyList<Relationship> All { get; } =
    [
        // The two stored-sequence refinements: each fixes one axis the general concept leaves to the
        // caller - the lower bound the predicate to a comparison over a sorted sequence, the answer
        // search the domain to an integer interval - so the review's hierarchy of boundary search holds
        // in the graph. The lower bound is not also recorded as equivalent to the general concept: an
        // equivalence would state two formulations of one computation, while the lower bound narrows
        // the general concept and leaves its other domains out.
        Relationship.Refines(
            typeof(LowerBoundSearch), typeof(MonotoneBoundarySearch), MonotonePredicateSearchSource),
        Relationship.Refines(
            typeof(AnswerSearch), typeof(MonotoneBoundarySearch), MonotonePredicateSearchSource),

        // Once an ordered set stops changing, its queries reduce to lower-bound search over the sorted
        // layout; it is a reduction, not a refinement of the search concept.
        Relationship.ReducesTo(
            typeof(OrderedSet), typeof(LowerBoundSearch), StaticOrderedSetSource),
        Relationship.ReducesTo(
            (typeof(SearchInsertPositionSolution), nameof(SearchInsertPositionSolution.SearchInsertByLinearScan)),
            typeof(MonotoneBoundarySearch),
            MonotoneBoundarySearch.ExplicitSortedSequence,
            SearchInsertSource),
        Relationship.ReducesTo(
            (typeof(SearchInsertPositionSolution), nameof(SearchInsertPositionSolution.SearchInsertByBinarySearchLowerBound)),
            typeof(MonotoneBoundarySearch),
            MonotoneBoundarySearch.ExplicitSortedSequence,
            SearchInsertSource),
        Relationship.ReducesTo(
            (typeof(FindFirstAndLastPositionOfElementInSortedArraySolution),
                nameof(FindFirstAndLastPositionOfElementInSortedArraySolution.SearchRangeByLinearScan)),
            typeof(MonotoneBoundarySearch),
            MonotoneBoundarySearch.ExplicitSortedSequence,
            SearchRangeSource),
        Relationship.ReducesTo(
            (typeof(FindFirstAndLastPositionOfElementInSortedArraySolution),
                nameof(FindFirstAndLastPositionOfElementInSortedArraySolution.SearchRangeByBinarySearchBounds)),
            typeof(MonotoneBoundarySearch),
            MonotoneBoundarySearch.ExplicitSortedSequence,
            SearchRangeSource),
        Relationship.ReducesTo(
            (typeof(SqrtXSolution), nameof(SqrtXSolution.RootByNewtonIteration)),
            typeof(MonotoneBoundarySearch),
            MonotoneBoundarySearch.ImplicitNumericRange,
            SqrtSource),
        Relationship.ReducesTo(
            (typeof(SqrtXSolution), nameof(SqrtXSolution.RootByBinarySearch)),
            typeof(MonotoneBoundarySearch),
            MonotoneBoundarySearch.ImplicitNumericRange,
            SqrtSource),
        Relationship.ReducesTo(
            (typeof(FirstBadVersionSolution), nameof(FirstBadVersionSolution.FirstBadVersionByLinearScan)),
            typeof(MonotoneBoundarySearch),
            MonotoneBoundarySearch.ImplicitNumericRange,
            FirstBadVersionSource),
        Relationship.ReducesTo(
            (typeof(FirstBadVersionSolution), nameof(FirstBadVersionSolution.FirstBadVersionByPredicateSearch)),
            typeof(MonotoneBoundarySearch),
            MonotoneBoundarySearch.ImplicitNumericRange,
            FirstBadVersionSource),
        Relationship.ReducesTo(
            (typeof(KokoEatingBananasSolution), nameof(KokoEatingBananasSolution.MinEatingSpeedByManualBisection)),
            typeof(MonotoneBoundarySearch),
            MonotoneBoundarySearch.ComputedFeasibility,
            KokoSource),
        Relationship.ReducesTo(
            (typeof(KokoEatingBananasSolution), nameof(KokoEatingBananasSolution.MinEatingSpeedByPredicateSearch)),
            typeof(MonotoneBoundarySearch),
            MonotoneBoundarySearch.ComputedFeasibility,
            KokoSource),
        Relationship.ReducesTo(
            (typeof(CapacityToShipPackagesWithinDDaysSolution),
                nameof(CapacityToShipPackagesWithinDDaysSolution.ShipWithinDaysByManualBisection)),
            typeof(MonotoneBoundarySearch),
            MonotoneBoundarySearch.ComputedFeasibility,
            CapacitySource),
        Relationship.ReducesTo(
            (typeof(CapacityToShipPackagesWithinDDaysSolution),
                nameof(CapacityToShipPackagesWithinDDaysSolution.ShipWithinDaysByPredicateSearch)),
            typeof(MonotoneBoundarySearch),
            MonotoneBoundarySearch.ComputedFeasibility,
            CapacitySource),
        Relationship.ReducesTo(
            (typeof(SplitArrayLargestSumSolution),
                nameof(SplitArrayLargestSumSolution.MinimizedLargestSumByManualBinarySearch)),
            typeof(MonotoneBoundarySearch),
            MonotoneBoundarySearch.ComposedFeasibility,
            SplitArraySource),
        Relationship.ReducesTo(
            (typeof(SplitArrayLargestSumSolution),
                nameof(SplitArrayLargestSumSolution.MinimizedLargestSumByPredicateSearch)),
            typeof(MonotoneBoundarySearch),
            MonotoneBoundarySearch.ComposedFeasibility,
            SplitArraySource),
    ];
}
