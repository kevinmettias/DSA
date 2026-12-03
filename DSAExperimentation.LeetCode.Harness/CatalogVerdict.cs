namespace DSAExperimentation.LeetCode.Harness;

// What one strategy's run over one catalog case established (ARCHITECTURE 17.13, 21.5). Each eligible run
// - the case keeps the question's promise and is within the strategy's own reach - gets exactly one of the
// first three or failed; an ineligible case is skipped, with the reason. Agreement is not correctness, so
// a differential verdict says only that every eligible strategy finished the case with the same answer
// where the catalog records none; it is never counted as judged.
internal enum CatalogVerdictKind
{
    // A recorded output, or the question's answer check over one, accepted the answer.
    Judged,

    // No recorded output and no answer check: every eligible strategy that finished the case answered it
    // the same way, by the question's order rule and tolerance.
    Differential,

    // No recorded output and nothing meaningful to compare with: no other eligible strategy finished the
    // case, or the question's answer check lets several answers stand, so equal refusals prove nothing.
    ExecutionOnly,

    // The case is outside the strategy's run: the question's promise keeps it from the catalog, or the
    // strategy's own reach (budget) leaves it out.
    Skipped,

    // The recorded output or answer check refused the answer, the strategy threw, or the eligible
    // strategies disagreed on a case with no oracle.
    Failed,
}

// One verdict, with the skipped case's reason or the failure's detail. A failure on a case with no oracle
// names each group of strategies that agreed, since nothing says which group is right.
internal readonly record struct CatalogVerdict(CatalogVerdictKind Kind, string? Detail = null)
{
    public bool IsFailed => Kind == CatalogVerdictKind.Failed;

    public static CatalogVerdict Judged() => new(CatalogVerdictKind.Judged);

    public static CatalogVerdict Differential() => new(CatalogVerdictKind.Differential);

    public static CatalogVerdict ExecutionOnly() => new(CatalogVerdictKind.ExecutionOnly);

    public static CatalogVerdict Skipped(string reason) => new(CatalogVerdictKind.Skipped, reason);

    public static CatalogVerdict Failed(string detail) => new(CatalogVerdictKind.Failed, detail);
}
