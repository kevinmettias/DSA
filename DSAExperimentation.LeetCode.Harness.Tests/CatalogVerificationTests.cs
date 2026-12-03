using DSAExperimentation.LeetCode.Harness.Tests.Probes;

namespace DSAExperimentation.LeetCode.Harness.Tests;

// The verdict model over probe solutions enrolled on real questions: Move Zeroes' dataset cases record no
// output, so they exercise differential and execution-only, and Wiggle Sort II's question has an answer
// check, so its unrecorded cases are execution-only rather than differential. Each class of verdict and
// the ineligibility rule are shown here, on cases whose shapes the probes choose.
public sealed class CatalogVerificationTests
{
    private static readonly CatalogVerification Agreeing = CatalogVerification.For(typeof(MoveZeroesProbeSolution));
    private static readonly CatalogVerification Solo = CatalogVerification.For(typeof(MoveZeroesSoloProbeSolution));
    private static readonly CatalogVerification Reached = CatalogVerification.For(typeof(MoveZeroesReachProbeSolution));
    private static readonly CatalogVerification Disagreeing = CatalogVerification.For(typeof(MoveZeroesDisagreeingProbeSolution));
    private static readonly CatalogVerification Checked = CatalogVerification.For(typeof(WiggleSortProbeSolution));

    // The two strategies below, named once so a rename breaks the compilation.
    private const string Compaction = nameof(MoveZeroesProbeSolution.MoveByStableCompaction);
    private const string Swaps = nameof(MoveZeroesProbeSolution.MoveBySwaps);
    private const string ReachedCompaction = nameof(MoveZeroesReachProbeSolution.MoveByStableCompaction);
    private const string ReachedSwaps = nameof(MoveZeroesReachProbeSolution.MoveBySwaps);
    private const string WrongOnOne = nameof(MoveZeroesDisagreeingProbeSolution.MoveByWrongOnOne);
    private const string Interleave = nameof(WiggleSortProbeSolution.WiggleBySortedInterleave);

    [Fact]
    public void RecordedCases_AreJudged()
    {
        var cases = Agreeing.CasesOf(Compaction);
        var verdicts = Agreeing.VerdictsOf(Compaction);

        Assert.Contains(
            Enumerable.Range(0, cases.Count),
            index => cases[index].HasExpectedOutput && verdicts[index].Kind == CatalogVerdictKind.Judged);
        Assert.DoesNotContain(verdicts, verdict => verdict.IsFailed);
    }

    [Fact]
    public void UnrecordedCases_TwoAgreeingStrategies_AreDifferential()
    {
        var cases = Agreeing.CasesOf(Compaction);
        var verdicts = Agreeing.VerdictsOf(Compaction);

        Assert.Contains(
            Enumerable.Range(0, cases.Count),
            index => !cases[index].HasExpectedOutput && verdicts[index].Kind == CatalogVerdictKind.Differential);
    }

    [Fact]
    public void UnrecordedCases_OneStrategyAlone_AreExecutionOnly()
    {
        var counts = Solo.CountsOf(nameof(MoveZeroesSoloProbeSolution.MoveByStableCompaction));

        Assert.True(counts.GetValueOrDefault(CatalogVerdictKind.ExecutionOnly) > 0);
        Assert.Equal(0, counts.GetValueOrDefault(CatalogVerdictKind.Differential));
        Assert.True(counts.GetValueOrDefault(CatalogVerdictKind.Judged) > 0);
    }

    [Fact]
    public void AnswerCheckWithAnUnrecordedCase_IsExecutionOnly()
    {
        var counts = Checked.CountsOf(Interleave);

        Assert.True(counts.GetValueOrDefault(CatalogVerdictKind.ExecutionOnly) > 0);
        Assert.Equal(0, counts.GetValueOrDefault(CatalogVerdictKind.Differential));
        Assert.True(counts.GetValueOrDefault(CatalogVerdictKind.Judged) > 0);
    }

    [Fact]
    public void ReachedStrategy_SkipsItsCase_AndIsNotCompared()
    {
        var cases = Reached.CasesOf(ReachedSwaps);
        var reached = Reached.VerdictsOf(ReachedCompaction);
        var freed = Reached.VerdictsOf(ReachedSwaps);
        var shortIndex = IndexOfUnrecorded(cases, "[0,0,1]");
        var longIndex = IndexOfUnrecorded(cases, "[4,2,4,0,0,3,0,5,1,0]");

        Assert.Equal(CatalogVerdictKind.Differential, reached[shortIndex].Kind);
        Assert.Equal(CatalogVerdictKind.Differential, freed[shortIndex].Kind);

        Assert.Equal(CatalogVerdictKind.Skipped, reached[longIndex].Kind);
        Assert.Contains("reach", reached[longIndex].Detail!, StringComparison.Ordinal);

        // The reached strategy is not a finisher for the long case, so the freed one has no agreement to
        // make: execution-only, never differential.
        Assert.Equal(CatalogVerdictKind.ExecutionOnly, freed[longIndex].Kind);
    }

    [Fact]
    public void DisagreementOnAnUnrecordedCase_FailsEveryGroup()
    {
        var cases = Disagreeing.CasesOf(WrongOnOne);
        var index = IndexOfUnrecorded(cases, "[1]");
        var compaction = Disagreeing.VerdictsOf(Compaction)[index];
        var wrong = Disagreeing.VerdictsOf(WrongOnOne)[index];

        Assert.True(compaction.IsFailed);
        Assert.True(wrong.IsFailed);
        Assert.Contains(Compaction, compaction.Detail!, StringComparison.Ordinal);
        Assert.Contains(WrongOnOne, compaction.Detail!, StringComparison.Ordinal);
    }

    [Fact]
    public void EveryProbe_CountsSumToItsCaseTotal()
    {
        foreach (var (verification, strategy) in Probes())
        {
            var verdicts = verification.VerdictsOf(strategy);

            Assert.Equal(verdicts.Count, verification.CountsOf(strategy).Values.Sum());
        }
    }

    private static IEnumerable<(CatalogVerification Verification, string Strategy)> Probes()
    {
        yield return (Agreeing, Compaction);
        yield return (Solo, nameof(MoveZeroesSoloProbeSolution.MoveByStableCompaction));
        yield return (Reached, ReachedCompaction);
        yield return (Reached, ReachedSwaps);
        yield return (Disagreeing, WrongOnOne);
        yield return (Checked, Interleave);
    }

    // The index of the catalog case whose single input is text, which must record no output.
    private static int IndexOfUnrecorded(IReadOnlyList<DSAExperimentation.LeetCode.Catalog.LeetCodeCase> cases, string input)
    {
        var index = Enumerable.Range(0, cases.Count)
            .Single(candidate => cases[candidate].Inputs is [var only] && only == input);

        Assert.False(cases[index].HasExpectedOutput);
        return index;
    }
}
