using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using Microsoft.CodeAnalysis.Operations;

namespace DSAExperimentation.Benchmarks.Generators;

// What an arm's timed region includes, read from what its body calls (ARCHITECTURE 17.7, 21.5). The rule,
// per the work item: an arm calling a LeetCode-shaped strategy overload with the question's raw inputs
// includes preparation (the strategy builds its own structures inside the call); one calling an overload or
// an algorithm with structures [GlobalSetup] built includes execution and output only; one calling a
// factory and then replaying calls on its object includes the object's construction too. Nothing is read
// from a declaration's name - only from the assemblies, parameter types and what the arm's syntax passes.
//
// A call the classifier cannot settle - a delegate whose target it cannot see, a method of another type, an
// argument it cannot trace - leaves the arm unplaced, so the arm must state [BenchmarkScope] itself. A wrong
// guess is worse than a stated one.
internal static class BenchmarkScopeClassifier
{
    // Repository assemblies are named for the project that builds them; the platform and BenchmarkDotNet are
    // not. Only code these name is what a benchmark times - a call into the platform can neither prepare a
    // repository structure nor replay one.
    private const string RepositoryAssemblyPrefix = "DSAExperimentation.";

    // The tier whose methods are strategies (ARCHITECTURE 17.3): a call there with the question's raw inputs
    // is the one the preparation rule is about. A library algorithm over raw inputs is execution and output,
    // since the working storage it allocates is part of running it, not a structure a later call reuses.
    private const string SolutionsAssembly = "DSAExperimentation.LeetCode.Solutions";

    // A bound that keeps a pathological call graph from stalling the build.
    private const int MostTracedMethods = 256;

    // The scope of one arm, or null when its calls do not settle it. The rules that place an arm all include
    // execution and output, so only preparation can vary between them; validation is never timed.
    public static ClassifiedScope? Of(IMethodSymbol arm, Compilation compilation)
    {
        var declaration = arm.DeclaringSyntaxReferences.FirstOrDefault()?.GetSyntax();

        if (declaration is not { } syntax || BodyOf(syntax) is not { } body)
        {
            return null;
        }

        var walk = new Walk(compilation, arm.ContainingType);

        // BenchmarkDotNet binds an arm's own parameters - [Arguments], an [ArgumentsSource] workload - before
        // the timed call, so what they hold was built outside it.
        walk.Trace(body, syntax.SyntaxTree, Parameters.Supplied(arm.Parameters.Length));

        if (walk.Unsettled || !walk.Placed)
        {
            return null;
        }

        return walk.Scope | ClassifiedScope.Execution | ClassifiedScope.Output;
    }

    // The node to read an invocation's calls from: a method's or local function's body, or its expression body.
    private static SyntaxNode? BodyOf(SyntaxNode? declaration) => declaration switch
    {
        MethodDeclarationSyntax method => (SyntaxNode?)method.Body ?? method.ExpressionBody?.Expression,
        LocalFunctionStatementSyntax function => function.Body ?? (SyntaxNode?)function.ExpressionBody?.Expression,
        AccessorDeclarationSyntax accessor => accessor.Body ?? (SyntaxNode?)accessor.ExpressionBody?.Expression,
        BasePropertyDeclarationSyntax property => property.AccessorList?.Accessors
            .FirstOrDefault(accessor => accessor.IsKind(Microsoft.CodeAnalysis.CSharp.SyntaxKind.GetAccessorDeclaration))?
            .ExpressionBody?.Expression,
        _ => null,
    };

    // How a value the timed call receives came to be: built inside the timed region (its construction is
    // timed with the call), held from [GlobalSetup] (built before the timer started), or neither settled.
    internal enum Held
    {
        Unknown,
        InTimedRegion,
        FromSetup,
    }

    // A parameter's provenance, keyed by ordinal: what the caller passed for each position.
    internal sealed class Parameters
    {
        private readonly IReadOnlyList<Held> _held;

        public static Parameters None { get; } = new([]);

        public string Key => string.Concat(_held.Select(value => (char)('0' + (int)value)));

        public Parameters(IReadOnlyList<Held> held) => _held = held;

        // What BenchmarkDotNet handed every one of an arm's parameters before the call.
        public static Parameters Supplied(int count) => new([.. Enumerable.Repeat(Held.FromSetup, count)]);

