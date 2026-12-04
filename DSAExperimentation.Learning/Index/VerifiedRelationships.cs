using DSAExperimentation.LeetCode.Harness;
using DSAExperimentation.Learning.Model;

namespace DSAExperimentation.Learning.Index;

// What the catalog's verification proves (ARCHITECTURE 21.4, 21.5, Verified evidence): a strategy
// that has at least one case judged against a recorded output or the question's answer check
// implements its question. The verdicts are P0.3's, computed by the same CatalogVerification the
// solutions' tests read, so the row exists only where a run was judged - execution-only, skipped and
// failed verdicts prove nothing.
internal static class VerifiedRelationships
{
    internal const string Source = "catalog verification: judged cases";

    internal static IEnumerable<IndexRow> OfSolution(Type solution)
    {
        var verification = CatalogVerification.For(solution);
        var question = TypeIdentity.Of(solution);

        foreach (var strategy in CatalogStrategy.Of(solution))
        {
            if (verification.HasJudged(strategy.Name))
            {
                yield return new IndexRow(
                    new IndexEnds(StrategyIdentity.Of(solution, strategy.Name), question),
                    RelationshipKind.Implements,
                    EvidenceClass.Verified,
                    Source);
            }
        }
    }
}
