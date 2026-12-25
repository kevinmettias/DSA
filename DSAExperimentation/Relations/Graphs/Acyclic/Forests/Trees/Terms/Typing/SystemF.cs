using System.Collections.Immutable;

namespace DSAExperimentation.Relations.Graphs.Acyclic.Forests.Trees.Terms.Typing;

/// <summary>A System F type: variables, constants, arrows and universal quantification.</summary>
[TermFamily]
public abstract partial record PolyType;

/// <summary>A type variable bound by a type abstraction or ∀.</summary>
/// <param name="Name">The variable name.</param>
public sealed record PolyVariable([Occurrence] string Name) : PolyType;

/// <summary>A base type constant.</summary>
/// <param name="Name">The constant name.</param>
public sealed record PolyConstant([Label] string Name) : PolyType;

/// <summary>A function type A → B.</summary>
/// <param name="Domain">The argument type.</param>
/// <param name="Codomain">The result type.</param>
public sealed record PolyArrow(PolyType Domain, PolyType Codomain) : PolyType;

/// <summary>A universally quantified type ∀X. A.</summary>
/// <param name="Variable">The bound type variable.</param>
/// <param name="Body">The quantified body.</param>
public sealed record PolyForall([Binds(nameof(Body))] string Variable, PolyType Body) : PolyType;

/// <summary>A System F term with type abstraction and type application.</summary>
[TermFamily]
public abstract partial record PolyTerm;

/// <summary>A term variable.</summary>
/// <param name="Name">The variable name.</param>
public sealed record PolyVar([Occurrence] string Name) : PolyTerm;

/// <summary>A term abstraction λx:A. body.</summary>
/// <param name="Parameter">The bound variable.</param>
/// <param name="ParameterType">The parameter type.</param>
/// <param name="Body">The body.</param>
public sealed record PolyAbs([Binds(nameof(Body))] string Parameter, PolyType ParameterType, PolyTerm Body) : PolyTerm;

/// <summary>A term application.</summary>
/// <param name="Function">The function term.</param>
/// <param name="Argument">The argument term.</param>
public sealed record PolyApp(PolyTerm Function, PolyTerm Argument) : PolyTerm;

// X is a name of types, and Binds states the names of terms. A label is what the family's own names are not.
/// <summary>A type abstraction ΛX. body.</summary>
/// <param name="TypeVariable">The bound type variable.</param>
/// <param name="Body">The body term.</param>
public sealed record PolyTypeAbs([Label] string TypeVariable, PolyTerm Body) : PolyTerm;

/// <summary>A type application term τ @T.</summary>
/// <param name="Term">The polymorphic term.</param>
/// <param name="TypeArgument">The type argument.</param>
public sealed record PolyTypeApp(PolyTerm Term, PolyType TypeArgument) : PolyTerm;

// System F, the second rung after the simply-typed lambda calculus: type abstraction and type
// application make polymorphism explicit, and checking is syntax-directed over the term.
/// <summary>Type checking for System F with explicit type abstraction and application.</summary>
public static class SystemF
{
    private static readonly TypeNamesReading TypeNames = new();

    /// <summary>Checks a term and returns its type.</summary>
    /// <param name="environment">The term-variable typing environment.</param>
    /// <param name="term">The System F term.</param>
    /// <returns>The well-typed type.</returns>
    public static PolyType Infer(IReadOnlyDictionary<string, PolyType> environment, PolyTerm term)
    {
        ArgumentNullException.ThrowIfNull(environment);
        ArgumentNullException.ThrowIfNull(term);

        return term switch
        {
            PolyVar variable => environment.TryGetValue(variable.Name, out var type)
                ? type
                : throw new InvalidOperationException($"Unbound term variable {variable.Name}."),
            PolyAbs abstraction => new PolyArrow(
                abstraction.ParameterType,
                Infer(Extended(environment, abstraction.Parameter, abstraction.ParameterType), abstraction.Body)),
            PolyApp application => Apply(application, environment),
            PolyTypeAbs abstraction => Generalize(abstraction, environment),
            PolyTypeApp application => Instantiate(
                Infer(environment, application.Term), application.TypeArgument),
            _ => throw new InvalidOperationException("Unknown System F term."),
        };
    }

