using System.Collections.Generic;
using System.Linq;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp.Syntax;

namespace DSAExperimentation.Generators;

// Reads a family's cases and says of each parameter what it is. Everything the reader cannot be sure of is a problem and
// not a guess: a guess would be a fold that passes over a part or calls a constant a variable.
internal sealed class TermFamilyReader(INamedTypeSymbol family)
{
    private const string Category = "Terms";

    private static readonly DiagnosticDescriptor Family = new(
        "DSATERM001", "The family cannot be described", "{0} is marked TermFamily but {1}", Category, DiagnosticSeverity.Error, true);

    private static readonly DiagnosticDescriptor Case = new(
        "DSATERM002", "The case is not described", "{0} is a case of {1}, but {2}", Category, DiagnosticSeverity.Error, true);

    public List<Diagnostic> Problems { get; } = [];

    public TermFamily Read(IReadOnlyList<INamedTypeSymbol> types)
    {
        var declared = family.DeclaringSyntaxReferences.Select(reference => reference.GetSyntax()).OfType<TypeDeclarationSyntax>();
        if (!family.IsRecord || !family.IsAbstract || !declared.Any(part => part.Modifiers.Any(modifier => modifier.Text == "partial")))
        {
            Report(Family, family, family.Name, "it is not an abstract partial record");
        }

        if (family.IsGenericType || family.ContainingType is not null)
        {
            Report(Family, family, family.Name, "it is generic or inside another type");
        }

        var name = types.SelectMany(type => PrimaryParameters(type) ?? [])
            .FirstOrDefault(parameter => MarkOf(parameter, TermFamilyMarks.Occurrence) is not null)?.Type;
        var cases = types.Select(type => ReadCase(type, name)).ToList();
        foreach (var repeated in types.GroupBy(type => type.Name).Where(group => group.Count() > 1))
        {
            Report(Case, repeated.Last(), repeated.Key, family.Name, "another case has the same name");
        }

        if (name is not null && name.SpecialType != SpecialType.System_String && cases.Any(one => one.Binder is not null))
        {
            Report(Family, family, family.Name, "it binds names that are not strings, and only for a string is it known how to make a new one");
        }

        return new(family, cases, name, HasOwnConstructor());
    }

    private bool HasOwnConstructor() => family.InstanceConstructors.Any(constructor =>
        !constructor.IsImplicitlyDeclared
        && !(constructor.Parameters.Length == 1 && SymbolEqualityComparer.Default.Equals(constructor.Parameters[0].Type, family)));

    private TermCase ReadCase(INamedTypeSymbol type, ITypeSymbol? name)
    {
        var parameters = PrimaryParameters(type);
        if (!type.IsRecord || !type.IsSealed || parameters is null)
        {
            Report(Case, type, type.Name, family.Name, "it is not a sealed record that lists its parts as parameters");
            return new(type, []);
        }

        var read = parameters.Select(parameter => new TermParameter(parameter, RoleOf(type, parameter, name), ScopeOf(parameter))).ToList();
        if (read.Count(parameter => parameter.Role == TermRole.Binder) > 1)
        {
            Report(Case, type, type.Name, family.Name, "it binds more than one name");
        }

        if (read.Any(parameter => parameter.Role == TermRole.Occurrence) && read.Count > 1)
        {
            Report(Case, type, type.Name, family.Name, "it stands for a name and has other parameters too, so putting a term in its place would lose them");
        }

        foreach (var binder in read.Where(parameter => parameter.Role == TermRole.Binder))
        {
            foreach (var bound in binder.Scope.DefaultIfEmpty("").Where(bound => !read.Any(part => part.IsPart && part.Property == bound)))
            {
                Report(Case, type, type.Name, family.Name, $"{binder.Property} is said to bind over '{bound}', which is not one of its parts");
            }
        }

        return new(type, read);
    }

