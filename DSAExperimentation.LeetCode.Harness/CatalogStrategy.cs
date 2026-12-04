using System.Reflection;
using System.Runtime.CompilerServices;
using System.Text.Json.Nodes;
using DSAExperimentation.LeetCode.Catalog;
using DSAExperimentation.LeetCode.Catalog.Questions;

namespace DSAExperimentation.LeetCode.Harness;

// One strategy of an enrolled solution as the catalog harness runs it outside a benchmark. It is found by
// the rules CatalogBenchmarkGenerator applies at build time - a non-private static <Operation>By<Strategy>
// method (ARCHITECTURE 17.3) with exactly one overload a case can feed - and called by reflection on one
// case at a time, its answer written in LeetCode's notation. A solution the generator would refuse is
// refused here too, by name, so the two never disagree about which strategies an enrolled solution has.
// A design question's strategy is a factory taking the constructor's inputs, and answers a case by
// replaying its call script on the object it makes (CatalogCalls).
internal sealed class CatalogStrategy
{
    private const string StrategyInfix = "By";

    // The harness compiles against LeetCode's conventions, never against the solutions it runs, so it
    // loads their assembly by name. Every harness that runs one references the solutions project.
    private const string SolutionsAssemblyName = "DSAExperimentation.LeetCode.Solutions";

    private const BindingFlags DeclaredStatics =
        BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Static | BindingFlags.DeclaredOnly;

    private readonly MethodInfo _method;
    private readonly bool _answersInPlace;
    private readonly bool _rewritesInput;
    private readonly Type[] _inputTypes;

    // The question this strategy answers, for its promise and answer check; null when the solution names
    // none, which the catalog harness never runs.
    private readonly LeetCodeQuestionAttribute? _question;

    // The domain this strategy declares, from LeetCodeDomainAttribute on the bound overload; null when it
    // supports the question's whole input space.
    private readonly Type? _domain;

    // The reach this strategy carries, from LeetCodeReachAttribute on the bound overload; null when it
    // finishes every case the catalog holds.
    private readonly Type? _reach;

    // For a design question, the methods answering its calls on the object this strategy makes; null for a
    // function question.
    private readonly CatalogCalls? _calls;

    // Whether a run snapshots each input as the call is handed it, to compare it with a later reading.
    private enum InputWatchMode
    {
        Ignore,
        Watch,
    }

    public Type Solution { get; }

    public string Name => _method.Name;

    // The strategy's own method, for an analysis that walks its IL: the learning project's derived
    // index reads a strategy's library reach from the same method the harness calls (P1.2).
    internal MethodInfo Method => _method;

    // The domain this strategy declares, as LeetCodeDomainAttribute names it; null when it states none.
    public Type? Domain => _domain;

    // The reach this strategy carries, as LeetCodeReachAttribute names it; null when it states none.
    public Type? Reach => _reach;

    // The question the solution answers, or null when it names none.
    internal LeetCodeQuestionAttribute? Question => _question;

    // Whether this is a design question's strategy: it makes an object and a case replays its calls. The
    // question's Calls names only the calls the object does not answer itself, so the bound calls, not
    // that member, tell a design strategy from a function one.
    internal bool IsDesign => _calls is not null;

    // The parameters the catalog binds this strategy's inputs to, in order.
    internal IReadOnlyList<Type> InputTypes => _inputTypes;

    // Whether the question's promise keeps this case for this strategy, read over the strategy's inputs.
    // A design question's case is a call script, not the constructor's inputs, so its promise is never
    // read here; none of the catalog's design questions states one.
    public bool IsPromiseKept(LeetCodeCase testCase) =>
        _calls is not null || _question is null || CatalogColumns.IsPromiseKept(_question, _inputTypes, testCase);

