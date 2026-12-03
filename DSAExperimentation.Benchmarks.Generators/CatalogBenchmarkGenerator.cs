using System.Collections.Immutable;
using Microsoft.CodeAnalysis;

namespace DSAExperimentation.Benchmarks.Generators;

// Writes one benchmark class per solution enrolled in the catalog harness (ARCHITECTURE 17.13) when the
// benchmarks build, so no problem needs a hand-written class to be timed over the cases the LeetCode
// catalog holds for it. A solution enrolls by carrying LeetCodeQuestionAttribute; each of its strategies,
// the <Operation>By<Strategy> methods of 17.3, becomes an arm that runs over every case per call, and the
// arm the benchmark tier's CatalogComparisons table names is the baseline - never the first declared, so
// reordering two strategies leaves every ratio in place (17.5, 21.5). The class is ordinary C# - its arms
// call the strategy directly, with no delegate or reflection between the loop and the call - so the
// category discoverer, the generic arm checks and --filter treat it like any other benchmark class.
//
// A strategy no arm can call - generic, answering in place, or taking a type LeetCode's notation cannot be
// read into - is reported as an error naming why, rather than left out of its class: an enrolled solution
// whose arm went missing would look measured and not be.

/// <summary>
/// Writes a <c>&lt;Problem&gt;CatalogBenchmarks</c> class for every solution class that carries
/// <c>LeetCodeQuestionAttribute</c>, with one arm per strategy timed over the LeetCode catalog's cases.
/// </summary>
[Generator(LanguageNames.CSharp)]
public sealed class CatalogBenchmarkGenerator : IIncrementalGenerator
{
    private const string QuestionAttribute = "DSAExperimentation.LeetCode.LeetCodeQuestionAttribute";
    private const string BaselineAttribute = "DSAExperimentation.Benchmarks.Catalog.CatalogBaselineAttribute";
    private const string ComparisonReachAttribute = "DSAExperimentation.Benchmarks.Catalog.CatalogComparisonReachAttribute";
    private const string SolutionSuffix = "Solution";

    // The constructor arity of the benchmark tier's two table attributes.
    private const int BaselineArguments = 2;
    private const int ComparisonReachArguments = 2;

    // A comparison of two or more arms needs a baseline stated; one arm is its own.
    private const int ArmsNeedingABaseline = 2;

    private const string EntryNamesNoSolution = "A CatalogBaseline entry names no solution and strategy.";
    private const string EntryNamesNoComparisonReach = "A CatalogComparisonReach entry names no solution and reach.";
    private const string ClassSuffix = "CatalogBenchmarks";
    private const string StrategyInfix = "By";
    private const string NoOverloadBinds = "no overload takes a case's inputs";
    private const string AnswersInPlaceArgument = "AnswersInPlace";
    private const string CallsArgument = "Calls";

    // The attribute a strategy carries when it may leave the inputs it is handed changed.
    private const string RewritesInputAttribute = "DSAExperimentation.LeetCode.RewritesInputAttribute";

    // Where the catalog keeps one file per question, whose signature names the question's declared inputs.
    private const string QuestionFolder = "/Snapshot/Questions/";
    private const string QuestionExtension = ".json";
    private const char WindowsSeparator = '\\';
    private const char Separator = '/';

    private static readonly DiagnosticDescriptor UnboundStrategy = new(
        id: "DSACAT001",
        title: "A strategy of an enrolled solution cannot be a catalog benchmark arm",
        messageFormat: "{0}.{1} cannot be a catalog benchmark arm: {2}",
        category: "CatalogHarness",
        defaultSeverity: DiagnosticSeverity.Error,
        isEnabledByDefault: true);

    private static readonly DiagnosticDescriptor BaselineUnsettled = new(
        id: "DSACAT002",
        title: "A generated catalog comparison's table entry is not settled",
        messageFormat: "{0}",
        category: "CatalogHarness",
        defaultSeverity: DiagnosticSeverity.Error,
        isEnabledByDefault: true);

    /// <summary>Registers the generation, which reruns whenever the compilation changes.</summary>
    /// <param name="context">The compiler's context for this generator.</param>
    public void Initialize(IncrementalGeneratorInitializationContext context)
    {
        var signatures = context.AdditionalTextsProvider
            .Where(static text => IsQuestionFile(text.Path))
            .Select(static (text, cancellation) => QuestionSnapshot.Of(text.Path, text.GetText(cancellation)?.ToString() ?? string.Empty))
            .Collect();
        var classes = context.CompilationProvider.Combine(signatures).Select(static (pair, _) => ClassesFor(pair.Left, pair.Right));

        context.RegisterSourceOutput(classes, static (output, generated) => Emit(output, generated));
    }

