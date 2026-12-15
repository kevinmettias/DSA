using System.Collections.Generic;
using System.Linq;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;

namespace DSAExperimentation.Experiments.Generators;

// A family's law suite as each generated configuration derives it: the generic abstract class of one type parameter the
// family names, found in the compilation being generated, and its abstract Create, which gives every override its access
// and parameters and decides how a factory's parameters bind. One the suite's Create also takes is passed through by
// name; any other is the value of a member of the same name, capitalized, that the marked class or a hand-written part
// of the configuration's class declares - a seeded Random, a fixed capacity, a scope per arena.
internal sealed class LawSuiteShape(INamedTypeSymbol suite, IMethodSymbol create)
{
    private const string CreateName = "Create";
    private const string ListSeparator = ", ";

    private readonly HashSet<string> _passedThrough = [.. create.Parameters.Select(parameter => parameter.Name)];

    /// <summary>Gets the override's access, as the suite's Create declares it.</summary>
    public string Access { get; } = SyntaxFacts.GetText(create.DeclaredAccessibility);

    /// <summary>Gets the override's parameter list, as the suite's Create declares it.</summary>
    public string Parameters { get; } = string.Join(ListSeparator, create.Parameters.Select(
        parameter => $"{parameter.Type.ToDisplayString(SymbolDisplayFormat.FullyQualifiedFormat)} {parameter.Name}"));

    /// <summary>The suite named <paramref name="name"/> in the compilation, or none if no generic abstract class of one type
    /// parameter declaring an abstract Create has that name.</summary>
    public static LawSuiteShape? Find(Compilation compilation, string name)
    {
        var suite = compilation.GetSymbolsWithName(name, SymbolFilter.Type).OfType<INamedTypeSymbol>()
            .FirstOrDefault(type => type is { Arity: 1, IsAbstract: true });
        var create = suite?.GetMembers(CreateName).OfType<IMethodSymbol>().FirstOrDefault(method => method.IsAbstract);

        return suite is not null && create is not null ? new LawSuiteShape(suite, create) : null;
    }

    /// <summary>The suite closed over the factory's return type, fully qualified.</summary>
    public string DerivedFor(IMethodSymbol factory) =>
        suite.Construct(factory.ReturnType).ToDisplayString(SymbolDisplayFormat.FullyQualifiedFormat);

    /// <summary>The arguments the override passes the factory.</summary>
    public string ArgumentsFor(IMethodSymbol factory) => string.Join(ListSeparator, factory.Parameters.Select(ArgumentFor));

    private string ArgumentFor(IParameterSymbol parameter) =>
        _passedThrough.Contains(parameter.Name) ? parameter.Name : $"{char.ToUpperInvariant(parameter.Name[0])}{parameter.Name.Substring(1)}()";
}
