using DSAExperimentation.Experiments.Declarations;
using DSAExperimentation.Experiments.Families.SubstringIndexes;

namespace DSAExperimentation.Tests.Products.Sequences.Substrings;

// The common-prefix queries' configurations, each running CommonPrefixContractTests (program S): the suffix array
// under a segment tree, under the bottom-up segment tree and under a sparse table, the rolling hash searched by length,
// and the direct comparison.
// Its configurations are generated from CommonPrefixConfigurations (phase 5), one per configuration declared
// Verified.
[LawConfigurations(typeof(CommonPrefixConfigurations))]
public static partial class CommonPrefixContracts;
