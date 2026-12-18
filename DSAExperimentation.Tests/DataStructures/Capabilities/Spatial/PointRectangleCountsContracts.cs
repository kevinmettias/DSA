using DSAExperimentation.Experiments.Declarations;
using DSAExperimentation.Experiments.Families.Spatial;

namespace DSAExperimentation.Tests.DataStructures.Capabilities.Spatial;

// The range counters' configurations, each running PointRectangleCountsContractTests (program S): the k-d tree, the
// grid buckets, counts in the two-dimensional Fenwick tree, in fixed row Fenwick trees, in general rows over sum
// Fenwick trees and square-root blocks, in the scan, and the point list. They are generated from
// PointRectangleCountsConfigurations (phase 5), one per configuration declared Verified; this class keeps the bucket
// side the suite uses.
[LawConfigurations(typeof(PointRectangleCountsConfigurations))]
public static partial class PointRectangleCountsContracts
{
    private const int CellSide = 3;
}
