using System.Collections.Concurrent;
using System.Reflection;
using System.Text.Json.Nodes;
using DSAExperimentation.LeetCode.Catalog;
using DSAExperimentation.LeetCode.Catalog.Bounds;

namespace DSAExperimentation.LeetCode.Harness;

// The catalog's cases for one enrolled solution, read into the parameter types of one of its strategies
// and laid out by column: Column<TValue>(k) holds every case's k-th input as a TValue[]. A generated arm
// then indexes plain arrays and calls its strategy directly, and every conversion out of LeetCode's
// notation is paid here, in [GlobalSetup], never in the timed loop. A case the question's promise rules
// out is dropped (LeetCodeQuestionAttribute.Promise), and so is one a strategy's declared domain refuses
// (applicability), so each case left has the one answer the catalog records for it, or none recorded at
// all. A case beyond a strategy's own reach is dropped from that strategy's own run (ForStrategy), and a
// case outside any compared strategy's domain or reach is dropped from a comparison every strategy takes
// part in (For), so every compared arm still answers the same cases; a comparison may additionally keep
// a workload limit of its own, which lives in the benchmark tier (ForComparison, ARCHITECTURE 17.7). The
// columns are indexed by parameter, then by case.
internal sealed class CatalogColumns(IReadOnlyList<LeetCodeCase> cases, object?[][] columns)
{
    // The method a promise type states its promise with, as TwoSumPromise.IsKeptBy does.
    private const string PromiseMethod = "IsKeptBy";

    // The method a domain type states its domain with, as RectangleOverlapDomain.IsInDomain does.
    private const string DomainMethod = "IsInDomain";

    // The method a reach type states its reach with, as EliminationGameReach.IsWithin does.
    private const string ReachMethod = "IsWithin";

    // The cases in column order, so a harness's k-th answer is the answer to Cases[k].
    public IReadOnlyList<LeetCodeCase> Cases { get; } = cases;

    public int Count => Cases.Count;

    // The comparison a generated arm runs: the promise's cases inside every strategy's declared domain
    // and within its reach, each read over its own strategy's inputs, so every compared arm still answers
    // the same cases. A strategy with no domain or reach keeps every case the promise keeps.
    public static CatalogColumns For(Type solution, params Type[] parameterTypes) =>
        ForWithin(solution, (null, null, null), CatalogStrategy.Of(solution), parameterTypes);

    // The same comparison with the benchmark tier's own workload limit (CatalogComparisonReachAttribute),
    // applied after the strategies' own domains and reaches: a measurement decision, so it stays in that
    // tier.
    public static CatalogColumns ForComparison(Type solution, Type comparisonReach, params Type[] parameterTypes) =>
        ForWithin(solution, (comparisonReach, null, null), CatalogStrategy.Of(solution), parameterTypes);

    // One strategy's own correctness run: the promise, the strategy's declared domain and its own reach
    // alone, which is why no other strategy is passed. Adding a slower, reach-limited or restricted
    // strategy to the solution never changes this list.
    public static CatalogColumns ForStrategy(Type solution, Type? domain, Type? reach, params Type[] parameterTypes) =>
        ForWithin(solution, (null, domain, reach), [], parameterTypes);

    // Whether the question's promise keeps one case, read over one strategy's parameter types: one of the
    // three eligibility facts a verdict reports on its own (CatalogVerification).
    internal static bool IsPromiseKept(LeetCodeQuestionAttribute question, Type[] parameterTypes, LeetCodeCase testCase)
    {
        var arguments = ArgumentsOf(testCase, parameterTypes);

        return KeepsDeclaredBounds(question, testCase)
            && IsTrueOf(question.Promise, PromiseMethod, parameterTypes, arguments);
    }

    // The question's own statement's bounds are a promise like a declared type's: a dataset case that
    // breaks one tests an input LeetCode never poses, so the harness asks them everywhere it asks a
    // promise. Parsed once per question and cached, because every case of every strategy asks.
    private static readonly ConcurrentDictionary<string, IReadOnlyList<LeetCodeBound>> BoundsByQuestion =
        new(StringComparer.Ordinal);

    private static bool KeepsDeclaredBounds(LeetCodeQuestionAttribute question, LeetCodeCase testCase)
    {
        var catalogQuestion = LeetCodeCatalog.Question(question.TitleSlug);
        var bounds = BoundsByQuestion.GetOrAdd(
            question.TitleSlug,
            _ => LeetCodeBounds.Of(catalogQuestion.Constraints));

        return bounds.All(bound => bound.Check(testCase, catalogQuestion.Signature.Parameters) != LeetCodeBoundCheck.Violated);
    }

    // Whether a reach type's IsWithin holds for one case's inputs, read into a strategy's parameter types,
    // as CatalogStrategy asks for the reach its strategy carries.
    public static bool IsWithin(Type reach, Type[] parameterTypes, LeetCodeCase testCase)
    {
        var arguments = ArgumentsOf(testCase, parameterTypes);

        return IsTrueOf(reach, ReachMethod, parameterTypes, arguments);
    }

    // Whether a domain type's IsInDomain holds for one case's inputs, read into a strategy's parameter
    // types, as CatalogStrategy asks for the domain its strategy declares.
    public static bool IsInDomain(Type domain, Type[] parameterTypes, LeetCodeCase testCase)
    {
        var arguments = ArgumentsOf(testCase, parameterTypes);

        return IsTrueOf(domain, DomainMethod, parameterTypes, arguments);
    }

