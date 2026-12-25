using System.Collections.Generic;
using System.Linq;
using Microsoft.CodeAnalysis;

namespace DSAExperimentation.Generators;

// What a family's declaration says, read once.
internal sealed class TermFamily(INamedTypeSymbol symbol, IReadOnlyList<TermCase> cases, ITypeSymbol? name, bool isClosedByHand)
{
    public INamedTypeSymbol Symbol { get; } = symbol;

    public IReadOnlyList<TermCase> Cases { get; } = cases;

    // The type of the names, or null in a family where no case stands for one.
    public ITypeSymbol? Name { get; } = name;

    // Whether the declaration has a constructor of its own, which then decides who may add a case.
    public bool IsClosedByHand { get; } = isClosedByHand;
}

// One case: its parameters in order.
internal sealed class TermCase(INamedTypeSymbol symbol, IReadOnlyList<TermParameter> parameters)
{
    public INamedTypeSymbol Symbol { get; } = symbol;

    public IReadOnlyList<TermParameter> Parameters { get; } = parameters;

    public IEnumerable<TermParameter> Parts => Parameters.Where(parameter => parameter.IsPart);

    public TermParameter? Occurrence => Parameters.FirstOrDefault(parameter => parameter.Role == TermRole.Occurrence);

    public TermParameter? Binder => Parameters.FirstOrDefault(parameter => parameter.Role == TermRole.Binder);
}

// One parameter of a case and what it is for.
internal sealed class TermParameter(IParameterSymbol symbol, TermRole role, IReadOnlyList<string> scope)
{
    public string Property { get; } = symbol.Name;

    public ITypeSymbol Type { get; } = symbol.Type;

    public TermRole Role { get; } = role;

    // For a binder, the parts in which its name is bound.
    public IReadOnlyList<string> Scope { get; } = scope;

    public bool IsPart => Role is TermRole.Part or TermRole.Parts;
}

internal enum TermRole
{
    Constant,
    Part,
    Parts,
    Occurrence,
    Binder,
}
