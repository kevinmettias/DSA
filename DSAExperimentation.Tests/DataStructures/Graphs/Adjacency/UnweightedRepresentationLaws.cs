using DSAExperimentation.Experiments.Declarations;
using DSAExperimentation.Experiments.Families.Graphs;

namespace DSAExperimentation.Tests.DataStructures.Graphs.Adjacency;

// The unweighted representations, each running UnweightedRepresentationLawTests (program S): the node graph, the
// arrays per vertex, the compressed runs, the sorted edge list and the bit matrix. They are generated from
// UnweightedRepresentationConfigurations (phase 5), one per configuration declared Verified.
[LawConfigurations(typeof(UnweightedRepresentationConfigurations))]
public static partial class UnweightedRepresentationLaws;
