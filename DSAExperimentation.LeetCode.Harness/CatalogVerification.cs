using System.Collections.Concurrent;
using System.Diagnostics;
using System.Runtime.ExceptionServices;
using System.Text.Json.Nodes;
using DSAExperimentation.LeetCode.Catalog;

namespace DSAExperimentation.LeetCode.Harness;

// The verification status of every strategy of one enrolled solution over the catalog's cases
// (ARCHITECTURE 17.13, 21.5): each eligible strategy-case run is judged, differential, execution-only or
// failed, a case the strategy's declared domain refuses is not applicable with the domain named, and a
// case the promise or the strategy's own reach leaves out is skipped with its reason. A strategy is
// eligible for a case when the question's promise keeps it, the case is inside the strategy's declared
// domain and it is within the strategy's own reach; only eligible strategies are ever compared with one
// another. The whole solution is run once per process, so the per-strategy theories read from one
// computation and other strategies are run only where a case records no answer and the question has no
// answer check.
internal sealed class CatalogVerification
{
    // The stack a verification runs on. A strategy's recursion is as deep as LeetCode's largest input
    // lets it be (LC 1411's memoized recurrence descends once per row, to n = 5000), and a test runner's
    // pool thread has 1 MB, which that depth overflows; the overflow kills the test host rather than
    // failing one test. 64 MB is reserved address space, committed only as the recursion uses it.
    private const int VerificationStackBytes = 64 * 1024 * 1024;

    private const string NeitherResultNorFailureMessage = "The verification thread set neither a result nor a failure.";

    // One verification per solution, computed once however many tests ask for it.
    private static readonly ConcurrentDictionary<Type, Lazy<CatalogVerification>> BySolution = new();

    private readonly IReadOnlyDictionary<string, StrategyRun> _runs;

    private CatalogVerification(IReadOnlyDictionary<string, StrategyRun> runs) => _runs = runs;

    // The verification of one enrolled solution.
    public static CatalogVerification For(Type solution) =>
        BySolution.GetOrAdd(
            solution,
            type => new Lazy<CatalogVerification>(() => Compute(type), LazyThreadSafetyMode.ExecutionAndPublication)).Value;

    // One strategy's verdicts, one per case of the question's catalog, in catalog order.
    public IReadOnlyList<CatalogVerdict> VerdictsOf(string strategyName) => RunOf(strategyName).Verdicts;

    // The question's catalog cases, in the order the verdicts follow.
    public IReadOnlyList<LeetCodeCase> CasesOf(string strategyName) => RunOf(strategyName).Cases;

    // How many of a strategy's cases landed in each class.
    public IReadOnlyDictionary<CatalogVerdictKind, int> CountsOf(string strategyName)
    {
        var counts = new Dictionary<CatalogVerdictKind, int>();

        foreach (var verdict in RunOf(strategyName).Verdicts)
        {
            counts[verdict.Kind] = counts.GetValueOrDefault(verdict.Kind) + 1;
        }

        return counts;
    }

    // Whether at least one case was judged against a recorded output or the question's answer check: the
    // only evidence that excuses a strategy from a named test (P0.3's coverage rule).
    public bool HasJudged(string strategyName) =>
        RunOf(strategyName).Verdicts.Any(verdict => verdict.Kind == CatalogVerdictKind.Judged);

    // The inputs a strategy left changed, each one line naming the strategy, the change and the case;
    // empty when it changed none.
    public IReadOnlyList<string> InputChangesOf(string strategyName) => RunOf(strategyName).InputChanges;

    private StrategyRun RunOf(string strategyName) =>
        _runs.TryGetValue(strategyName, out var run)
            ? run
            : throw new InvalidOperationException($"{strategyName} is not a strategy of this solution.");

    // Runs the verification on a thread of its own, whose stack fits the deepest recursion a catalog
    // case asks for, and rethrows anything it throws on the caller's thread.
    private static CatalogVerification Compute(Type solution)
    {
        CatalogVerification? verification = null;
        ExceptionDispatchInfo? failure = null;
        var thread = new Thread(
            () =>
            {
                try
                {
                    verification = ComputeHere(solution);
                }
                catch (Exception exception)
                {
                    failure = ExceptionDispatchInfo.Capture(exception);
                }
            },
            VerificationStackBytes);

        thread.Start();
        thread.Join();
        failure?.Throw();

        // The thread's body either assigned the verification or captured the exception rethrown above.
        return verification ?? throw new UnreachableException(NeitherResultNorFailureMessage);
    }

