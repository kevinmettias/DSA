namespace DSAExperimentation.Relations.Graphs.Acyclic.Forests.Trees.Terms.Typing;

/// <summary>A System F type: variables, constants, arrows and universal quantification.</summary>
public abstract record PolyType;

/// <summary>A type variable bound by a type abstraction or ∀.</summary>
/// <param name="Name">The variable name.</param>
public sealed record PolyVariable(string Name) : PolyType;

/// <summary>A base type constant.</summary>
/// <param name="Name">The constant name.</param>
public sealed record PolyConstant(string Name) : PolyType;

/// <summary>A function type A → B.</summary>
/// <param name="Domain">The argument type.</param>
/// <param name="Codomain">The result type.</param>
public sealed record PolyArrow(PolyType Domain, PolyType Codomain) : PolyType;

/// <summary>A universally quantified type ∀X. A.</summary>
/// <param name="Variable">The bound type variable.</param>
/// <param name="Body">The quantified body.</param>
public sealed record PolyForall(string Variable, PolyType Body) : PolyType;

/// <summary>A System F term with type abstraction and type application.</summary>
public abstract record PolyTerm;

/// <summary>A term variable.</summary>
/// <param name="Name">The variable name.</param>
public sealed record PolyVar(string Name) : PolyTerm;

/// <summary>A term abstraction λx:A. body.</summary>
/// <param name="Parameter">The bound variable.</param>
/// <param name="ParameterType">The parameter type.</param>
/// <param name="Body">The body.</param>
public sealed record PolyAbs(string Parameter, PolyType ParameterType, PolyTerm Body) : PolyTerm;

/// <summary>A term application.</summary>
/// <param name="Function">The function term.</param>
/// <param name="Argument">The argument term.</param>
public sealed record PolyApp(PolyTerm Function, PolyTerm Argument) : PolyTerm;

/// <summary>A type abstraction ΛX. body.</summary>
/// <param name="TypeVariable">The bound type variable.</param>
/// <param name="Body">The body term.</param>
public sealed record PolyTypeAbs(string TypeVariable, PolyTerm Body) : PolyTerm;

/// <summary>A type application term τ @T.</summary>
/// <param name="Term">The polymorphic term.</param>
/// <param name="TypeArgument">The type argument.</param>
public sealed record PolyTypeApp(PolyTerm Term, PolyType TypeArgument) : PolyTerm;

// System F, the second rung after the simply-typed lambda calculus: type abstraction and type
// application make polymorphism explicit, and checking is syntax-directed over the term.
/// <summary>Type checking for System F with explicit type abstraction and application.</summary>
public static class SystemF
{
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
        HashSet<string> inScope = [.. environment.Values.SelectMany(FreeVariables)];

        if (inScope.Contains(binder))
        {
            var fresh = Fresh(binder, [.. inScope, .. TypeNames(body)]);
            (binder, body) = (fresh, Renamed(body, binder, fresh));
        }

        return new PolyForall(binder, Infer(environment, body));
    }

    // The new name occurs nowhere in the term, so no binder inside can capture it.
    private static PolyTerm Renamed(PolyTerm term, string variable, string name)
    {
        return term switch
        {
            PolyAbs abstraction => new PolyAbs(
                abstraction.Parameter, InType(abstraction.ParameterType), Renamed(abstraction.Body, variable, name)),
            PolyApp application => new PolyApp(
                Renamed(application.Function, variable, name), Renamed(application.Argument, variable, name)),
            PolyTypeAbs abstraction when abstraction.TypeVariable != variable => new PolyTypeAbs(
                abstraction.TypeVariable, Renamed(abstraction.Body, variable, name)),
            PolyTypeApp application => new PolyTypeApp(
                Renamed(application.Term, variable, name), InType(application.TypeArgument)),
            _ => term,
        };

        PolyType InType(PolyType type) => Substitute(type, variable, new PolyVariable(name));
    }

    private static HashSet<string> TypeNames(PolyTerm term) => term switch
    {
        PolyAbs abstraction => [.. FreeVariables(abstraction.ParameterType), .. TypeNames(abstraction.Body)],
        PolyApp application => [.. TypeNames(application.Function), .. TypeNames(application.Argument)],
        PolyTypeAbs abstraction => [abstraction.TypeVariable, .. TypeNames(abstraction.Body)],
        PolyTypeApp application => [.. TypeNames(application.Term), .. FreeVariables(application.TypeArgument)],
        _ => [],
    };

    private static PolyType Apply(PolyApp application, IReadOnlyDictionary<string, PolyType> environment)
    {
        var functionType = Infer(environment, application.Function);
        var argumentType = Infer(environment, application.Argument);

        if (functionType is not PolyArrow arrow || !SameType(arrow.Domain, argumentType))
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

        return Substitute(forall.Body, forall.Variable, argument);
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

    private static PolyType Substitute(PolyType body, string variable, PolyType replacement)
    {
        return body switch
        {
            PolyVariable name when name.Name == variable => replacement,
            PolyArrow arrow => new PolyArrow(
                Substitute(arrow.Domain, variable, replacement),
                Substitute(arrow.Codomain, variable, replacement)),
            PolyForall forall when forall.Variable == variable => forall,
            PolyForall forall when FreeVariables(replacement).Contains(forall.Variable) =>
                SubstituteUnderFreshBinder(forall, variable, replacement),
            PolyForall forall => new PolyForall(
                forall.Variable,
                Substitute(forall.Body, variable, replacement)),
            _ => body,
        };
    }

    // The replacement's own free variable must not fall under a binder that happens to have its name.
    private static PolyForall SubstituteUnderFreshBinder(PolyForall forall, string variable, PolyType replacement)
    {
        var binder = Fresh(forall.Variable, [variable, .. FreeVariables(replacement), .. FreeVariables(forall.Body)]);
        return new PolyForall(binder, Substitute(Renamed(forall, binder), variable, replacement));
    }

    // Two quantified types are one type when a common name for their binders makes their bodies one.
    private static bool SameType(PolyType first, PolyType second)
    {
        switch (first, second)
        {
            case (PolyArrow left, PolyArrow right):
                return SameType(left.Domain, right.Domain) && SameType(left.Codomain, right.Codomain);
            case (PolyForall left, PolyForall right):
                var binder = Fresh(left.Variable, [.. FreeVariables(left.Body), .. FreeVariables(right.Body)]);
                return SameType(Renamed(left, binder), Renamed(right, binder));
            default:
                return Equals(first, second);
        }
    }

    private static PolyType Renamed(PolyForall forall, string binder) =>
        Substitute(forall.Body, forall.Variable, new PolyVariable(binder));

    private static HashSet<string> FreeVariables(PolyType type) =>
        type switch
        {
            PolyVariable variable => new HashSet<string>([variable.Name], StringComparer.Ordinal),
            PolyArrow arrow => [.. FreeVariables(arrow.Domain).Concat(FreeVariables(arrow.Codomain))],
            PolyForall forall => FreeVariables(forall.Body).Where(name => name != forall.Variable).ToHashSet(StringComparer.Ordinal),
            _ => new HashSet<string>(StringComparer.Ordinal),
        };

    private static string Fresh(string baseName, HashSet<string> taken)
    {
        var name = baseName;
        while (taken.Contains(name))
        {
            name += "'";
        }

        return name;
    }
}
