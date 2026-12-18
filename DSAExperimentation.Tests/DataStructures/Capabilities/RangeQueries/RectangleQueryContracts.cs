using DSAExperimentation.Experiments.Declarations;
using DSAExperimentation.Experiments.Families.RangeQueries;

namespace DSAExperimentation.Tests.DataStructures.Capabilities.RangeQueries;

// The rectangle query's configurations (program S): the static prefix-sum structures run RectangleQueryContractTests
// and the point-add structures run PointAddRectangleQueryContractTests. They are generated from
// RectangleQueryConfigurations (phase 5), one per configuration declared Verified.
[LawConfigurations(typeof(RectangleQueryConfigurations))]
public static partial class RectangleQueryContracts;