    private static bool IsQuestionFile(string path)
    {
        var normalized = path.Replace(WindowsSeparator, Separator);
        return normalized.Contains(QuestionFolder) && normalized.EndsWith(QuestionExtension, StringComparison.Ordinal);
    }

    private static GeneratedClasses ClassesFor(Compilation compilation, ImmutableArray<QuestionSnapshot> signatures)
    {
        if (compilation.GetTypeByMetadataName(QuestionAttribute) is not { } attribute)
        {
            return new GeneratedClasses();
        }

        var solutions = AssembliesThatCanEnroll(compilation, attribute.ContainingAssembly)
            .SelectMany(assembly => TypesIn(assembly.GlobalNamespace))
            .Where(type => IsEnrolled(type, attribute));

        var snapshotBySlug = signatures.ToDictionary(signature => signature.Slug, StringComparer.Ordinal);
        var generation = new Generation(attribute);
        AddBaselines(compilation, generation);
        AddComparisonReaches(compilation, generation);

        foreach (var solution in solutions)
        {
            var snapshot = QuestionSnapshotFor(solution, generation.Attribute, snapshotBySlug);
            AddClassFor(solution, snapshot, generation);
        }

        ReportUnusedTableEntries(generation);

        return generation.Classes;
    }

    // The assembly declaring the attribute, and every referenced assembly that compiles against it, as the
    // solutions project does. LeetCode's conventions declare it, below the solutions that carry it.
    private static IEnumerable<IAssemblySymbol> AssembliesThatCanEnroll(Compilation compilation, IAssemblySymbol declaring) =>
        compilation.SourceModule.ReferencedAssemblySymbols
            .Where(assembly => IsCompiledAgainst(assembly, declaring))
            .Prepend(declaring);

    private static bool IsCompiledAgainst(IAssemblySymbol assembly, IAssemblySymbol declaring) =>
        assembly.Modules.Any(module => module.ReferencedAssemblies.Any(identity => identity.Name == declaring.Identity.Name));

    private static IEnumerable<INamedTypeSymbol> TypesIn(INamespaceSymbol space) =>
        space.GetTypeMembers().Concat(space.GetNamespaceMembers().SelectMany(TypesIn));

    private static bool IsEnrolled(INamedTypeSymbol type, INamedTypeSymbol attribute) =>
        type.GetAttributes().Any(applied => SymbolEqualityComparer.Default.Equals(applied.AttributeClass, attribute));

    // The baseline each solution's generated comparison names at assembly level in CatalogComparisons.cs,
    // which is the benchmark tier's per-comparison decision (17.7). A second entry for one solution leaves
    // its comparison's baseline unsettled.
    private static void AddBaselines(Compilation compilation, Generation generation)
    {
        if (compilation.GetTypeByMetadataName(BaselineAttribute) is not { } attribute)
        {
            return;
        }

        foreach (var applied in compilation.Assembly.GetAttributes()
            .Where(candidate => SymbolEqualityComparer.Default.Equals(candidate.AttributeClass, attribute)))
        {
            var location = LocationInCompilation(applied, compilation);

            if (applied.ConstructorArguments.Length != BaselineArguments)
            {
                generation.Classes.TableErrors.Add((location, EntryNamesNoSolution));
                continue;
            }

            var solution = applied.ConstructorArguments[0].Value as INamedTypeSymbol;
            var strategy = applied.ConstructorArguments[1].Value as string;

            if (solution is null || strategy is null)
            {
                generation.Classes.TableErrors.Add((location, EntryNamesNoSolution));
                continue;
            }

            if (generation.Baselines.ContainsKey(solution))
            {
                generation.Classes.TableErrors.Add((location,
                    $"{solution.Name} states more than one baseline, so its comparison's baseline is not settled."));
                continue;
            }

            generation.Baselines.Add(solution, (strategy, location));
        }
    }

