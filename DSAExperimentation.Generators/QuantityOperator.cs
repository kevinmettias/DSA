using System.Collections.Generic;
using Microsoft.CodeAnalysis;

namespace DSAExperimentation.Generators;

// One operator that a relation gives. No kind on the left, or as the result, stands for a plain number.
internal sealed class QuantityOperator(INamedTypeSymbol? left, char symbol, INamedTypeSymbol right, INamedTypeSymbol? result)
{
    public INamedTypeSymbol? Left { get; } = left;

    public char Symbol { get; } = symbol;

    public INamedTypeSymbol Right { get; } = right;

    public INamedTypeSymbol? Result { get; } = result;

    // Both orders of the product, and the product divided by either factor.
    public static IEnumerable<QuantityOperator> Of(QuantityRelation relation)
    {
        yield return new(relation.Left, '*', relation.Right, relation.Product);
        yield return new(relation.Product, '/', relation.Right, relation.Left);
        if (!relation.IsSquare)
        {
            yield return new(relation.Right, '*', relation.Left, relation.Product);
            yield return new(relation.Product, '/', relation.Left, relation.Right);
        }
    }
}