    // Whether this strategy runs the case at all: the promise keeps it, the case is inside the strategy's
    // declared domain and it is within the strategy's own reach (ARCHITECTURE 21.5). Eligibility is read
    // in that order - promise, then domain, then reach - so a case the domain refuses is not applicable
    // even where the reach would also leave it out. An ineligible case is never judged, executed or
    // compared.
    public bool IsEligibleFor(LeetCodeCase testCase) => IsPromiseKept(testCase) && IsInDomain(testCase) && IsWithinReach(testCase);

    // The solutions project: every solution class, enrolled or not.
    public static Assembly SolutionsAssembly { get; } = Assembly.Load(SolutionsAssemblyName);

    // Whether the strategy may leave the inputs it is handed changed: its method states RewritesInputAttribute,
    // or its question answers in place, where the rewritten first input is the answer.
    public bool MayRewriteInputs => _rewritesInput || _answersInPlace;

    private CatalogStrategy(Type solution, MethodInfo method, LeetCodeQuestionAttribute? question, CatalogCalls? calls)
    {
        Solution = solution;
        _method = method;
        _question = question;
        _answersInPlace = question?.AnswersInPlace ?? false;
        _rewritesInput = method.GetCustomAttribute<RewritesInputAttribute>() is not null;
        _inputTypes = [.. method.GetParameters().Where(parameter => !parameter.IsOut).Select(parameter => parameter.ParameterType)];
        _domain = DomainOf(method);
        _reach = ReachOf(solution, method);
        _calls = calls;
    }

    // Every solution class in the solutions project that names its LeetCode question, by full name.
    public static IReadOnlyList<Type> EnrolledSolutions() =>
        [.. SolutionsAssembly.GetTypes()
            .Where(type => type.IsDefined(typeof(LeetCodeQuestionAttribute)))
            .OrderBy(type => type.FullName, StringComparer.Ordinal)];

    // The solution's strategies in declaration order, each the one overload of its name a case can feed, or
    // for a design question the one that makes its object.
    public static IReadOnlyList<CatalogStrategy> Of(Type solution)
    {
        var question = solution.GetCustomAttribute<LeetCodeQuestionAttribute>();
        var design = DesignSignatureOf(question);

        return [.. solution.GetMethods(DeclaredStatics)
            .Where(IsStrategy)
            .OrderBy(method => method.MetadataToken)
            .GroupBy(method => method.Name)
            .Select(overloads => StrategyOf(solution, [.. overloads], question, design))];
    }

    // The signature of the solution's question when it is a design question; null for a function question or
    // a solution that names none.
    private static LeetCodeSignature? DesignSignatureOf(LeetCodeQuestionAttribute? question)
    {
        if (question is null)
        {
            return null;
        }

        var signature = LeetCodeCatalog.Question(question.TitleSlug).Signature;

        if (!signature.IsDesign)
        {
            return null;
        }

        return signature;
    }

    private static CatalogStrategy StrategyOf(Type solution, List<MethodInfo> overloads, LeetCodeQuestionAttribute? question, LeetCodeSignature? design)
    {
        if (question is null || design is null)
        {
            return new CatalogStrategy(solution, TheBoundOverload(solution, overloads, question), question, calls: null);
        }

        var factory = TheFactory(solution, overloads, design);
        var calls = CatalogCallBinder.Bind(factory, question.Calls, design.Methods);

        return new CatalogStrategy(solution, factory, question, calls);
    }

    // The one overload a case can feed; of several, the one LeetCode's signature shapes (LeetCodeShape).
    private static MethodInfo TheBoundOverload(Type solution, List<MethodInfo> overloads, LeetCodeQuestionAttribute? question)
    {
        IReadOnlyList<MethodInfo> bound = [.. overloads.Where(method => IsBindable(method, question))];

        if (bound.Count > 1 && question is not null)
        {
            var declared = LeetCodeCatalog.Question(question.TitleSlug).Signature.Parameters.Select(parameter => parameter.Type).ToList();
            bound = LeetCodeShape.Narrowed(bound, declared);
        }

        if (bound.Count != 1)
        {
            throw new InvalidOperationException(
                $"{solution.Name}.{overloads[0].Name} has {bound.Count} overloads a case can feed, and a catalog arm needs exactly one.");
        }

        return bound[0];
    }

