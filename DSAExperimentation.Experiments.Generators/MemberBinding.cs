using System.Collections.Generic;
using System.Linq;
using Microsoft.CodeAnalysis;

namespace DSAExperimentation.Experiments.Generators;

// How a factory parameter the generated member does not receive gets its value (phase 5, P5.2 and P5.3): from the member
// of the same name, capitalized, that the marked class declares - or, for a law configuration, a hand-written part of
// the configuration's own class. A property or field, constants included, is read; anything else is called, so a member
// that does not exist is a compiler error naming it. What a test or a benchmark chooses - a seed, a capacity, a
// parameter BenchmarkDotNet sets - stays with it, and what the configuration is stays in its declaration.
internal static class MemberBinding
{
    /// <summary>The arguments a generated member passes the factory: a parameter it receives itself is passed through,
    /// any other bound in the scopes.</summary>
    public static string ArgumentsFor(IMethodSymbol factory, IReadOnlyCollection<string> received, IReadOnlyList<INamedTypeSymbol> scopes) =>
        string.Join(GeneratorConstants.ListSeparator, factory.Parameters.Select(
            parameter => received.Contains(parameter.Name) ? parameter.Name : ValueOf(parameter, scopes)));

    /// <summary>The expression the parameter takes from the first scope declaring its member.</summary>
    public static string ValueOf(IParameterSymbol parameter, IEnumerable<INamedTypeSymbol> scopes)
    {
        var name = $"{char.ToUpperInvariant(parameter.Name[0])}{parameter.Name.Substring(1)}";
        var member = scopes.SelectMany(scope => scope.GetMembers(name)).FirstOrDefault();

        return member is IPropertySymbol or IFieldSymbol ? name : $"{name}()";
    }
}
