using DSAExperimentation.Experiments.Declarations;
using DSAExperimentation.Experiments.Families.Ancestry;

namespace DSAExperimentation.Tests.Relations.Graphs.Acyclic.Forests.Trees.Ancestry;

// The lowest-common-ancestor configurations, each running LowestCommonAncestorsContractTests (program S), from general
// to minimal: the tour's range minimum in a sparse table, a bottom-up segment tree and the recursive segment tree, the
// tour hard-wired to its segment tree, the jump pointers, and the climb. They are generated from
// LowestCommonAncestorConfigurations (phase 5), one per configuration declared Verified.
[LawConfigurations(typeof(LowestCommonAncestorConfigurations))]
public static partial class LowestCommonAncestorsContracts;