    // The comparison reach each solution's generated class names at assembly level in CatalogComparisons.cs,
    // the benchmark tier's own workload limit, applied after the strategies' own reaches (17.7). A second
    // entry for one solution leaves its comparison's workload unsettled.
    private static void AddComparisonReaches(Compilation compilation, Generation generation)
    {
        if (compilation.GetTypeByMetadataName(ComparisonReachAttribute) is not { } attribute)
        {
            return;
        }

        foreach (var applied in compilation.Assembly.GetAttributes()
            .Where(candidate => SymbolEqualityComparer.Default.Equals(candidate.AttributeClass, attribute)))
        {
            var location = LocationInCompilation(applied, compilation);

            if (applied.ConstructorArguments.Length != ComparisonReachArguments)
            {
                generation.Classes.TableErrors.Add((location, EntryNamesNoComparisonReach));
                continue;
            }

            var solution = applied.ConstructorArguments[0].Value as INamedTypeSymbol;
            var reach = applied.ConstructorArguments[1].Value as INamedTypeSymbol;

            if (solution is null || reach is null)
            {
                generation.Classes.TableErrors.Add((location, EntryNamesNoComparisonReach));
                continue;
            }

            if (generation.ComparisonReaches.ContainsKey(solution))
            {
                generation.Classes.TableErrors.Add((location,
                    $"{solution.Name} states more than one comparison reach, so its comparison's workload is not settled."));
                continue;
            }

            generation.ComparisonReaches.Add(solution, (reach, location));
        }
    }

    // An entry's own location when it is in the compilation being analyzed; null otherwise, since a
    // diagnostic cannot point into a referenced compilation. The solutions are source in the probe's
    // single-assembly layout and metadata in the real build, so neither end is a safe location.
    private static Location? LocationInCompilation(AttributeData applied, Compilation compilation)
    {
        var reference = applied.ApplicationSyntaxReference;

        return reference is not null && compilation.ContainsSyntaxTree(reference.SyntaxTree)
            ? Location.Create(reference.SyntaxTree, reference.Span)
            : null;
    }

    // The snapshot file of the solution's question, by the slug its attribute names; null when the benchmarks
    // build was handed no file for it.
    private static QuestionSnapshot? QuestionSnapshotFor(INamedTypeSymbol solution, INamedTypeSymbol attribute, Dictionary<string, QuestionSnapshot> snapshotBySlug)
    {
        var applied = solution.GetAttributes().First(candidate => SymbolEqualityComparer.Default.Equals(candidate.AttributeClass, attribute));
        var slug = applied.ConstructorArguments.FirstOrDefault().Value as string;
        return slug is not null && snapshotBySlug.TryGetValue(slug, out var snapshot) ? snapshot : null;
    }

    // A design question's class replays its call scripts; any other question's runs its cases' inputs.
    private static void AddClassFor(INamedTypeSymbol solution, QuestionSnapshot? snapshot, Generation generation)
    {
        generation.Visited.Add(solution);
        var comparisonReach = ComparisonReachOf(solution, generation);

        if (snapshot?.Design is { } design)
        {
            AddDesignClassFor(solution, design, generation);
        }
        else
        {
            AddFunctionClassFor(solution, snapshot?.Declared, comparisonReach?.Reach, generation);
        }
    }

    // The reach type the table names for the solution's comparison; null when it names none.
    private static (INamedTypeSymbol Reach, Location? Location)? ComparisonReachOf(INamedTypeSymbol solution, Generation generation) =>
        generation.ComparisonReaches.TryGetValue(solution, out var entry) ? entry : null;

    private static void AddDesignClassFor(INamedTypeSymbol solution, DesignShape design, Generation generation)
    {
        var stated = TypeArgumentOf(solution, generation.Attribute, CallsArgument);
        var arms = new List<ScriptShape>();

        foreach (var overloads in solution.GetMembers().OfType<IMethodSymbol>().Where(IsStrategy).GroupBy(method => method.Name))
        {
            var bound = overloads.Select(factory => ScriptShape.Of(factory, stated, design, RewritesInputOf(factory))).ToList();
            var shapes = bound.Select(candidate => candidate.Shape).OfType<ScriptShape>().ToList();

            if (shapes.Count == 1)
            {
                arms.Add(shapes[0]);
            }
            else
            {
                generation.Classes.Refusals.Add((solution.Name, overloads.Key, ReasonNoFactoryOrSeveral(bound, shapes.Count)));
            }
        }

        var name = NameFor(solution);
        var baseline = BaselineOf(solution, [.. arms.Select(arm => arm.Name)], generation);
        var writer = new CatalogScriptWriter(NotationTypes.Render(solution), name, arms, baseline);
        generation.Classes.Sources.Add((name, writer.Write()));
    }

