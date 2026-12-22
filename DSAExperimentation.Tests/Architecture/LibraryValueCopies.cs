using System.Text.RegularExpressions;
using DSAExperimentation.Domain.Mathematics.Algebra.Notation;
using Microsoft.CodeAnalysis;

namespace DSAExperimentation.Tests.Architecture;

// ARCHITECTURE.md section 17.5's one source per fact: every arm, the baseline among them, reads a value
// the library already states rather than copying it. The shared values are the public constants of the
// library and of the LeetCode tier's root, the conventions project (LeetCodeModulus.Value). A copy is a
// constant declared in a problem's folder, or in the benchmark harness that measures it, whose
// value equals one.
//
// Small numbers and single characters mean many things - a 2 is a halving factor in one file and a
// pair in the next - so for those the copy's name must also share a word with the shared constant's
// name or its type's. A larger number, a fraction or a string is distinctive enough on its value. The
// words compared skip the ones that name a role rather than a subject, such as Size or Count, and
// ignore a plural's s. An enum member is neither a copy nor a source: its number is how the enum is
// encoded, not a value anyone reads for itself. In the harness a power of ten is most often a
// workload's size or the bound its values are drawn under, so there it needs a shared word too.
internal static class LibraryValueCopies
{
    private const string SolutionNamespace = "DSAExperimentation.LeetCode.Solutions";
    private const string HarnessNamespace = "DSAExperimentation.Benchmarks";
    private const string ConventionsNamespace = "DSAExperimentation.LeetCode";

    // Integers this far from zero are taken to mean one thing; nearer ones need a shared word too.
    private const decimal LargestCommonMagnitude = 10;

    private static readonly Regex WordPattern = new("[A-Z]+(?![a-z])|[A-Z]?[a-z]+|[0-9]+");

    private static readonly HashSet<string> RoleWords =
        new(["value", "size", "count", "factor", "max", "min", "limit", "default", "first", "last", "index", "length", "number", "no", "smallest", "largest"], StringComparer.Ordinal);

    // Each copy of a shared value in the solutions, with the shared constant it copies, both by
    // their full names.
    public static IReadOnlyList<Copy> In(
        Compilation framework, Compilation conventions, Compilation solutions)
        => CopiesAmong(
            ConstantsIn(solutions).Where(IsProblemLocal),
            SharedConstants(framework, conventions),
            IsDistinctive);

    // Each copy of a shared value in the benchmark harness, the measured folders
    // RepositoryCompilation compiles, where a power of ten counts only with a shared word.
    public static IReadOnlyList<Copy> InHarness(
        Compilation framework, Compilation conventions, Compilation benchmarks)
        => CopiesAmong(
            ConstantsIn(benchmarks).Where(IsHarness),
            SharedConstants(framework, conventions),
            IsDistinctiveInHarness);

    private static List<IFieldSymbol> SharedConstants(
        Compilation framework, Compilation conventions)
        => [.. ConstantsIn(framework).Where(RepositoryTiers.IsLibrary)
            .Concat(ConstantsIn(conventions).Where(IsTierRoot))
            .Where(IsVisibleEverywhere)];

    private static List<Copy> CopiesAmong(
        IEnumerable<IFieldSymbol> candidates,
        List<IFieldSymbol> shared,
        Func<object, bool> isDistinctive)
        => [.. candidates
            .SelectMany(copy => shared
                .Where(source => IsCopy(copy, source, isDistinctive))
                .Select(source => new Copy(Describe(copy), Describe(source))))
            .OrderBy(copy => copy.Name, StringComparer.Ordinal)];

    private static IEnumerable<IFieldSymbol> ConstantsIn(Compilation compilation)
        => TypesIn(compilation.Assembly.GlobalNamespace)
            .SelectMany(type => type.GetMembers().OfType<IFieldSymbol>())
            .Where(field => field is { IsConst: true, HasConstantValue: true, ContainingType.TypeKind: not TypeKind.Enum });

    private static IEnumerable<INamedTypeSymbol> TypesIn(INamespaceOrTypeSymbol container)
        => container.GetMembers().SelectMany(TypesDeclaredBy);

    private static IEnumerable<INamedTypeSymbol> TypesDeclaredBy(ISymbol member)
        => member switch
        {
            INamespaceSymbol space => TypesIn(space),
            INamedTypeSymbol type => TypesIn(type).Prepend(type),
            _ => Enumerable.Empty<INamedTypeSymbol>(),
        };

    private static bool IsTierRoot(IFieldSymbol field) => NamespaceOf(field) == ConventionsNamespace;

    private static bool IsProblemLocal(IFieldSymbol field) => NamespaceOf(field).StartsWith($"{SolutionNamespace}.", StringComparison.Ordinal);

    private static bool IsHarness(IFieldSymbol field)
        => NamespaceOf(field).StartsWith($"{HarnessNamespace}.", StringComparison.Ordinal);

    private static string NamespaceOf(ISymbol symbol) => symbol.ContainingNamespace?.ToDisplayString() ?? string.Empty;

    // An arm can read only what is public all the way out.
    private static bool IsVisibleEverywhere(IFieldSymbol field)
    {
        for (ISymbol? at = field; at is not null and not INamespaceSymbol; at = at.ContainingSymbol)
        {
            if (at.DeclaredAccessibility != Accessibility.Public)
            {
                return false;
            }
        }

        return true;
    }

    private static bool IsCopy(
        IFieldSymbol copy, IFieldSymbol source, Func<object, bool> isDistinctive)
    {
        var value = Normalized(copy.ConstantValue);

        if (value is null || !value.Equals(Normalized(source.ConstantValue)))
        {
            return false;
        }

        return isDistinctive(value) || HasSubjectWordInCommon(copy, source);
    }

    // Integers compare across their widths, so an int copy of a long constant is still a copy.
    private static object? Normalized(object? value)
        => value switch
        {
            sbyte or byte or short or ushort or int or uint or long or ulong => Convert.ToDecimal(value, System.Globalization.CultureInfo.InvariantCulture),
            float single => (double)single,
            double or string or char => value,
            _ => null,
        };

    private static bool IsDistinctive(object value)
        => value switch
        {
            decimal integer => Math.Abs(integer) > LargestCommonMagnitude,
            char => false,
            _ => true,
        };

    private static bool IsDistinctiveInHarness(object value)
        => IsDistinctive(value) && !(value is decimal integer && IsPowerOfTen(Math.Abs(integer)));

    private static bool IsPowerOfTen(decimal magnitude)
    {
        while (magnitude > 1 && magnitude % DecimalDigits.Size == 0)
        {
            magnitude /= DecimalDigits.Size;
        }

        return magnitude == 1;
    }

    private static bool HasSubjectWordInCommon(IFieldSymbol copy, IFieldSymbol source)
    {
        var sourceWords = SubjectWords(source.Name).Concat(SubjectWords(source.ContainingType.Name)).ToHashSet(StringComparer.Ordinal);

        return SubjectWords(copy.Name).Any(sourceWords.Contains);
    }

    private static IEnumerable<string> SubjectWords(string name)
        => WordPattern.Matches(name)
            .Select(match => Singular(match.Value.ToLowerInvariant()))
            .Where(word => !RoleWords.Contains(word));

    private static string Singular(string word)
    {
        if (word.Length > 3 && word.EndsWith('s'))
        {
            return word[..^1];
        }

        return word;
    }

    private static string Describe(ISymbol symbol) => symbol.ToDisplayString(SymbolDisplayFormat.CSharpErrorMessageFormat);

    // One problem's constant, and the shared constant whose value it repeats.
    public sealed record Copy(string Name, string Source);
}
