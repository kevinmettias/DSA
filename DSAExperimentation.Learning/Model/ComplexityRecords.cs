using System.Reflection;
using System.Text.RegularExpressions;

namespace DSAExperimentation.Learning.Model;

// Every authored complexity record (O11), discovered as the curated relationships are: one class per
// slice in the Complexity namespace, each holding its records in a static All property, so a slice's
// file joins without a line here. The checks a test holds every record to live here too: a cost
// expression names only the functions O, log, min and max and the record's own variables, and every
// variable the record defines is used.
internal static class ComplexityRecords
{
    private const string ComplexityNamespace = "DSAExperimentation.Learning.Complexity";

    private const string ListMemberName = "All";

    private static readonly HashSet<string> FunctionNames = new(StringComparer.Ordinal) { "O", "log", "min", "max" };

    private static readonly Regex Identifier = new("[A-Za-z][A-Za-z0-9]*", RegexOptions.CultureInvariant);

    internal static IReadOnlyList<ComplexityRecord> All { get; } = Discover();

    // The record for one strategy, or null when it has none.
    internal static ComplexityRecord? Of(Type solution, string method) =>
        All.SingleOrDefault(record => record.Solution == solution && string.Equals(record.Method, method, StringComparison.Ordinal));

    // The names a record's cost expressions use that it does not define.
    internal static IReadOnlyList<string> UndefinedVariablesOf(ComplexityRecord record)
    {
        var defined = record.Variables.Select(variable => variable.Name).ToHashSet(StringComparer.Ordinal);

        return [.. NamesUsedBy(record).Where(name => !defined.Contains(name)).Order(StringComparer.Ordinal)];
    }

    // The variables a record defines that none of its cost expressions uses.
    internal static IReadOnlyList<string> UnusedVariablesOf(ComplexityRecord record)
    {
        var used = NamesUsedBy(record);

        return [.. record.Variables.Select(variable => variable.Name).Where(name => !used.Contains(name))];
    }

    private static HashSet<string> NamesUsedBy(ComplexityRecord record) =>
        record.CostExpressions
            .SelectMany(expression => Identifier.Matches(expression).Select(match => match.Value))
            .Where(name => !FunctionNames.Contains(name))
            .ToHashSet(StringComparer.Ordinal);

    private static IReadOnlyList<ComplexityRecord> Discover() =>
        typeof(ComplexityRecords).Assembly.GetTypes()
            .Where(type => type is { IsAbstract: true, IsSealed: true } && type.Namespace == ComplexityNamespace)
            .SelectMany(RecordsOf)
            .OrderBy(record => record.Solution.FullName, StringComparer.Ordinal)
            .ThenBy(record => record.Method, StringComparer.Ordinal)
            .ToList();

    private static IEnumerable<ComplexityRecord> RecordsOf(Type slice) =>
        (IEnumerable<ComplexityRecord>)slice
            .GetProperty(ListMemberName, BindingFlags.Static | BindingFlags.NonPublic | BindingFlags.Public)!
            .GetValue(null)!;
}