    // A design question's cases as two columns: each script's calls - the class's name, then the names of
    // LeetCode's methods - and each call's arguments as LeetCode lists them, which CatalogScripts and
    // CatalogCalls read into the types of the methods that answer them.
    public static CatalogColumns ForScripts(Type solution)
    {
        var cases = LeetCodeCatalog.Cases(QuestionOf(solution).TitleSlug);
        object?[] calls = [.. cases.Select(testCase => NotationReader.Read(testCase.Inputs[0], typeof(string[])))];
        object?[] arguments = [.. cases.Select(testCase => JsonNode.Parse(testCase.Inputs[1]))];

        return new CatalogColumns(cases, [calls, arguments]);
    }

    public static LeetCodeQuestionAttribute QuestionOf(Type solution) =>
        solution.GetCustomAttribute<LeetCodeQuestionAttribute>()
            ?? throw new InvalidOperationException($"{solution.Name} names no LeetCode question, so the catalog holds no cases for it.");

    // Every case's value for one parameter, as the type the strategy takes it as.
    public TValue[] Column<TValue>(int parameter) => [.. columns[parameter].Cast<TValue>()];

    // One case's value for one parameter, for a caller that holds the parameter's type only as a Type.
    public object? ValueAt(int parameter, int caseIndex) => columns[parameter][caseIndex];

    // The cases a build keeps: one strategy's own domain and reach, and the comparison's own workload
    // limit when it states one, each statement applied only when it is named.
    private static CatalogColumns ForWithin(
        Type solution,
        (Type? ComparisonReach, Type? Domain, Type? Reach) statements,
        IReadOnlyList<CatalogStrategy> strategies,
        Type[] parameterTypes)
    {
        var question = QuestionOf(solution);
        var kept = LeetCodeCatalog.Cases(question.TitleSlug)
            .Select(testCase => (Case: testCase, Arguments: ArgumentsOf(testCase, parameterTypes)))
            .Where(row => IsKept(question, row.Case, parameterTypes, row.Arguments, statements.ComparisonReach))
            .Where(row => IsTrueOf(statements.Domain, DomainMethod, parameterTypes, row.Arguments))
            .Where(row => IsTrueOf(statements.Reach, ReachMethod, parameterTypes, row.Arguments))
            .Where(row => strategies.All(strategy => strategy.IsInDomain(row.Case) && strategy.IsWithinReach(row.Case)))
            .ToList();
        var byParameter = parameterTypes
            .Select((_, parameter) => kept.Select(row => row.Arguments[parameter]).ToArray())
            .ToArray();

        return new CatalogColumns([.. kept.Select(row => row.Case)], byParameter);
    }

    // One argument per input; or, for a case with more inputs than parameters, a tuple or record parameter of
    // several values over as many consecutive inputs, when the widths add up to the inputs exactly.
    private static object?[] ArgumentsOf(LeetCodeCase testCase, Type[] parameterTypes)
    {
        if (testCase.Inputs.Count == parameterTypes.Length)
        {
            return [.. testCase.Inputs.Zip(parameterTypes, NotationReader.Read)];
        }

        var widths = parameterTypes.Select(NotationReader.WidthOf).ToArray();

        if (widths.Sum() != testCase.Inputs.Count)
        {
            throw new InvalidOperationException(
                $"A case lists {testCase.Inputs.Count} inputs, and the strategy takes {parameterTypes.Length}.");
        }

        return SpreadArgumentsOf(testCase.Inputs, parameterTypes, widths);
    }

    private static object?[] SpreadArgumentsOf(IReadOnlyList<string> inputs, Type[] parameterTypes, int[] widths)
    {
        var arguments = new object?[parameterTypes.Length];
        var next = 0;

        for (var parameter = 0; parameter < parameterTypes.Length; parameter++)
        {
            var texts = inputs.Skip(next).Take(widths[parameter]).ToList();
            arguments[parameter] = ArgumentOf(texts, parameterTypes[parameter]);
            next += widths[parameter];
        }

        return arguments;
    }

    // One input read into its parameter, or several built into the tuple or record they stand for.
    private static object? ArgumentOf(List<string> texts, Type type)
    {
        if (texts.Count == 1)
        {
            return NotationReader.Read(texts[0], type);
        }

        return NotationReader.ReadSpread(texts, type);
    }

    private static bool IsKept(
        LeetCodeQuestionAttribute question, LeetCodeCase testCase, Type[] parameterTypes, object?[] arguments, Type? reach) =>
        KeepsDeclaredBounds(question, testCase)
            && IsTrueOf(question.Promise, PromiseMethod, parameterTypes, arguments)
            && IsTrueOf(reach, ReachMethod, parameterTypes, arguments);

    // Whether a statement type's predicate over the strategy's inputs holds for one case: a promise's
    // IsKeptBy, a domain's IsInDomain or a reach's IsWithin. True when the question states none.
    private static bool IsTrueOf(Type? statement, string predicate, Type[] parameterTypes, object?[] arguments)
    {
        if (statement is null)
        {
            return true;
        }

        var method = statement.GetMethod(predicate, BindingFlags.Public | BindingFlags.Static, parameterTypes)
            ?? throw new InvalidOperationException($"{statement.Name} has no {predicate} taking the strategy's inputs.");

        return method.Invoke(null, BindingFlags.DoNotWrapExceptions, binder: null, arguments, culture: null) is true;
    }
}
