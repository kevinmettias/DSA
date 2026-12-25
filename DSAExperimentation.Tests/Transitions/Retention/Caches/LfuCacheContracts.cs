using DSAExperimentation.Experiments.Declarations;
using DSAExperimentation.Experiments.Families.Caches;

namespace DSAExperimentation.Tests.Transitions.Retention.Caches;

// The least-frequently-used configurations, each running LfuCacheContractTests (program S), from general to dedicated to
// minimal: the policy cache with its ranks in an AVL tree and in a skip list, the policy cache over the frequency
// buckets, the dedicated bucketed cache, and the scanned arrays.
// Its configurations are generated from LfuCacheConfigurations (phase 5, P5.2), one per configuration declared
// Verified; this class keeps only what the suite's Create does not supply: the stream the skip list's towers are drawn
// from.
[LawConfigurations(typeof(LfuCacheConfigurations))]
public static partial class LfuCacheContracts
{
    private const int Seed = 78;

    private static Random Towers() => new(Seed);
}
