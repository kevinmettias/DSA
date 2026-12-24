using System.Collections.Generic;
using System.Linq;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;

namespace DSAExperimentation.Experiments.Generators;

// A family's law suite as each generated configuration derives it: the abstract class the family names, found in the
// compilation being generated, and its abstract Create, which gives every override its access and parameters and decides
// how a factory's parameters bind. A generic suite takes the factory's return type first and any law-suite arguments the
// declaration supplies after it; a non-generic suite takes none. One the suite's Create also takes is passed through by
// name; any other is bound by MemberBinding to the marked class or a hand-written part of the configuration's class - a
// seeded Random, a fixed capacity, a scope per arena.
internal sealed class LawSuiteShape(INamedTypeSymbol suite, IMethodSymbol? create)
{
    private const string CreateName = "Create";
    private const string BuildName = "Build";

    private readonly HashSet<string> _passedThrough = create is null
        ? []
        : [.. create.Parameters.Select(parameter => parameter.Name)];

    /// <summary>Gets the abstract method's name, Create or Build, that the generated override implements; null when the
    /// suite declares no abstract creation method and the closed type creates itself.</summary>
    public string? MethodName => create?.Name;

    /// <summary>Gets how many type parameters the suite declares.</summary>
    public int Arity => suite.Arity;

    /// <summary>Gets the override's access, as the suite's creation method declares it; empty when there is none.</summary>
    public string Access { get; } = create is null ? string.Empty : SyntaxFacts.GetText(create.DeclaredAccessibility);

    /// <summary>Gets the override's parameter list, as the suite's creation method declares it; empty when there is none.</summary>
    public string Parameters { get; } = create is null
        ? string.Empty
        : string.Join(GeneratorConstants.ListSeparator, create.Parameters.Select(
            parameter => $"{parameter.Type.ToDisplayString(SymbolDisplayFormat.FullyQualifiedFormat)} {parameter.Name}"));

    /// <summary>The one abstract suite named <paramref name="name"/> in the compilation; none when no class or several have
    /// the name, which <see cref="WhyNone"/> tells apart. Its abstract Create or Build is found when one exists, and a suite
    /// without one is closed over its configuration type alone.</summary>
    public static LawSuiteShape? Find(Compilation compilation, string name)
    {
        var suites = AbstractClassesNamed(compilation, name);

        return suites.Count == 1
            ? new LawSuiteShape(suites[0], AbstractMethodOf(suites[0], CreateName) ?? AbstractMethodOf(suites[0], BuildName))
            : null;
    }

    /// <summary>Why <see cref="Find"/> gives nothing for a name, as the end of a sentence that starts with the name.</summary>
    public static string WhyNone(Compilation compilation, string? name)
    {
        var suites = name is null ? [] : AbstractClassesNamed(compilation, name);

        return suites.Count > 1
            ? $"is the name of {suites.Count} abstract classes here: {string.Join(GeneratorConstants.ListSeparator, suites.Select(suite => suite.ToDisplayString()))}"
            : "is no abstract class here";
    }

    // A declaration gives a suite's bare name, so classes of that name in different namespaces cannot be told apart.
    private static List<INamedTypeSymbol> AbstractClassesNamed(Compilation compilation, string name) =>
        [.. compilation.GetSymbolsWithName(name, SymbolFilter.Type).OfType<INamedTypeSymbol>()
            .Where(type => type is { IsAbstract: true, TypeKind: TypeKind.Class })
            .OrderBy(type => type.ToDisplayString(), System.StringComparer.Ordinal)];

    // The abstract method of the suite or one of its bases.
    private static IMethodSymbol? AbstractMethodOf(INamedTypeSymbol? type, string name)
    {
        for (var current = type; current is not null; current = current.BaseType)
        {
            var method = current.GetMembers(name).OfType<IMethodSymbol>().FirstOrDefault(candidate => candidate.IsAbstract);

            if (method is not null)
            {
                return method;
            }
        }

        return null;
    }

    /// <summary>The suite closed over the factory's return type and any further arguments, fully qualified.</summary>
    public string DerivedFor(IMethodSymbol factory, IReadOnlyList<ITypeSymbol>? extraArguments = null)
    {
        if (Arity == 0)
        {
            return suite.ToDisplayString(SymbolDisplayFormat.FullyQualifiedFormat);
        }

        ITypeSymbol[] arguments = [factory.ReturnType, .. extraArguments ?? []];
        return suite.Construct(arguments).ToDisplayString(SymbolDisplayFormat.FullyQualifiedFormat);
    }

    /// <summary>The arguments the override passes the factory, any the suite's Create does not take bound in the scopes.</summary>
    public string ArgumentsFor(IMethodSymbol factory, IReadOnlyList<INamedTypeSymbol> scopes) =>
        MemberBinding.ArgumentsFor(factory, _passedThrough, scopes);
}
