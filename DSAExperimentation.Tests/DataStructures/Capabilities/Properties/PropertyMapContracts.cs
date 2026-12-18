using DSAExperimentation.Experiments.Declarations;
using DSAExperimentation.Experiments.Families.Properties;

namespace DSAExperimentation.Tests.DataStructures.Capabilities.Properties;

// The property map's configurations, each running PropertyMapContractTests (program S): the chained hash map and
// the BCL dictionary, open addressing, direct addressing over a dense universe, the sorted array, and the
// association list. They are generated from PropertyMapConfigurations (phase 5), one per configuration declared
// Verified; this class keeps the universe size the suite uses.
[LawConfigurations(typeof(PropertyMapConfigurations))]
public static partial class PropertyMapContracts
{
    private const int Keys = 24;
}