        public Held HeldAt(int ordinal)
        {
            if (ordinal >= _held.Count)
            {
                return Held.Unknown;
            }

            return _held[ordinal];
        }
    }

    // One run of the classifier over one arm: the union of the placed calls' scopes, whether any call was
    // placed, and whether any call could not be settled.
    private sealed class Walk
    {
        private readonly Compilation _compilation;
        private readonly INamedTypeSymbol _owner;
        private readonly Dictionary<SyntaxTree, SemanticModel> _models = [];
        private readonly HashSet<string> _traced = new(StringComparer.Ordinal);
        private readonly HashSet<ISymbol> _computing = new(SymbolEqualityComparer.Default);

        public ClassifiedScope Scope { get; private set; }

        public bool Placed { get; private set; }

        public bool Unsettled { get; private set; }

        // One body being read, with what its caller passed it: the semantic model answers what a name means,
        // and the parameters say what the call handed each one.
        private sealed record Frame
        {
            public SemanticModel Model { get; }

            public SyntaxNode Body { get; }

            public Parameters Parameters { get; }

            public Frame(SemanticModel model, SyntaxNode body, Parameters parameters)
            {
                Model = model;
                Body = body;
                Parameters = parameters;
            }
        }

        public Walk(Compilation compilation, INamedTypeSymbol owner)
        {
            _compilation = compilation;
            _owner = owner;
        }

        // Every invocation under the body, except those inside a local function - those are classified when
        // the local function itself is called, with the arguments that call hands it.
        public void Trace(SyntaxNode body, SyntaxTree tree, Parameters parameters)
        {
            var frame = new Frame(Model(tree), body, parameters);

            foreach (var invocation in body.DescendantNodesAndSelf(node => node is not LocalFunctionStatementSyntax).OfType<InvocationExpressionSyntax>())
            {
                if (frame.Model.GetOperation(invocation) is IInvocationOperation operation)
                {
                    Classify(operation, frame);
                }
            }

            // An object of a repository type constructed in the timed body - a strategy, a buffer - is
            // preparation the timer includes, whether it is passed to a method of this type or replayed here.
            foreach (var creation in body.DescendantNodesAndSelf(node => node is not LocalFunctionStatementSyntax).OfType<BaseObjectCreationExpressionSyntax>())
            {
                if (IsRepositoryStructure(frame.Model.GetTypeInfo(creation).Type))
                {
                    Placed = true;
                    Scope |= ClassifiedScope.Preparation;
                }
            }
        }

        private SemanticModel Model(SyntaxTree tree)
        {
            if (!_models.TryGetValue(tree, out var model))
            {
                model = _compilation.GetSemanticModel(tree);
                _models.Add(tree, model);
            }

            return model;
        }

        private void Classify(IInvocationOperation operation, Frame frame)
        {
            var target = operation.TargetMethod;

            if (IsOwnTypeMethod(target))
            {
                TraceOwnMethod(operation, frame);
                return;
            }

            var assembly = target.ContainingAssembly;

            if (assembly is null || !assembly.Name.StartsWith(RepositoryAssemblyPrefix, StringComparison.Ordinal))
            {
                return;
            }

            // A call into another type of the benchmarks assembly is benchmark-tier code. A workload factory
            // returning the structure the arm then runs on is preparation built inside the timed region; any
            // other such call hides a body this walk cannot read, so the arm is not settled here.
            if (SymbolEqualityComparer.Default.Equals(assembly, _compilation.Assembly))
            {
                if (IsRepositoryStructure(target.ReturnType))
                {
                    Placed = true;
                    Scope |= ClassifiedScope.Preparation;
                }
                else
                {
                    Unsettle();
                }

                return;
            }

            Placed = true;

            if (operation.Instance is { } instance)
            {
                // An instance call replays operations on an object. Whether building that object is timed is
                // the whole question: a field from [GlobalSetup] is not, a local or argument built here is.
                var receiverType = instance.Type;

                if (receiverType is not null && NotationTypes.IsReadable(receiverType))
                {
                    // A repository call on a raw value: an algorithm over the input, or a value object's own
                    // method. Either way no structure is prepared, so preparation stays outside.
                    return;
                }

                var receiverHeld = HeldOf(instance.Syntax, frame);
                IncludePreparationWhen(receiverHeld);
                return;
            }

            ClassifyStaticCall(operation, frame, target);
        }

