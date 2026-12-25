using System.Collections.Generic;
using System.Linq;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp.Syntax;

namespace DSAExperimentation.Generators;

// Reads the marks and does the arithmetic of the units. The first mark of a kind defines it and gives its unit. Every other
// mark has to come out at the same unit, and no two kinds may be multiplied or divided into two different ones.
internal sealed class QuantityKindReader
{
    private const string Category = "Quantities";

    private static readonly DiagnosticDescriptor Kind = new(
        "DSAQTY001", "The kind of quantity cannot be described", "{0} is marked as a kind of quantity, but {1}", Category, DiagnosticSeverity.Error, true);

    private static readonly DiagnosticDescriptor Units = new(
        "DSAQTY002", "The units of the relation do not agree", "{0} cannot be {1} times {2}: its unit is {3} and theirs make {4}", Category, DiagnosticSeverity.Error, true);

    private static readonly DiagnosticDescriptor Ambiguous = new(
        "DSAQTY003", "Two kinds make two different ones", "{0} {1} {2} would be both {3} and {4}", Category, DiagnosticSeverity.Error, true);

    private readonly Dictionary<INamedTypeSymbol, SortedDictionary<string, int>?> _powers = new(SymbolEqualityComparer.Default);

    public List<Diagnostic> Problems { get; } = [];

    public IReadOnlyList<QuantityKind> Read(IReadOnlyList<INamedTypeSymbol> symbols)
    {
        var kinds = new List<QuantityKind>();
        var bases = new Dictionary<string, INamedTypeSymbol>();
        foreach (var symbol in symbols)
        {
            var relations = RelationsOf(symbol).ToList();
            if (!IsPartialStruct(symbol) || symbol.IsGenericType || symbol.ContainingType is not null)
            {
                Report(Kind, symbol, symbol.Name, "it is not a partial struct of its own without type parameters");
            }

            if (BaseUnitOf(symbol) is { } unit)
            {
                if (bases.TryGetValue(unit, out var other))
                {
                    Report(Kind, symbol, symbol.Name, $"{other.Name} has the unit {unit} already");
                }

                bases[unit] = symbol;
            }

            if (PowersOf(symbol) is { } powers)
            {
                kinds.Add(new(symbol, relations, powers));
            }
            else
            {
                Report(Kind, symbol, symbol.Name, "its first mark does not lead back to base quantities");
            }
        }

        if (Problems.Count == 0)
        {
            CheckUnits(kinds);
            CheckResults(kinds);
        }

        return kinds;
    }

    public static string? BaseUnitOf(INamedTypeSymbol symbol) => symbol.GetAttributes()
        .Where(mark => mark.AttributeClass?.ToDisplayString() == QuantityMarks.Base)
        .Select(mark => mark.ConstructorArguments[0].Value as string).FirstOrDefault();

    // A kind of another assembly is read from its marks in the same way.
    private static IEnumerable<QuantityRelation> RelationsOf(INamedTypeSymbol symbol)
    {
        foreach (var mark in symbol.GetAttributes().Select(attribute => attribute.AttributeClass).OfType<INamedTypeSymbol>())
        {
            var operands = mark.TypeArguments.OfType<INamedTypeSymbol>().ToList();
            if (operands.Count == 0 || operands.Count != mark.TypeArguments.Length)
            {
                continue;
            }

            switch (mark.ContainingNamespace.ToDisplayString() + "." + mark.MetadataName)
            {
                case QuantityMarks.Product:
                    yield return new(symbol, operands[0], operands[1]);
                    break;
                case QuantityMarks.Quotient:
                    yield return new(operands[0], symbol, operands[1]);
                    break;
                case QuantityMarks.Reciprocal:
                    yield return new(null, symbol, operands[0]);
                    break;
            }
        }
    }

    private static bool IsPartialStruct(INamedTypeSymbol symbol) =>
        symbol.TypeKind == TypeKind.Struct
        && symbol.DeclaringSyntaxReferences.Select(reference => reference.GetSyntax()).OfType<TypeDeclarationSyntax>()
            .Any(part => part.Modifiers.Any(modifier => modifier.Text == "partial"));

    // The powers of the base units in a kind, or null when its definition goes round in a circle or names something else.
    private SortedDictionary<string, int>? PowersOf(INamedTypeSymbol symbol)
    {
        if (_powers.TryGetValue(symbol, out var known))
        {
            return known;
        }

        _powers[symbol] = null;
        if (BaseUnitOf(symbol) is { } unit)
        {
            return _powers[symbol] = new(System.StringComparer.Ordinal) { [unit] = 1 };
        }

        if (RelationsOf(symbol).FirstOrDefault() is not { } definition)
        {
            return null;
        }

        // The kind is the product, or it is the left factor of a quotient or a reciprocal.
        var right = PowersOf(definition.Right);
        if (SymbolEqualityComparer.Default.Equals(definition.Product, symbol))
        {
            return _powers[symbol] = PowersOf(definition.Left) is { } left && right is not null ? Combine(left, right, 1) : null;
        }

        var dividend = definition.Product is null ? new(System.StringComparer.Ordinal) : PowersOf(definition.Product);
        return _powers[symbol] = dividend is not null && right is not null ? Combine(dividend, right, -1) : null;
    }

    private static SortedDictionary<string, int> Combine(SortedDictionary<string, int> left, SortedDictionary<string, int> right, int sign)
    {
        var powers = new SortedDictionary<string, int>(left, System.StringComparer.Ordinal);
        foreach (var factor in right)
        {
            powers.TryGetValue(factor.Key, out var power);
            powers[factor.Key] = power + (sign * factor.Value);
            if (powers[factor.Key] == 0)
            {
                powers.Remove(factor.Key);
            }
        }

        return powers;
    }

    private void CheckUnits(List<QuantityKind> kinds)
    {
        foreach (var kind in kinds)
        {
            foreach (var relation in kind.Relations)
            {
                var (left, right) = (PowersOf(relation.Left), PowersOf(relation.Right));
                var whole = relation.Product is null ? new(System.StringComparer.Ordinal) : PowersOf(relation.Product);
                if (left is null || right is null || whole is null)
                {
                    Report(Kind, kind.Symbol, kind.Symbol.Name, "one of its marks names something that is not a kind of quantity");
                }
                else if (!Combine(left, right, 1).SequenceEqual(whole))
                {
                    Report(Units, kind.Symbol, relation.Product?.Name ?? "A number", relation.Left.Name, relation.Right.Name,
                        QuantityKindText.UnitOf(whole), QuantityKindText.UnitOf(Combine(left, right, 1)));
                }
            }
        }
    }

    private void CheckResults(List<QuantityKind> kinds)
    {
        var results = new Dictionary<string, INamedTypeSymbol?>();
        foreach (var kind in kinds)
        {
            foreach (var step in kind.Relations.SelectMany(QuantityOperator.Of))
            {
                var key = $"{step.Left?.ToDisplayString()} {step.Symbol} {step.Right.ToDisplayString()}";
                if (!results.TryGetValue(key, out var other))
                {
                    results[key] = step.Result;
                }
                else if (!SymbolEqualityComparer.Default.Equals(other, step.Result))
                {
                    Report(Ambiguous, kind.Symbol, step.Left?.Name ?? "A number", step.Symbol == '*' ? "times" : "over", step.Right.Name,
                        other?.Name ?? "a number", step.Result?.Name ?? "a number");
                }
            }
        }
    }

    private void Report(DiagnosticDescriptor descriptor, ISymbol at, params object[] arguments) =>
        Problems.Add(Diagnostic.Create(descriptor, at.Locations.FirstOrDefault(), arguments));
}
