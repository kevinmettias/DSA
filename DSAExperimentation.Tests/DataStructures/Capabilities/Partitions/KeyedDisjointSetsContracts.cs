using DSAExperimentation.Experiments.Declarations;
using DSAExperimentation.Experiments.Families.Partitions;

namespace DSAExperimentation.Tests.DataStructures.Capabilities.Partitions;

// The keyed disjoint sets' configurations, each running KeyedDisjointSetsContractTests (program S), from most
// general to hard-coded: the indexed partition under several maps and disjoint sets, the hash-map composition, the
// forest in dictionaries and the member lists. They are generated from KeyedDisjointSetsConfigurations (phase 5),
// one per configuration declared Verified.
[LawConfigurations(typeof(KeyedDisjointSetsConfigurations))]
public static partial class KeyedDisjointSetsContracts;
