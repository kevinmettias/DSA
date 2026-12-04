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
    private static readonly CatalogVerification DomainOnly = CatalogVerification.For(typeof(MoveZeroesDomainProbeSolution));
    private static readonly CatalogVerification DomainAndReach = CatalogVerification.For(typeof(MoveZeroesDomainReachProbeSolution));
    private static readonly CatalogVerification AllRefused = CatalogVerification.For(typeof(MoveZeroesAllRefusedDomainProbeSolution));

    // An unrecorded Move Zeroes case of three elements, inside the domain probes' bound, and one of ten,
    // outside it.
    private const string ShortInput = "[0,0,1]";
    private const string LongInput = "[4,2,4,0,0,3,0,5,1,0]";

    // The two strategies below, named once so a rename breaks the compilation.
    private const string Compaction = nameof(MoveZeroesProbeSolution.MoveByStableCompaction);
    private const string Swaps = nameof(MoveZeroesProbeSolution.MoveBySwaps);
    private const string ReachedCompaction = nameof(MoveZeroesReachProbeSolution.MoveByStableCompaction);
    private const string ReachedSwaps = nameof(MoveZeroesReachProbeSolution.MoveBySwaps);
    private const string WrongOnOne = nameof(MoveZeroesDisagreeingProbeSolution.MoveByWrongOnOne);
    private const string Interleave = nameof(WiggleSortProbeSolution.WiggleBySortedInterleave);
    private const string RestrictedCompaction = nameof(MoveZeroesDomainProbeSolution.MoveByRestrictedCompaction);
    private const string FreedSwaps = nameof(MoveZeroesDomainProbeSolution.MoveBySwaps);
    private const string ShortCompaction = nameof(MoveZeroesDomainReachProbeSolution.MoveByShortCompaction);
    private const string NeverApplicable = nameof(MoveZeroesAllRefusedDomainProbeSolution.MoveByNeverApplicable);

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

    // A case the strategy's declared domain refuses is not applicable: counted, naming the domain type,
    // and never failed. A case inside the domain is still differential against the other strategy.
    [Fact]
    public void DomainRefusedCase_IsNotApplicable_AndNeverFailed()
    {
        var cases = DomainOnly.CasesOf(RestrictedCompaction);
        var verdicts = DomainOnly.VerdictsOf(RestrictedCompaction);
        var counts = DomainOnly.CountsOf(RestrictedCompaction);
        var outside = IndexOfUnrecorded(cases, LongInput);
        var inside = IndexOfUnrecorded(cases, ShortInput);

        Assert.Equal(CatalogVerdictKind.Differential, verdicts[inside].Kind);
        Assert.Equal(CatalogVerdictKind.NotApplicable, verdicts[outside].Kind);
        Assert.Contains("domain", DetailOf(verdicts[outside]), StringComparison.Ordinal);
        Assert.Contains(nameof(MoveZeroesShortDomain), DetailOf(verdicts[outside]), StringComparison.Ordinal);
        Assert.True(counts.GetValueOrDefault(CatalogVerdictKind.NotApplicable) > 0);
        Assert.Equal(0, counts.GetValueOrDefault(CatalogVerdictKind.Skipped));
        Assert.DoesNotContain(verdicts, verdict => verdict.IsFailed);
        Assert.Equal(verdicts.Count, counts.Values.Sum());
    }

    // Eligibility is read promise, then domain, then reach: a case inside the domain but beyond the reach
    // is skipped for its budget, while a case the domain refuses is not applicable even though the reach
    // would also leave it out.
    [Fact]
    public void DomainRefusedCase_IsNotApplicable_EvenBeyondTheReach()
    {
        var cases = DomainAndReach.CasesOf(ShortCompaction);
        var verdicts = DomainAndReach.VerdictsOf(ShortCompaction);
        var insideBeyondReach = IndexOfUnrecorded(cases, ShortInput);
        var outside = IndexOfUnrecorded(cases, LongInput);

        Assert.Equal(CatalogVerdictKind.Skipped, verdicts[insideBeyondReach].Kind);
        Assert.Contains("reach", DetailOf(verdicts[insideBeyondReach]), StringComparison.Ordinal);
        Assert.Equal(CatalogVerdictKind.NotApplicable, verdicts[outside].Kind);
    }

    // The other strategy's own run still includes the case the restricted strategy's domain refuses.
    [Fact]
    public void DomainRefusedCase_IsInTheOtherStrategysOwnRun()
    {
        var freedColumns = CatalogStrategy.Of(typeof(MoveZeroesDomainProbeSolution))
            .Single(strategy => strategy.Name == FreedSwaps)
            .Columns();

        Assert.Contains(freedColumns.Cases, testCase => IsCaseWithInput(testCase, LongInput));
    }

    // The domain-refused case is no finisher for a differential check, so the other strategy's verdict on
    // it is execution-only, never differential.
    [Fact]
    public void DomainRefusedCase_LeavesTheOtherStrategyExecutionOnly()
    {
        var cases = DomainOnly.CasesOf(FreedSwaps);
        var outside = IndexOfUnrecorded(cases, LongInput);

        Assert.Equal(CatalogVerdictKind.ExecutionOnly, DomainOnly.VerdictsOf(FreedSwaps)[outside].Kind);
    }

    // The comparison leaves the domain-refused case out, so every compared arm answers the same cases.
    [Fact]
    public void DomainRefusedCase_IsLeftOutOfTheComparison() =>
        Assert.DoesNotContain(
            CatalogColumns.For(typeof(MoveZeroesDomainProbeSolution), typeof(int[])).Cases,
            testCase => IsCaseWithInput(testCase, LongInput));

    // A strategy all of whose cases are not applicable is never judged, so P0.3's coverage rule - which
    // exempts a strategy only when a case was judged - does not exempt it from a named test.
    [Fact]
    public void StrategyWithEveryCaseNotApplicable_IsNeverJudged()
    {
        var counts = AllRefused.CountsOf(NeverApplicable);

        Assert.Equal(AllRefused.CasesOf(NeverApplicable).Count, counts.GetValueOrDefault(CatalogVerdictKind.NotApplicable));
        Assert.Equal(0, counts.GetValueOrDefault(CatalogVerdictKind.Judged));
        Assert.False(AllRefused.HasJudged(NeverApplicable));
    }

    // A not-applicable verdict names the domain type in its detail and is never counted as a failure.
    [Fact]
    public void NotApplicable_NamesTheDomainInItsDetail_AndIsNotAFailure()
    {
        var verdict = CatalogVerdict.NotApplicable("the strategy's domain, ExampleDomain");

        Assert.Equal(CatalogVerdictKind.NotApplicable, verdict.Kind);
        Assert.Equal("the strategy's domain, ExampleDomain", DetailOf(verdict));
        Assert.False(verdict.IsFailed);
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
        yield return (DomainOnly, RestrictedCompaction);
        yield return (DomainOnly, FreedSwaps);
        yield return (DomainAndReach, ShortCompaction);
        yield return (AllRefused, NeverApplicable);
    }

    // The index of the catalog case whose single input is text, which must record no output.
    private static int IndexOfUnrecorded(IReadOnlyList<DSAExperimentation.LeetCode.Catalog.LeetCodeCase> cases, string input)
    {
        var index = Enumerable.Range(0, cases.Count)
            .Single(candidate => cases[candidate].Inputs is [var only] && only == input);

        Assert.False(cases[index].HasExpectedOutput);
        return index;
    }

    // A verdict's detail, which every ineligible verdict states: a skip's reason, a not-applicable case's
    // domain or a failure's account.
    private static string DetailOf(CatalogVerdict verdict) =>
        verdict.Detail ?? throw new InvalidOperationException($"{verdict.Kind} carries no detail.");

    private static bool IsCaseWithInput(DSAExperimentation.LeetCode.Catalog.LeetCodeCase testCase, string input) =>
        testCase.Inputs is [var only] && only == input;
}