    private static CatalogVerification ComputeHere(Type solution)
    {
        var question = CatalogColumns.QuestionOf(solution);
        var strategies = CatalogStrategy.Of(solution);
        var cases = LeetCodeCatalog.Cases(question.TitleSlug);

        var runs = strategies.ToDictionary(
            strategy => strategy.Name,
            strategy => Run(strategy, question, cases),
            StringComparer.Ordinal);

        Classify(question, cases, strategies, runs);

        return new CatalogVerification(runs);
    }

    // Every case a strategy runs once, recording its answer or its exception and whether the call changed
    // its inputs. The columns hold exactly the eligible cases, in catalog order, so the kept index is the
    // position of the next eligible case. Eligibility is read promise, then domain, then reach, so a case
    // the domain refuses is not applicable even where the reach would also leave it out. A successful run
    // stays Pending until Classify has an answer for every strategy on the case.
    private static StrategyRun Run(CatalogStrategy strategy, LeetCodeQuestionAttribute question, IReadOnlyList<LeetCodeCase> cases)
    {
        var verdicts = new CatalogVerdict[cases.Count];
        var answers = new Dictionary<int, JsonNode?>();
        var threw = new HashSet<int>();
        var inputChanges = new List<string>();
        var columns = strategy.Columns();
        var kept = 0;

        for (var index = 0; index < cases.Count; index++)
        {
            var testCase = cases[index];

            if (!strategy.IsDesign)
            {
                if (!strategy.IsPromiseKept(testCase))
                {
                    verdicts[index] = CatalogVerdict.Skipped("the question's promise");
                    continue;
                }

                if (!strategy.IsInDomain(testCase))
                {
                    verdicts[index] = CatalogVerdict.NotApplicable($"the strategy's domain, {DomainNameOf(strategy)}");
                    continue;
                }

                if (!strategy.IsWithinReach(testCase))
                {
                    verdicts[index] = CatalogVerdict.Skipped("the strategy's reach");
                    continue;
                }
            }

            try
            {
                var (answer, changes) = strategy.AnswerToAndInputChanges(columns, kept);
                answers[index] = answer;

                // Every eligible run starts execution-only and is resolved by Classify; a run that has no
                // oracle and no other finisher stays there.
                verdicts[index] = CatalogVerdict.ExecutionOnly();

                foreach (var change in changes)
                {
                    inputChanges.Add($"{strategy.Name} changed {change} on {string.Join(" | ", testCase.Inputs)}, and neither it nor its question says it may rewrite its inputs.");
                }
            }
            catch (Exception exception)
            {
                threw.Add(index);
                verdicts[index] = CatalogVerdict.Failed($"{strategy.Name} threw {exception.GetType().Name}: {exception.Message}");
            }
            finally
            {
                kept++;
            }
        }

        if (kept != columns.Count)
        {
            throw new InvalidOperationException(
                $"{strategy.Name} ran {kept} cases, and its columns hold {columns.Count}.");
        }

        return new StrategyRun(cases, question, verdicts, answers, threw, inputChanges);
    }

    // The domain type a strategy's case was refused by, named in the verdict. A strategy refuses a case
    // only through a declared domain, so the type is present whenever the case reached this check.
    private static string DomainNameOf(CatalogStrategy strategy) =>
        strategy.Domain?.Name
            ?? throw new InvalidOperationException($"{strategy.Name} refused a case without declaring a domain.");

