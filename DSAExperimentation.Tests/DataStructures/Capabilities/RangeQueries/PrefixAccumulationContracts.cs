using DSAExperimentation.Experiments.Declarations;
using DSAExperimentation.Experiments.Families.RangeQueries;

namespace DSAExperimentation.Tests.DataStructures.Capabilities.RangeQueries;

// The prefix-accumulation range-query configurations, each running PrefixAccumulationContractTests (program S): the
// scan, stored prefix totals, general Fenwick tree and dedicated sum Fenwick tree. Its configurations are generated
// from PrefixAccumulationConfigurations (phase 5), one per configuration declared Verified.
[LawConfigurations(typeof(PrefixAccumulationConfigurations))]
public static partial class PrefixAccumulationContracts;