    // The type a typeof argument of the solution's attribute names, such as its Calls type; null when unset.
    private static INamedTypeSymbol? TypeArgumentOf(INamedTypeSymbol solution, INamedTypeSymbol attribute, string argumentName) =>
        solution.GetAttributes()
            .Where(applied => SymbolEqualityComparer.Default.Equals(applied.AttributeClass, attribute))
            .SelectMany(applied => applied.NamedArguments)
            .Where(argument => argument.Key == argumentName)
            .Select(argument => argument.Value.Value as INamedTypeSymbol)
            .FirstOrDefault(type => type is not null);

    private static string ReasonNoFactoryOrSeveral(List<(ScriptShape? Shape, string? Reason)> bound, int boundCount)
    {
        if (boundCount > 0)
        {
            return $"{boundCount} of its overloads make the question's instance, so which one is the arm is not settled";
        }

        return bound[0].Reason ?? NoOverloadBinds;
    }

    private static void AddFunctionClassFor(INamedTypeSymbol solution, IReadOnlyList<string>? declared, INamedTypeSymbol? comparisonReach, Generation generation)
    {
        var source = IsSet(solution, generation.Attribute, AnswersInPlaceArgument) ? AnswerSource.FirstInput : AnswerSource.ReturnValue;
        var arms = ArmsOf(solution, source, declared, generation.Classes);

        // A strategy that answers in place rewrites its input, so each call needs a copy of its own too.
        var name = NameFor(solution);
        var baseline = BaselineOf(solution, [.. arms.Select(arm => arm.Name)], generation);
        var renderedReach = comparisonReach is null ? null : NotationTypes.Render(comparisonReach);
        var writer = new CatalogBenchmarkWriter(NotationTypes.Render(solution), name, arms, answersInPlace: source == AnswerSource.FirstInput, baseline, renderedReach);
        generation.Classes.Sources.Add((name, writer.Write()));
    }

    // Whether the solution's attribute sets a flag, such as AnswersInPlace: its strategies answer in place.
    private static bool IsSet(INamedTypeSymbol solution, INamedTypeSymbol attribute, string flag) =>
        solution.GetAttributes()
            .Where(applied => SymbolEqualityComparer.Default.Equals(applied.AttributeClass, attribute))
            .SelectMany(applied => applied.NamedArguments)
            .Any(argument => argument.Key == flag && argument.Value.Value is true);

    // One arm per strategy whose overloads settle on one a case can feed; a refusal for each other strategy.
    private static List<StrategyShape> ArmsOf(INamedTypeSymbol solution, AnswerSource source, IReadOnlyList<string>? declared, GeneratedClasses generated)
    {
        var arms = new List<StrategyShape>();

        foreach (var overloads in solution.GetMembers().OfType<IMethodSymbol>().Where(IsStrategy).GroupBy(method => method.Name))
        {
            var bound = BoundOverloadsOf([.. overloads], source, declared);

            if (bound.Count == 1)
            {
                var arm = StrategyShape.Of(bound[0], source, RewritesInputOf(bound[0]));
                arms.Add(arm);
            }
            else
            {
                generated.Refusals.Add((solution.Name, overloads.Key, ReasonNoneOrSeveral(overloads.ToList(), bound.Count, source)));
            }
        }

        return arms;
    }

    // The overloads a case can feed; of several, those LeetCode's signature shapes (17.4).
    private static IReadOnlyList<IMethodSymbol> BoundOverloadsOf(List<IMethodSymbol> overloads, AnswerSource source, IReadOnlyList<string>? declared)
    {
        IReadOnlyList<IMethodSymbol> bound = [.. overloads.Where(method => StrategyShape.ReasonUnbound(method, source) is null)];

        if (bound.Count > 1 && declared is not null)
        {
            return LeetCodeShape.Narrowed(bound, declared);
        }

        return bound;
    }

    private static string ReasonNoneOrSeveral(List<IMethodSymbol> overloads, int boundCount, AnswerSource source)
    {
        if (boundCount > 0)
        {
            return $"{boundCount} of its overloads take a case's inputs, so which one is the arm is not settled";
        }

        return StrategyShape.ReasonUnbound(overloads[0], source) ?? NoOverloadBinds;
    }

