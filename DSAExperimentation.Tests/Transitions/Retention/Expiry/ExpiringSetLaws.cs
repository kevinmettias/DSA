using DSAExperimentation.Experiments.Declarations;
using DSAExperimentation.Experiments.Families.Timed;

namespace DSAExperimentation.Tests.Transitions.Retention.Expiry;

// The expiring-set configurations, each running ExpiringSetLawTests (program S), from general to dedicated to minimal:
// lives in an indexed heap, an AVL tree and a skip list, in each of the deadline family's queues - the binary heap, the bucketed ring,
// the priority queue over a pairing heap and the scan - the TTL cache's deadline queue, the queue of lives, and the
// scanned list.
// Its configurations are generated from ExpiringSetConfigurations (phase 5, P5.2), one per configuration declared
// Verified; this class keeps only what the suite's Create does not supply: the stream the skip list's towers are drawn
// from.
[LawConfigurations(typeof(ExpiringSetConfigurations))]
public static partial class ExpiringSetLaws
{
    private const int Seed = 61;

    private static Random Towers() => new(Seed);
}
