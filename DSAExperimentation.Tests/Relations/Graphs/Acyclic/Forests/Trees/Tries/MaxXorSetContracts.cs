using DSAExperimentation.Experiments.Declarations;
using DSAExperimentation.Experiments.Families.Tries;

namespace DSAExperimentation.Tests.Relations.Graphs.Acyclic.Forests.Trees.Tries;

// The maximum-XOR sets' contract configurations (program S): the two-field bit trie, the one trie's BitTrie through
// its view, the scanned hash set and the sorted array. They are generated from MaxXorSetConfigurations (phase 5),
// one per configuration declared Verified.
[LawConfigurations(typeof(MaxXorSetConfigurations))]
public static partial class MaxXorSetContracts;