        private void TraceOwnMethod(IInvocationOperation call, Frame frame)
        {
            var ownMethod = call.TargetMethod;
            var declaration = ownMethod.DeclaringSyntaxReferences.FirstOrDefault()?.GetSyntax();
            var body = BodyOf(declaration);

            if (body is null || declaration is null)
            {
                Unsettle();
                return;
            }

            if (_traced.Count > MostTracedMethods)
            {
                Unsettle();
                return;
            }

            var passed = ValuesFor(call, frame);

            if (!_traced.Add($"{ownMethod.OriginalDefinition.ToDisplayString()}|{passed.Key}"))
            {
                return;
            }

            Trace(body, declaration.SyntaxTree, passed);
        }

        // What the caller passes for each of the own-type method's parameters, by ordinal.
        private Parameters ValuesFor(IInvocationOperation call, Frame frame)
        {
            var held = new Held[call.TargetMethod.Parameters.Length];

            foreach (var argument in call.Arguments)
            {
                if (argument.Parameter is { } parameter && argument.Value.Syntax is { } syntax)
                {
                    held[parameter.Ordinal] = HeldOf(syntax, frame);
                }
            }

            return new Parameters(held);
        }

        private void IncludePreparationWhen(Held held)
        {
            if (held == Held.Unknown)
            {
                Unsettle();
            }
            else if (held == Held.InTimedRegion)
            {
                Scope |= ClassifiedScope.Preparation;
            }
        }

        private void ClassifyStaticCall(IInvocationOperation operation, Frame frame, IMethodSymbol target)
        {
            var inputs = new List<(IArgumentOperation Argument, IParameterSymbol Parameter)>();

            foreach (var argument in operation.Arguments)
            {
                if (argument.Parameter is { RefKind: not RefKind.Out } parameter)
                {
                    inputs.Add((argument, parameter));
                }
            }

            var opaque = inputs.Where(input => !NotationTypes.IsReadable(input.Parameter.Type)).ToList();

            if (opaque.Count == 0)
            {
                // All the call takes are LeetCode's own inputs. A solution strategy builds its structures from
                // them inside the call; any other repository algorithm only runs.
                if (target.ContainingAssembly?.Name == SolutionsAssembly)
                {
                    Scope |= ClassifiedScope.Preparation;
                }

                return;
            }

            foreach (var input in opaque)
            {
                var held = HeldOf(input.Argument.Value.Syntax, frame);

                if (held == Held.Unknown)
                {
                    Unsettle();
                    return;
                }

                if (held == Held.InTimedRegion)
                {
                    Scope |= ClassifiedScope.Preparation;
                }
            }
        }

        // Whether a value was built inside the timed region, held from [GlobalSetup], or neither: the walk
        // follows a local back to its initializer and an argument back to the caller's expression.
        private Held HeldOf(SyntaxNode? syntax, Frame frame)
        {
            switch (syntax)
            {
                case null:
                    return Held.Unknown;
                case ParenthesizedExpressionSyntax parenthesized:
                    return HeldOf(parenthesized.Expression, frame);
                case CastExpressionSyntax cast:
                    return HeldOf(cast.Expression, frame);
                case MemberAccessExpressionSyntax { Expression: ThisExpressionSyntax }:
                    return Held.FromSetup;
                // A member of a workload is as setup-held as the workload is: `workload.Queries` was built
                // before the timed call exactly as its argument was.
                case MemberAccessExpressionSyntax member:
                    return HeldOf(member.Expression, frame);
                case ElementAccessExpressionSyntax element:
                    return HeldOf(element.Expression, frame);
                case IdentifierNameSyntax identifier:
                    return HeldOfIdentifier(identifier, frame);
                case BaseObjectCreationExpressionSyntax creation:
                    return HeldOfCreation(creation, frame.Model);
                case InvocationExpressionSyntax invocation:
                    return frame.Model.GetOperation(invocation) is IInvocationOperation operation
                        ? HeldOfInvocation(operation)
                        : Held.Unknown;
                case ConditionalExpressionSyntax conditional:
                    var whenTrue = HeldOf(conditional.WhenTrue, frame);
                    var whenFalse = HeldOf(conditional.WhenFalse, frame);
                    return Combine(whenTrue, whenFalse);
                default:
                    return Held.Unknown;
            }
        }

