using System.Collections.Immutable;
using DSAExperimentation.Relations.Graphs.Acyclic.Forests.Trees.Terms.Typing;

namespace DSAExperimentation.Tests.Relations.Graphs.Acyclic.Forests.Trees.Terms;

// Free variables and substitution as DependentTypeChecker had them before they were written once for every family.
internal static class HandWrittenDependentNames
{
    // As in HandWrittenLambdaNames.
    public static string Nameless(DependentTerm term, ImmutableList<string>? binders = null)
    {
        binders ??= [];
        return term switch
        {
            Universe(var level) => $"U{level}",
            DependentVariable(var name) => binders.Contains(name) ? $"#{binders.IndexOf(name)}" : name,
            DependentPi(var parameter, var domain, var codomain) =>
                $"(Π{Nameless(domain, binders)}.{Nameless(codomain, binders.Insert(0, parameter))})",
            DependentLambda(var parameter, var domain, var body) =>
                $"(λ{Nameless(domain, binders)}.{Nameless(body, binders.Insert(0, parameter))})",
            DependentApply(var function, var argument) => $"({Nameless(function, binders)} {Nameless(argument, binders)})",
            FixedPointTerm(var self, var constructors) =>
                $"{WithSignature((FixedPointTerm)term, "", [])}[{string.Join(", ", constructors.Select(one => Nameless(one, binders.Insert(0, self))))}]",
            _ => throw new ArgumentException("Unknown term.", nameof(term)),
        };
    }

    public static DependentTerm Substitute(DependentTerm term, string variable, DependentTerm replacement)
    {
        switch (term)
        {
            case DependentVariable(var name):
                return name == variable ? replacement : term;
            case DependentPi pi:
            {
                var (parameter, codomain) = Under(pi.Parameter, pi.Codomain);
                return new DependentPi(parameter, Substitute(pi.Domain, variable, replacement), codomain);
            }

            case DependentLambda lambda:
            {
                var (parameter, body) = Under(lambda.Parameter, lambda.Body);
                return new DependentLambda(parameter, Substitute(lambda.Domain, variable, replacement), body);
            }

            case DependentApply apply:
                return new DependentApply(
                    Substitute(apply.Function, variable, replacement),
                    Substitute(apply.Argument, variable, replacement));
            case FixedPointTerm fixedPoint when FreeVariables(fixedPoint).Contains(variable):
            {
                var (self, constructors) = (fixedPoint.Self, fixedPoint.Constructors.AsEnumerable());
                var free = FreeVariables(replacement);
                if (free.Contains(self))
                {
                    self = new Names([.. free, variable, .. constructors.SelectMany(FreeVariables)]).Fresh(self);
                    constructors = constructors.Select(one => Substitute(one, fixedPoint.Self, new DependentVariable(self)));
                }

                return WithSignature(fixedPoint, self, constructors.Select(one => Substitute(one, variable, replacement)));
            }

            default:
                return term;
        }

        // A binder of the same name hides the variable in its body. A binder whose name is free in the replacement
        // makes way for it.
        (string Parameter, DependentTerm Body) Under(string parameter, DependentTerm body)
        {
            if (parameter == variable || !FreeVariables(body).Contains(variable))
            {
                return (parameter, body);
            }

            var free = FreeVariables(replacement);
            if (free.Contains(parameter))
            {
                (parameter, body) = Rename(parameter, body, [.. free, variable]);
            }

            return (parameter, Substitute(body, variable, replacement));
        }
    }

    // Gives a binder a name that is neither taken nor free in its body.
    private static (string Name, DependentTerm Body) Rename(string parameter, DependentTerm body, HashSet<string> taken)
    {
        taken.UnionWith(FreeVariables(body));
        var name = parameter;
        while (taken.Contains(name))
        {
            name += "'";
        }

        return (name, Substitute(body, parameter, new DependentVariable(name)));
    }

    public static HashSet<string> FreeVariables(DependentTerm term) => term switch
    {
        DependentVariable(var name) => [name],
        DependentPi(var parameter, var domain, var codomain) =>
            [.. FreeVariables(codomain).Where(name => name != parameter), .. FreeVariables(domain)],
        DependentLambda(var parameter, var domain, var body) =>
            [.. FreeVariables(body).Where(name => name != parameter), .. FreeVariables(domain)],
        DependentApply(var function, var argument) => [.. FreeVariables(function), .. FreeVariables(argument)],
        FixedPointTerm(var self, var constructors) => [.. constructors.SelectMany(FreeVariables).Where(name => name != self)],
        _ => [],
    };

    private static FixedPointTerm WithSignature(FixedPointTerm term, string self, IEnumerable<DependentTerm> constructors) =>
        term with { Self = self, Constructors = [.. constructors] };

    private sealed class Names(HashSet<string> taken)
    {
        public string Fresh(string name)
        {
            while (!taken.Add(name))
            {
                name += "'";
            }

            return name;
        }
    }
}
