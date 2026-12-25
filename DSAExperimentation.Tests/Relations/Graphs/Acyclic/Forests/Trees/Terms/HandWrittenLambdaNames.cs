using System.Collections.Immutable;
using DSAExperimentation.Relations.Graphs.Acyclic.Forests.Trees.Terms.Typing;

namespace DSAExperimentation.Tests.Relations.Graphs.Acyclic.Forests.Trees.Terms;

// Free variables and substitution as SimplyTypedLambda had them before they were written once for every family. They are
// the reference that TermNamesTests compares the general ones with.
internal static class HandWrittenLambdaNames
{
    // The term with each bound name replaced by the number of binders between it and its own, so that two terms have one
    // text exactly when they differ at most in the names of what they bind.
    public static string Nameless(LambdaTerm term, ImmutableList<string>? binders = null)
    {
        binders ??= [];
        return term switch
        {
            Variable(var name) => binders.Contains(name) ? $"#{binders.IndexOf(name)}" : name,
            Abstraction(var parameter, var type, var body) => $"(λ{type}.{Nameless(body, binders.Insert(0, parameter))})",
            Application(var function, var argument) => $"({Nameless(function, binders)} {Nameless(argument, binders)})",
            _ => throw new ArgumentException("Unknown term.", nameof(term)),
        };
    }

    public static LambdaTerm Substitute(LambdaTerm term, string name, LambdaTerm replacement)
    {
        return term switch
        {
            Variable variable => variable.Name == name ? replacement : variable,
            Application(var function, var argument) =>
                new Application(
                    Substitute(function, name, replacement),
                    Substitute(argument, name, replacement)),
            Abstraction(var parameter, var type, var body) when parameter == name => term,
            Abstraction(var parameter, var type, var body)
                when FreeVariables(replacement).Contains(parameter) =>
                RenameAndSubstitute(parameter, type, body, name, replacement),
            Abstraction(var parameter, var type, var body) =>
                new Abstraction(parameter, type, Substitute(body, name, replacement)),
            _ => term,
        };
    }

    // The new name may not be the variable being replaced either: the body's own occurrences would then be
    // replaced with it.
    private static LambdaTerm RenameAndSubstitute(
        string parameter, SimpleType type, LambdaTerm body, string name, LambdaTerm replacement)
    {
        var replacementFree = FreeVariables(replacement);
        var taken = replacementFree.Concat(FreeVariables(body)).Append(parameter).Append(name);
        var fresh = Fresh(parameter, taken);
        var renamed = Substitute(body, parameter, new Variable(fresh));
        return new Abstraction(fresh, type, Substitute(renamed, name, replacement));
    }

    public static HashSet<string> FreeVariables(LambdaTerm term)
    {
        switch (term)
        {
            case Variable variable:
                return new HashSet<string>([variable.Name], StringComparer.Ordinal);
            case Application application:
                var free = FreeVariables(application.Function);
                free.UnionWith(FreeVariables(application.Argument));
                return free;
            case Abstraction abstraction:
                var bodyFree = FreeVariables(abstraction.Body);
                bodyFree.Remove(abstraction.Parameter);
                return bodyFree;
            default:
                return new HashSet<string>(StringComparer.Ordinal);
        }
    }

    private static string Fresh(string baseName, IEnumerable<string> taken)
    {
        var used = new HashSet<string>(taken, StringComparer.Ordinal);

        for (var suffix = 1; ; suffix++)
        {
            var candidate = baseName + suffix;
            if (used.Add(candidate))
            {
                return candidate;
            }
        }
    }
}