    // The generator's rule, over run-time types: not generic, an answer to store by value - or, for a
    // question answered in place, no return value and a first input to answer with - and every input one
    // LeetCode's notation can be read into.
    private static bool IsBindable(MethodInfo method, LeetCodeQuestionAttribute? question)
    {
        var parameters = method.GetParameters();
        var isAnsweredInPlace = question?.AnswersInPlace ?? false;
        var answers = isAnsweredInPlace ? IsInPlaceAnswer(method, parameters) : !HasNoAnswerToStore(method.ReturnType);

        if (method.IsGenericMethodDefinition || !answers)
        {
            return false;
        }

        return parameters.All(parameter => parameter.IsOut || IsReadableInput(parameter.ParameterType));
    }

    // Returns nothing - or, as a Try method does, whether it succeeded, which LeetCode's judge never reads - and
    // leaves its answer in a first parameter that a case fills.
    private static bool IsInPlaceAnswer(MethodInfo method, ParameterInfo[] parameters) =>
        IsUnreadByTheJudge(method.ReturnType) && parameters is [{ IsOut: false }, ..];

    private static bool IsUnreadByTheJudge(Type returnType) => returnType == typeof(void) || returnType == typeof(bool);

    // The one overload that makes a design question's object: taking the constructor's inputs, each of them
    // readable, and returning the object its calls are made on.
    private static MethodInfo TheFactory(Type solution, List<MethodInfo> overloads, LeetCodeSignature design)
    {
        var bound = overloads.Where(method => IsFactory(method, design.ScriptedConstructorParameters.Count)).ToList();

        if (bound.Count != 1)
        {
            throw new InvalidOperationException(
                $"{solution.Name}.{overloads[0].Name} has {bound.Count} overloads that make the question's object from its constructor's inputs, and a catalog arm needs exactly one.");
        }

        return bound[0];
    }

    private static bool IsFactory(MethodInfo method, int constructorInputs)
    {
        var parameters = method.GetParameters();
        var makesNoInstanceFromTheInputs =
            method.IsGenericMethodDefinition || HasNoAnswerToStore(method.ReturnType) || parameters.Length != constructorInputs;

        if (makesNoInstanceFromTheInputs)
        {
            return false;
        }

        return parameters.All(parameter => IsReadableInput(parameter.ParameterType));
    }

    // The domain LeetCodeDomainAttribute names on the bound overload; null when it states none. A second
    // domain on one strategy is refused at compile time by the attribute's AllowMultiple = false.
    private static Type? DomainOf(MethodInfo method) =>
        method.GetCustomAttribute<LeetCodeDomainAttribute>()?.Domain;

    // The reach LeetCodeReachAttribute names on the bound overload; null when it states none. A second on
    // the same strategy is refused by name, since a strategy has one budget.
    private static Type? ReachOf(Type solution, MethodInfo method)
    {
        var reaches = method.GetCustomAttributes<LeetCodeReachAttribute>().ToList();

        if (reaches.Count > 1)
        {
            throw new InvalidOperationException(
                $"{solution.Name}.{method.Name} carries {reaches.Count} reaches, and a strategy has at most one.");
        }

        return reaches.Count == 1 ? reaches[0].Reach : null;
    }

    // Whether the catalog's case is within this strategy's own reach, the reach evaluated over this
    // strategy's inputs; true when it states none.
    public bool IsWithinReach(LeetCodeCase testCase) => _reach is null || CatalogColumns.IsWithin(_reach, _inputTypes, testCase);

