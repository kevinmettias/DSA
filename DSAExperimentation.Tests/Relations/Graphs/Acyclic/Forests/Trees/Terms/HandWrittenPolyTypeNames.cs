using System.Collections.Immutable;
using DSAExperimentation.Relations.Graphs.Acyclic.Forests.Trees.Terms.Typing;

namespace DSAExperimentation.Tests.Relations.Graphs.Acyclic.Forests.Trees.Terms;

// Free variables and substitution as SystemF had them for its types before they were written once for every family.
internal static class HandWrittenPolyTypeNames
{
    // As in HandWrittenLambdaNames. A constant is marked, since it may have the name of a variable.
    public static string Nameless(PolyType type, ImmutableList<string>? binders = null)
    {
        binders ??= [];
        return type switch
        {
            PolyVariable(var name) => binders.Contains(name) ? $"#{binders.IndexOf(name)}" : name,
            PolyConstant(var name) => $"[{name}]",
            PolyArrow(var domain, var codomain) => $"({Nameless(domain, binders)}→{Nameless(codomain, binders)})",
            PolyForall(var variable, var body) => $"(∀{Nameless(body, binders.Insert(0, variable))})",
            _ => throw new ArgumentException("Unknown type.", nameof(type)),
        };
    }

    public static PolyType Substitute(PolyType body, string variable, PolyType replacement)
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

    private static PolyType Renamed(PolyForall forall, string binder) =>
        Substitute(forall.Body, forall.Variable, new PolyVariable(binder));

    public static HashSet<string> FreeVariables(PolyType type) =>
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
