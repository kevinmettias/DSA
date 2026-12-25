using System.Collections.Generic;
using Microsoft.CodeAnalysis;

namespace DSAExperimentation.Generators;

// A kind of quantity as its marks describe it.
internal sealed class QuantityKind(INamedTypeSymbol symbol, IReadOnlyList<QuantityRelation> relations, SortedDictionary<string, int> powers)
{
    public INamedTypeSymbol Symbol { get; } = symbol;

    // The definition first, except for a base quantity, which has none.
    public IReadOnlyList<QuantityRelation> Relations { get; } = relations;

    // The powers of the base units, without the ones that are 0.
    public SortedDictionary<string, int> Powers { get; } = powers;
}

// Product = Left × Right, which is how all three marks are kept. No product stands for a plain number.
internal sealed class QuantityRelation(INamedTypeSymbol? product, INamedTypeSymbol left, INamedTypeSymbol right)
{
    public INamedTypeSymbol? Product { get; } = product;

    public INamedTypeSymbol Left { get; } = left;

    public INamedTypeSymbol Right { get; } = right;

    public bool IsSquare => SymbolEqualityComparer.Default.Equals(Left, Right);
}