    // ΛX may quantify over X only when no variable in scope has a type that mentions X. When one does, that X is another
    // variable with the same name, and the binder takes a new one.
    private static PolyForall Generalize(PolyTypeAbs abstraction, IReadOnlyDictionary<string, PolyType> environment)
    {
        var (binder, body) = (abstraction.TypeVariable, abstraction.Body);
        HashSet<string> inScope = [.. environment.Values.SelectMany(type => type.FreeNames())];

        if (inScope.Contains(binder))
        {
            var fresh = TermNames.Fresh(binder, new HashSet<string>([.. inScope, .. body.Fold(TypeNames)], StringComparer.Ordinal));
            (binder, body) = (fresh, Renamed(body, binder, fresh));
        }

        return new PolyForall(binder, Infer(environment, body));
    }

    // The new name occurs nowhere in the term, so no binder inside can capture it. A binder of the old name hides it, and
    // the term below such a binder is finished.
    private static PolyTerm Renamed(PolyTerm term, string variable, string name)
    {
        var renamed = new PolyVariable(name);
        return TermRecursion.Unfold<PolyTerm, PolyTerm>(term, node => node switch
        {
            PolyAbs abstraction => TermRecursion.Open<PolyTerm>(
                abstraction with { ParameterType = abstraction.ParameterType.Substitute(variable, renamed) }),
            PolyTypeApp application => TermRecursion.Open<PolyTerm>(
                application with { TypeArgument = application.TypeArgument.Substitute(variable, renamed) }),
            PolyTypeAbs abstraction when abstraction.TypeVariable == variable => TermRecursion.Finished(node),
            _ => TermRecursion.Open(node),
        });
    }

    private static PolyType Apply(PolyApp application, IReadOnlyDictionary<string, PolyType> environment)
    {
        var functionType = Infer(environment, application.Function);
        var argumentType = Infer(environment, application.Argument);

        if (functionType is not PolyArrow arrow || !TermNames.AreEqualUpToBoundNames<PolyType, string>(arrow.Domain, argumentType))
        {
            throw new InvalidOperationException("Application needs a matching function type.");
        }

        return arrow.Codomain;
    }

    private static PolyType Instantiate(PolyType type, PolyType argument)
    {
        if (type is not PolyForall forall)
        {
            throw new InvalidOperationException("Type application needs a universally quantified type.");
        }

        return forall.Body.Substitute(forall.Variable, argument);
    }

    private static IReadOnlyDictionary<string, PolyType> Extended(
        IReadOnlyDictionary<string, PolyType> environment, string name, PolyType type)
    {
        var extended = new Dictionary<string, PolyType>(environment, StringComparer.Ordinal)
        {
            [name] = type,
        };
        return extended;
    }

    // Every type variable that a term names, bound or free.
    private sealed class TypeNamesReading : PolyTerm.IReading<ImmutableHashSet<string>>
    {
        public ImmutableHashSet<string> PolyVar(string name) => [];

        public ImmutableHashSet<string> PolyAbs(string parameter, PolyType parameterType, ImmutableHashSet<string> body) =>
            body.Union(parameterType.FreeNames());

        public ImmutableHashSet<string> PolyApp(ImmutableHashSet<string> function, ImmutableHashSet<string> argument) =>
            function.Union(argument);

        public ImmutableHashSet<string> PolyTypeAbs(string typeVariable, ImmutableHashSet<string> body) => body.Add(typeVariable);

        public ImmutableHashSet<string> PolyTypeApp(ImmutableHashSet<string> term, PolyType typeArgument) =>
            term.Union(typeArgument.FreeNames());
    }
}