    // Resolves every pending run: a case with a recorded output is judged or failed; with no recorded
    // output and an answer check it is execution-only; with no oracle at all it is differential when every
    // eligible strategy that finished it agrees, execution-only when no other did, and failed for every
    // strategy when the answers disagree, since nothing says which group is right.
    private static void Classify(
        LeetCodeQuestionAttribute question,
        IReadOnlyList<LeetCodeCase> cases,
        IReadOnlyList<CatalogStrategy> strategies,
        IReadOnlyDictionary<string, StrategyRun> runs)
    {
        for (var index = 0; index < cases.Count; index++)
        {
            var testCase = cases[index];
            var recorded = CatalogJudge.RecordedOutputOf(testCase) is not null;

            foreach (var strategy in strategies)
            {
                var run = runs[strategy.Name];

                if (run.Verdicts[index].Kind != CatalogVerdictKind.ExecutionOnly)
                {
                    continue;
                }

                run.Verdicts[index] = recorded
                    ? JudgeOrFail(strategy.Name, question, testCase, run, index)
                    : question.AnswerCheck is not null
                        ? CatalogVerdict.ExecutionOnly()
                        : Differential(strategy, index, strategies, runs);
            }
        }
    }

    // A case with a recorded output: judged when the output or the question's answer check accepts it,
    // failed otherwise.
    private static CatalogVerdict JudgeOrFail(
        string strategyName,
        LeetCodeQuestionAttribute question,
        LeetCodeCase testCase,
        StrategyRun run,
        int index)
    {
        var answer = run.Answers[index]!;
        var wrong = CatalogJudge.WrongAnswer(strategyName, question, testCase, answer);

        return wrong is null ? CatalogVerdict.Judged() : CatalogVerdict.Failed(wrong);
    }

    // A case with no oracle: differential when every eligible strategy that finished it agrees, execution
    // only when no other did, and failed with the groups when they disagree.
    private static CatalogVerdict Differential(
        CatalogStrategy strategy,
        int index,
        IReadOnlyList<CatalogStrategy> strategies,
        IReadOnlyDictionary<string, StrategyRun> runs)
    {
        var subject = runs[strategy.Name];
        var question = subject.Question;
        var groups = new Dictionary<string, List<string>>(StringComparer.Ordinal);

        AddToGroup(groups, CatalogJudge.AgreementTextOf(subject.Answers[index]!, question.AnswerOrder, question.Tolerance), strategy.Name);

        foreach (var other in strategies)
        {
            if (ReferenceEquals(other, strategy) || !other.IsEligibleFor(subject.Cases[index]))
            {
                continue;
            }

            var otherRun = runs[other.Name];

            if (otherRun.Threw.Contains(index))
            {
                continue;
            }

            AddToGroup(groups, CatalogJudge.AgreementTextOf(otherRun.Answers[index]!, question.AnswerOrder, question.Tolerance), other.Name);
        }

        var finished = groups.Values.Sum(names => names.Count);

        if (groups.Count == 1)
        {
            return finished > 1 ? CatalogVerdict.Differential() : CatalogVerdict.ExecutionOnly();
        }

        var detail = string.Join("; ", groups.Values.Select(names => $"[{string.Join(", ", names)}]"));

        return CatalogVerdict.Failed(
            $"{strategy.Name} disagreed with the other eligible strategies on {string.Join(" | ", subject.Cases[index].Inputs)}: {detail}");
    }

    private static void AddToGroup(Dictionary<string, List<string>> groups, string text, string strategyName)
    {
        if (!groups.TryGetValue(text, out var names))
        {
            names = [];
            groups[text] = names;
        }

        names.Add(strategyName);
    }

    // One strategy's run: its verdict per case, the answers it gave, the cases it threw on, and the inputs
    // it changed.
    private sealed class StrategyRun(
        IReadOnlyList<LeetCodeCase> cases,
        LeetCodeQuestionAttribute question,
        CatalogVerdict[] verdicts,
        Dictionary<int, JsonNode?> answers,
        HashSet<int> threw,
        List<string> inputChanges)
    {
        public IReadOnlyList<LeetCodeCase> Cases { get; } = cases;

        public LeetCodeQuestionAttribute Question { get; } = question;

        public CatalogVerdict[] Verdicts { get; } = verdicts;

        public Dictionary<int, JsonNode?> Answers { get; } = answers;

        public HashSet<int> Threw { get; } = threw;

        public List<string> InputChanges { get; } = inputChanges;
    }
}
