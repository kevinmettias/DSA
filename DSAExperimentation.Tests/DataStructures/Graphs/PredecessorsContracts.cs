using DSAExperimentation.Experiments.Declarations;
using DSAExperimentation.Experiments.Families.Graphs;

namespace DSAExperimentation.Tests.DataStructures.Graphs;

// The reverse relation's configurations, each running PredecessorsContractTests (program S): the reversal into lists,
// the compressed runs, the symmetric relation's own successors and the scan. They are generated from
// PredecessorsConfigurations (phase 5), one per configuration declared Verified.
[LawConfigurations(typeof(PredecessorsConfigurations))]
public static partial class PredecessorsContracts;
