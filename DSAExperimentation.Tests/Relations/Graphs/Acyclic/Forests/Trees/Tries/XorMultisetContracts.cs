using DSAExperimentation.Experiments.Declarations;
using DSAExperimentation.Experiments.Families.Tries;

namespace DSAExperimentation.Tests.Relations.Graphs.Acyclic.Forests.Trees.Tries;

// The XOR multisets' contract configurations (program S): the pooled counted bit trie, the one trie's
// CountedBitTrie through its view, the scanned list and the sorted array. They are generated from
// XorMultisetConfigurations (phase 5), one per configuration declared Verified.
[LawConfigurations(typeof(XorMultisetConfigurations))]
public static partial class XorMultisetContracts;
