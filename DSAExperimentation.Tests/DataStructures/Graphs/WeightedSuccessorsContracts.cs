using DSAExperimentation.Experiments.Declarations;
using DSAExperimentation.Experiments.Families.Graphs;

namespace DSAExperimentation.Tests.DataStructures.Graphs;

// The weighted successors' integer-vertex configurations, each running WeightedSuccessorsContractTests (program S):
// the adjacency array of growable lists and the compressed runs. They are generated from
// WeightedSuccessorsConfigurations (phase 5), one per configuration declared Verified.
[LawConfigurations(typeof(WeightedSuccessorsConfigurations))]
public static partial class WeightedSuccessorsContracts;