    // An entry whose solution generates no comparison names no arm either, so it is refused rather than
    // left in the table unread.
    private static void ReportUnusedTableEntries(Generation generation)
    {
        foreach (var pair in generation.Baselines.Where(pair => !generation.Visited.Contains(pair.Key)))
        {
            generation.Classes.TableErrors.Add((pair.Value.Location,
                $"{pair.Key.Name}'s baseline {pair.Value.Strategy} names no generated comparison."));
        }

        foreach (var pair in generation.ComparisonReaches.Where(pair => !generation.Visited.Contains(pair.Key)))
        {
            generation.Classes.TableErrors.Add((pair.Value.Location,
                $"{pair.Key.Name}'s comparison reach names no generated comparison."));
        }
    }

    private static void Emit(SourceProductionContext output, GeneratedClasses generated)
    {
        foreach (var (name, source) in generated.Sources)
        {
            output.AddSource($"{name}.g.cs", source);
        }

        foreach (var (solution, strategy, reason) in generated.Refusals)
        {
            var refusal = Diagnostic.Create(UnboundStrategy, Location.None, solution, strategy, reason);
            output.ReportDiagnostic(refusal);
        }

        foreach (var (location, message) in generated.TableErrors)
        {
            var unsettled = Diagnostic.Create(BaselineUnsettled, location ?? Location.None, message);
            output.ReportDiagnostic(unsettled);
        }
    }

    // A non-private static method named <Operation>By<Strategy>, as 17.3 names every strategy. A static local
    // function, read from the solutions assembly's metadata, is an internal method named for the strategy
    // around it (<CountByLoop>g__Step|0_0), which no code can name: it is not a strategy of its own.
    private static bool IsStrategy(IMethodSymbol method) =>
        method is { IsStatic: true, MethodKind: MethodKind.Ordinary, DeclaredAccessibility: Accessibility.Public or Accessibility.Internal, CanBeReferencedByName: true }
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

    // Whether the strategy's method carries RewritesInputAttribute, so its calls need inputs of their own.
    private static InputRewrite RewritesInputOf(IMethodSymbol method)
    {
        var stated = method.GetAttributes().Any(applied => applied.AttributeClass?.ToDisplayString() == RewritesInputAttribute);

        return stated ? InputRewrite.Allowed : InputRewrite.Kept;
    }

    // The arm the comparison reports its other arms against: the table's entry, which must name one of the
    // arms, or, for a one-arm comparison, that arm. A comparison of two or more arms with no entry is not
    // settled.
    private static string? BaselineOf(INamedTypeSymbol solution, IReadOnlyList<string> armNames, Generation generation)
    {
        if (generation.Baselines.TryGetValue(solution, out var entry))
        {
            if (!armNames.Contains(entry.Strategy, StringComparer.Ordinal))
            {
                generation.Classes.TableErrors.Add((entry.Location,
                    $"{solution.Name}'s baseline {entry.Strategy} names no arm of its comparison."));
                return null;
            }

            return entry.Strategy;
        }

        if (armNames.Count >= ArmsNeedingABaseline)
        {
            generation.Classes.TableErrors.Add((null,
                $"{solution.Name}'s comparison of {armNames.Count} arms states no baseline in CatalogComparisons.cs."));
            return null;
        }

        return armNames.FirstOrDefault();
    }

    // One run's state: the attribute that enrolls a solution, the table it reads, the solutions that made a
    // class, and the classes and errors it yields.
    private sealed record Generation
    {
        public INamedTypeSymbol Attribute { get; }

        public Dictionary<INamedTypeSymbol, (string Strategy, Location? Location)> Baselines { get; } = new(SymbolEqualityComparer.Default);

        public Dictionary<INamedTypeSymbol, (INamedTypeSymbol Reach, Location? Location)> ComparisonReaches { get; } = new(SymbolEqualityComparer.Default);

        public HashSet<INamedTypeSymbol> Visited { get; } = new(SymbolEqualityComparer.Default);

        public GeneratedClasses Classes { get; } = new();

        public Generation(INamedTypeSymbol attribute) => Attribute = attribute;
    }

    // What one compilation yields: a source per enrolled solution, every strategy no arm can call, and every
    // comparison whose table entry is unsettled.
    private sealed record GeneratedClasses
    {
        public List<(string Name, string Source)> Sources { get; } = [];

        public List<(string Solution, string Strategy, string Reason)> Refusals { get; } = [];

        public List<(Location? Location, string Message)> TableErrors { get; } = [];
    }

    private static string NameFor(INamedTypeSymbol solution)
    {
        if (!solution.Name.EndsWith(SolutionSuffix, StringComparison.Ordinal))
        {
            return solution.Name + ClassSuffix;
        }

        return solution.Name.Substring(0, solution.Name.Length - SolutionSuffix.Length) + ClassSuffix;
    }
}
