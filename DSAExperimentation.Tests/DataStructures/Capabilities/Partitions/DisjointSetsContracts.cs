using DSAExperimentation.Experiments.Declarations;
using DSAExperimentation.Experiments.Families.Partitions;

namespace DSAExperimentation.Tests.DataStructures.Capabilities.Partitions;

// The disjoint sets' configurations, each running DisjointSetsContractTests (program S), from most general to
// hard-coded: the reachability partition, the union-find forest under several policies, quick-find and DisjointSet.
// They are generated from DisjointSetsConfigurations (phase 5), one per configuration declared Verified.
[LawConfigurations(typeof(DisjointSetsConfigurations))]
public static partial class DisjointSetsContracts;
