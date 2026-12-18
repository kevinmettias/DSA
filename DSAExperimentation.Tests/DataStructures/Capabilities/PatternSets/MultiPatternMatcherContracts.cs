using DSAExperimentation.Experiments.Declarations;
using DSAExperimentation.Experiments.Families.PatternSets;

namespace DSAExperimentation.Tests.DataStructures.Capabilities.PatternSets;

// The multi-pattern matchers' configurations, each running MultiPatternMatcherContractTests (program S): the
// Aho-Corasick automaton; one search per pattern under the prefix function, the Z-function and the rolling hash; the
// length buckets; and the naive comparison. They are generated from MultiPatternMatcherConfigurations (phase 5), one
// per configuration declared Verified.
[LawConfigurations(typeof(MultiPatternMatcherConfigurations))]
public static partial class MultiPatternMatcherContracts;