    private TermRole RoleOf(INamedTypeSymbol type, IParameterSymbol parameter, ITypeSymbol? name)
    {
        if (IsNode(parameter.Type))
        {
            return TermRole.Part;
        }

        if (parameter.Type is INamedTypeSymbol { Name: "ImmutableArray", TypeArguments.Length: 1 } array && IsNode(array.TypeArguments[0]))
        {
            return TermRole.Parts;
        }

        if (Mentions(parameter.Type))
        {
            Report(Case, type, type.Name, family.Name, $"{parameter.Name} holds parts inside {parameter.Type.ToDisplayString(SymbolDisplayFormat.MinimallyQualifiedFormat)}, and only a part or an ImmutableArray of parts can be read");
            return TermRole.Constant;
        }

        var isOccurrence = MarkOf(parameter, TermFamilyMarks.Occurrence) is not null;
        var isBinder = MarkOf(parameter, TermFamilyMarks.Binds) is not null;
        var isLabel = MarkOf(parameter, TermFamilyMarks.Label) is not null;
        var hasNameType = name is not null && SymbolEqualityComparer.Default.Equals(parameter.Type, name);
        if ((isOccurrence ? 1 : 0) + (isBinder ? 1 : 0) + (isLabel ? 1 : 0) != (hasNameType ? 1 : 0))
        {
            Report(Case, type, type.Name, family.Name, hasNameType
                ? $"{parameter.Name} has the type of a name and needs exactly one of the marks Occurrence, Binds and Label"
                : $"{parameter.Name} has a mark of a name but not the type of the family's names");
        }

        return isOccurrence ? TermRole.Occurrence : isBinder ? TermRole.Binder : TermRole.Constant;
    }

    private static IReadOnlyList<string> ScopeOf(IParameterSymbol parameter) =>
        MarkOf(parameter, TermFamilyMarks.Binds) is { } mark
            ? [.. mark.ConstructorArguments.Where(argument => argument.Kind == TypedConstantKind.Array)
                .SelectMany(argument => argument.Values).Select(part => part.Value as string ?? "")]
            : [];

    private bool IsNode(ITypeSymbol type) => SymbolEqualityComparer.Default.Equals(type, family);

    // Whether a type has the family or one of its cases somewhere inside it.
    private bool Mentions(ITypeSymbol type)
    {
        for (ITypeSymbol? ancestor = type; ancestor is not null; ancestor = ancestor.BaseType)
        {
            if (IsNode(ancestor))
            {
                return true;
            }
        }

        return type switch
        {
            IArrayTypeSymbol array => Mentions(array.ElementType),
            INamedTypeSymbol named => named.TypeArguments.Any(Mentions),
            _ => false,
        };
    }

    // A case that passes a parameter on to an abstract record between it and the family need not repeat the mark.
    private static AttributeData? MarkOf(IParameterSymbol parameter, string mark)
    {
        for (var type = parameter.ContainingType; type is not null; type = type.BaseType)
        {
            var own = PrimaryParameters(type)?.FirstOrDefault(other => other.Name == parameter.Name);
            var found = own?.GetAttributes().FirstOrDefault(attribute => attribute.AttributeClass?.ToDisplayString() == mark);
            if (found is not null)
            {
                return found;
            }
        }

        return null;
    }

    // The parameters written after a record's name, or none for a record without a list.
    private static IReadOnlyList<IParameterSymbol>? PrimaryParameters(INamedTypeSymbol type)
    {
        var listed = type.DeclaringSyntaxReferences.Select(reference => reference.GetSyntax()).OfType<RecordDeclarationSyntax>()
            .FirstOrDefault(declaration => declaration.ParameterList is not null);
        if (listed is not null)
        {
            return type.InstanceConstructors
                .FirstOrDefault(constructor => constructor.DeclaringSyntaxReferences.Any(reference => reference.GetSyntax() is RecordDeclarationSyntax))?.Parameters;
        }

        return type.IsRecord && !type.InstanceConstructors.Any(constructor => !constructor.IsImplicitlyDeclared) ? [] : null;
    }

    private void Report(DiagnosticDescriptor descriptor, ISymbol at, params object[] arguments) =>
        Problems.Add(Diagnostic.Create(descriptor, at.Locations.FirstOrDefault(), arguments));
}
