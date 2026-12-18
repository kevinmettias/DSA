using DSAExperimentation.Experiments.Declarations;
using DSAExperimentation.Experiments.Families.Frontiers;

namespace DSAExperimentation.Tests.DataStructures.Capabilities.Frontiers;

// The frontier configurations, each running ParetoFrontierContractTests (program S): the scanned list under the
// minimize-both order, and the staircase that order allows. They are generated from ParetoFrontierConfigurations
// (phase 5), one per configuration declared Verified.
[LawConfigurations(typeof(ParetoFrontierConfigurations))]
public static partial class ParetoFrontierContracts;