    // Whether this strategy's declared domain holds for the catalog's case, the domain evaluated over the
    // strategy's inputs; true when it states none. The domain is an applicability limit (ARCHITECTURE
    // 21.5), apart from the promise and the reach: a case it refuses is not applicable.
    public bool IsInDomain(LeetCodeCase testCase) => _domain is null || CatalogColumns.IsInDomain(_domain, _inputTypes, testCase);

    // The catalog's cases read into this strategy's parameter types, fresh on every call, so a strategy
    // that rewrites its input rewrites only its own copy; a design question's, as its call scripts. A
    // strategy's own run applies only the domain and the reach it carries, never another strategy's.
    public CatalogColumns Columns()
    {
        if (_calls is not null)
        {
            return CatalogColumns.ForScripts(Solution);
        }

        return CatalogColumns.ForStrategy(Solution, _domain, _reach, _inputTypes);
    }

    // The answer to the case at caseIndex of columns: the return value, or for a Try strategy the outputs
    // it found, LeetCode's [] when it found none; for a design question, the script's answer.
    public JsonNode AnswerTo(CatalogColumns columns, int caseIndex) =>
        Run(columns, caseIndex, InputWatchMode.Ignore).Answer;

    // The answer, and every input the call was handed that the strategy left changed, by name. A strategy
    // its question or its own statement allows to rewrite is not watched, since it is allowed the change.
    public (JsonNode Answer, IReadOnlyList<string> ChangedInputs) AnswerToAndInputChanges(CatalogColumns columns, int caseIndex)
    {
        if (MayRewriteInputs)
        {
            return (Run(columns, caseIndex, InputWatchMode.Ignore).Answer, []);
        }

        return Run(columns, caseIndex, InputWatchMode.Watch);
    }

    // Every input the call leaves changed, whatever the question or the strategy says; empty when none is.
    // The migration's probe reads this to measure which strategies rewrite, before any of them is declared.
    public IReadOnlyList<string> InputChangesOf(CatalogColumns columns, int caseIndex) =>
        Run(columns, caseIndex, InputWatchMode.Watch).ChangedInputs;

    // A static local function compiles to an internal method of the class, named for the method around it
    // (<CountByLoop>g__Step|0_0), so it carries that method's By. The generator meets the same method in the
    // solutions assembly's metadata and leaves it out too.
    private static bool IsStrategy(MethodInfo method) =>
        (method.IsPublic || method.IsAssembly)
            && !method.IsSpecialName
            && !method.IsDefined(typeof(CompilerGeneratedAttribute))
            && IsStrategyNamed(method.Name);

    // A `By` after the first character, starting a new word.
    private static bool IsStrategyNamed(string name)
    {
        for (var index = name.IndexOf(StrategyInfix, StringComparison.Ordinal);
            index > 0;
            index = name.IndexOf(StrategyInfix, index + 1, StringComparison.Ordinal))
        {
            var start = index + StrategyInfix.Length;

            if (start < name.Length && char.IsUpper(name[start]))
            {
                return true;
            }
        }

        return false;
    }

    private (JsonNode Answer, IReadOnlyList<string> ChangedInputs) Run(CatalogColumns columns, int caseIndex, InputWatchMode watch) =>
        _calls is { } calls ? ScriptRun(calls, columns, caseIndex, watch) : FunctionRun(columns, caseIndex, watch);

    // A function strategy's case: every input parameter is read before the call, and read again after it.
    private (JsonNode Answer, IReadOnlyList<string> ChangedInputs) FunctionRun(CatalogColumns columns, int caseIndex, InputWatchMode watch)
    {
        var parameters = _method.GetParameters();
        var arguments = ArgumentsFor(parameters, columns, caseIndex);
        var inputs = InputsOf(parameters, arguments);
        CatalogInputSnapshot[] before = [];

        if (watch == InputWatchMode.Watch)
        {
            before = InputSnapshotsOf(inputs);
        }

        var returned = _method.Invoke(null, BindingFlags.DoNotWrapExceptions, binder: null, arguments, culture: null);
        var changes = ChangesOf(inputs, before);
        var outputs = parameters.Where(parameter => parameter.IsOut).Select(parameter => arguments[parameter.Position]).ToList();

        if (_answersInPlace)
        {
            return (AnswerNotation.Of(arguments[0]), changes);
        }

        return (NotationOf(returned, outputs), changes);
    }

