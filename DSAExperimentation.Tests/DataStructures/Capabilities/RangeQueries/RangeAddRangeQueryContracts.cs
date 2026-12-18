using DSAExperimentation.Experiments.Declarations;
using DSAExperimentation.Experiments.Families.RangeQueries;

namespace DSAExperimentation.Tests.DataStructures.Capabilities.RangeQueries;

// The range-add range query's configurations, each running RangeAddRangeQueryContractTests (program S): the range
// Fenwick tree over the product group, the lazy segment tree, the difference trees over the general Fenwick tree, the
// dedicated sum tree and the square-root blocks, the dedicated sum range tree, and the plain array.
// Its configurations are generated from RangeAddRangeQueryConfigurations (phase 5), one per configuration declared
// Verified.
[LawConfigurations(typeof(RangeAddRangeQueryConfigurations))]
public static partial class RangeAddRangeQueryContracts;