        private Held HeldOfIdentifier(IdentifierNameSyntax identifier, Frame frame)
        {
            switch (frame.Model.GetSymbolInfo(identifier).Symbol)
            {
                case IParameterSymbol parameter:
                    return frame.Parameters.HeldAt(parameter.Ordinal);
                case ILocalSymbol local:
                    return HeldOfLocal(local, frame);
                case IFieldSymbol or IPropertySymbol:
                    return Held.FromSetup;
                default:
                    return Held.Unknown;
            }
        }

        // A local's provenance is its initializer's, or the union of every assignment to it in this body: one
        // assignment from a timed construction makes the value one built here.
        private Held HeldOfLocal(ILocalSymbol local, Frame frame)
        {
            if (!_computing.Add(local))
            {
                return Held.Unknown;
            }

            try
            {
                var held = Held.Unknown;

                foreach (var node in frame.Body.DescendantNodes())
                {
                    if (node is VariableDeclaratorSyntax { Initializer.Value: { } value } declarator
                        && SymbolEqualityComparer.Default.Equals(frame.Model.GetDeclaredSymbol(declarator), local))
                    {
                        var initialized = HeldOf(value, frame);
                        held = Stronger(held, initialized);
                    }
                    else if (node is AssignmentExpressionSyntax assignment
                        && SymbolEqualityComparer.Default.Equals(frame.Model.GetSymbolInfo(assignment.Left).Symbol, local))
                    {
                        var assigned = HeldOf(assignment.Right, frame);
                        held = Stronger(held, assigned);
                    }
                }

                return held;
            }
            finally
            {
                _computing.Remove(local);
            }
        }

        // A value constructed in the body is built with the timed call, whatever its assembly: a structure, a
        // seeded source like System.Random. A value the platform builds for itself while answering a call is
        // not this walk's business, which is why the creation has to appear in the arm.
        private static Held HeldOfCreation(BaseObjectCreationExpressionSyntax creation, SemanticModel model) =>
            model.GetTypeInfo(creation).Type is { } type && !NotationTypes.IsReadable(type)
                ? Held.InTimedRegion
                : Held.Unknown;

        // A call producing a repository structure in the body built it here - except a call into another
        // method of this type, whose return the arm's syntax cannot see.
        private Held HeldOfInvocation(IInvocationOperation operation)
        {
            var target = operation.TargetMethod;

            if (IsOwnTypeMethod(target))
            {
                return Held.Unknown;
            }

            return IsRepositoryStructure(target.ReturnType) ? Held.InTimedRegion : Held.Unknown;
        }

        private void Unsettle() => Unsettled = true;

        private bool IsOwnTypeMethod(IMethodSymbol? target) =>
            target is { MethodKind: not MethodKind.Constructor }
                && SymbolEqualityComparer.Default.Equals(target.ContainingType, _owner)
                && BodyOf(target.DeclaringSyntaxReferences.FirstOrDefault()?.GetSyntax()) is not null;

        private static bool IsRepositoryType(ITypeSymbol type) =>
            type.ContainingAssembly?.Name.StartsWith(RepositoryAssemblyPrefix, StringComparison.Ordinal) == true;

        // A type this repository built, of a shape LeetCode's notation cannot fill: a structure a benchmark's
        // preparation builds, as opposed to one of LeetCode's own input shapes.
        private static bool IsRepositoryStructure(ITypeSymbol? type) =>
            type is not null && IsRepositoryType(type) && !NotationTypes.IsReadable(type);

        private static Held Stronger(Held left, Held right)
        {
            if (left == Held.InTimedRegion || right == Held.InTimedRegion)
            {
                return Held.InTimedRegion;
            }

            if (left == Held.FromSetup || right == Held.FromSetup)
            {
                return Held.FromSetup;
            }

            return Held.Unknown;
        }

        private static Held Combine(Held left, Held right) => left == right ? left : Held.Unknown;
    }
}

// The scope an arm's calls placed: the rules that place one all include execution and output, so only
// preparation can be added, and validation never is. The values match BenchmarkScope's flags.
[Flags]
internal enum ClassifiedScope
{
    None = 0,
    Preparation = 1,
    Execution = 4,
    Output = 8,
}
