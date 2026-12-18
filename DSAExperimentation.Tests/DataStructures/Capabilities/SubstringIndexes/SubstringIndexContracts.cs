using DSAExperimentation.Experiments.Declarations;
using DSAExperimentation.Experiments.Families.SubstringIndexes;

namespace DSAExperimentation.Tests.DataStructures.Capabilities.SubstringIndexes;

// The substring-index configurations (program S): the sorted suffix array, the compressed suffix tree, the suffix
// automaton and the hashed text, generated from SubstringIndexConfigurations (phase 5), one per configuration declared
// Verified.
[LawConfigurations(typeof(SubstringIndexConfigurations))]
public static partial class SubstringIndexContracts;
