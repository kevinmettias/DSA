using DSAExperimentation.Experiments.Declarations;
using DSAExperimentation.Experiments.Families.Caches;

namespace DSAExperimentation.Tests.Transitions.Retention.Caches;

// The least-recently-used configurations, each running LruCacheContractTests (program S), from general to dedicated to
// minimal: the policy cache with its uses stamped in three ordered sets, the policy cache under the linked recency
// order, the dedicated linked cache, and the scanned arrays.
// Its configurations are generated from LruCacheConfigurations (phase 5, P5.2), one per configuration declared
// Verified; this class keeps only what the suite's Create does not supply: the streams the treap's priorities and the
// skip list's towers are drawn from.
[LawConfigurations(typeof(LruCacheConfigurations))]
public static partial class LruCacheContracts
{
    private const int Seed = 77;

    private static Random Priorities() => new(Seed);

    private static Random Towers() => new(Seed);
}