    // A design strategy's case: its script is replayed, and each argument is read before the call that takes
    // it and then once more after the whole script, so a later call that rewrites an earlier argument shows.
    private static (JsonNode Answer, IReadOnlyList<string> ChangedInputs) ScriptRun(CatalogCalls calls, CatalogColumns columns, int caseIndex, InputWatchMode watch)
    {
        if (columns.ValueAt(0, caseIndex) is not string[] script || columns.ValueAt(1, caseIndex) is not JsonArray arguments)
        {
            throw new InvalidOperationException($"Case {caseIndex} holds no call script.");
        }

        if (watch == InputWatchMode.Ignore)
        {
            return (calls.AnswerTo(script, arguments), []);
        }

        var (answers, inputs) = calls.AnswerToWithInputs(script, arguments);

        return (answers, ChangedInputsOf(inputs));
    }

    // The inputs whose reading differs from the snapshot taken when the call was handed them.
    private static IReadOnlyList<string> ChangedInputsOf(IReadOnlyList<(string Name, object? Value, CatalogInputSnapshot Before)> inputs) =>
        [.. inputs.Where(input => CatalogInputSnapshot.IsDifferentFrom(input.Before, input.Value)).Select(input => input.Name)];

    // Each input parameter, by name, with the value the case read into it.
    private static List<(string Name, object? Value)> InputsOf(ParameterInfo[] parameters, object?[] arguments) =>
        [.. parameters.Where(parameter => !parameter.IsOut).Select(parameter => (parameter.Name ?? $"argument {parameter.Position}", arguments[parameter.Position]))];

    private static CatalogInputSnapshot[] InputSnapshotsOf(IReadOnlyList<(string Name, object? Value)> inputs) =>
        [.. inputs.Select(input => CatalogInputSnapshot.Of(input.Value))];

    // The inputs whose reading differs from what it was before the call. A watched run snapshots every
    // input, so a change is one whose second reading differs; with no input watched, none is reported.
    private static IReadOnlyList<string> ChangesOf(IReadOnlyList<(string Name, object? Value)> inputs, IReadOnlyList<CatalogInputSnapshot> before)
    {
        if (before.Count == 0)
        {
            return [];
        }

        return [.. inputs.Select((input, index) => (input.Name, Changed: CatalogInputSnapshot.IsDifferentFrom(before[index], input.Value)))
            .Where(row => row.Changed)
            .Select(row => row.Name)];
    }

    // A case's inputs at the positions of the parameters they fill; each out parameter's slot stays empty
    // for the strategy to write.
    private static object?[] ArgumentsFor(ParameterInfo[] parameters, CatalogColumns columns, int caseIndex)
    {
        var arguments = new object?[parameters.Length];
        var input = 0;

        foreach (var parameter in parameters.Where(parameter => !parameter.IsOut))
        {
            arguments[parameter.Position] = columns.ValueAt(input++, caseIndex);
        }

        return arguments;
    }

    private static JsonNode NotationOf(object? returned, List<object?> outputs)
    {
        if (outputs.Count == 0)
        {
            return AnswerNotation.Of(returned);
        }

        if (returned is not true)
        {
            return AnswerNotation.NoneFound();
        }

        return AnswerNotation.OfFound(outputs);
    }

    // A void method answers by mutating its input, and a ref return or a ref struct cannot sit in an array.
    private static bool HasNoAnswerToStore(Type returnType) =>
        returnType == typeof(void) || returnType.IsByRef || returnType.IsByRefLike;

    private static bool IsReadableInput(Type parameterType) => !parameterType.IsByRef && NotationReader.CanRead(parameterType);
}
