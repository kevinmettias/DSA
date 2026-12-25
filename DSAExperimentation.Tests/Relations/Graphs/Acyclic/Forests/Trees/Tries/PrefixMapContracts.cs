using DSAExperimentation.Experiments.Declarations;
using DSAExperimentation.Experiments.Families.Tries;

namespace DSAExperimentation.Tests.Relations.Graphs.Acyclic.Forests.Trees.Tries;

// The prefix maps' contract configurations (program S): the word trie under dense and packed slots and hashed
// children, the edge-map trie, the sorted array and the prefix closure. They are generated from
// PrefixMapConfigurations (phase 5), one per configuration declared Verified.
[LawConfigurations(typeof(PrefixMapConfigurations))]
public static partial class PrefixMapContracts;
