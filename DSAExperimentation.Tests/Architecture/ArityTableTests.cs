using System.Text.RegularExpressions;

using DSAExperimentation.DataStructures;

namespace DSAExperimentation.Tests.Architecture;

// Keeps ARCHITECTURE.md section 3.4's arity inventory (AR1, owner 2026-12-06) a maintained reference
// rather than a snapshot: every type the table's first column names must be a type the library
// declares, so renaming or removing a witness fails here instead of leaving its row stale. The table's
// facts themselves are prose the survey checked; this holds its names, its shape, and that every
// property column says something.
public sealed partial class ArityTableTests
{
    private const string Document = "ARCHITECTURE.md";

    private const string SectionHeading = "### 3.4 Arity";

    private const int PropertyColumns = 10;

    // Fewer rows than this means the parse lost the table, not that the inventory shrank: it had 12
    // when this test was written.
    private const int ExpectedRowsAtLeast = 10;

    [GeneratedRegex("`([A-Za-z][A-Za-z0-9]*)`")]
    private static partial Regex BacktickedName();

    [Fact]
    public void EveryWitnessTheTableNames_IsALibraryType()
    {
        var libraryTypes = typeof(AlgorithmConstants).Assembly.GetTypes()
            .Select(type => type.Name.Split('`')[0])
            .ToHashSet(StringComparer.Ordinal);

        var unknown = InventoryRows()
            .SelectMany(row => BacktickedName().Matches(row[0]).Select(match => match.Groups[1].Value))
            .Where(name => !libraryTypes.Contains(name))
            .Distinct(StringComparer.Ordinal)
            .ToList();

        Assert.True(unknown.Count == 0, $"Section 3.4 names types the library does not declare: {string.Join(", ", unknown)}");
    }

    [Fact]
    public void EveryRow_FillsEveryPropertyColumn()
    {
        var rows = InventoryRows();

        Assert.True(rows.Count >= ExpectedRowsAtLeast, $"{rows.Count} inventory rows parsed.");
        Assert.All(rows, row =>
        {
            Assert.Equal(PropertyColumns + 1, row.Count);
            Assert.All(row, cell => Assert.False(string.IsNullOrWhiteSpace(cell), $"An empty cell in: {string.Join(" | ", row)}"));
            Assert.Matches(BacktickedName(), row[0]);
        });
    }

    // The inventory table's body rows, each split into its cells: the table in section 3.4 whose
    // header starts with "Structure and witnesses".
    private static IReadOnlyList<IReadOnlyList<string>> InventoryRows()
    {
        var lines = File.ReadAllLines(Path.Combine(RepositoryFiles.Root(), Document));
        var start = Array.FindIndex(lines, line => line.StartsWith(SectionHeading, StringComparison.Ordinal));

        Assert.True(start >= 0, $"{Document} has no section starting '{SectionHeading}'.");

        var section = lines.Skip(start + 1).TakeWhile(line => !line.StartsWith("#", StringComparison.Ordinal)).ToList();
        var header = section.FindIndex(line => line.StartsWith("| Structure and witnesses |", StringComparison.Ordinal));

        Assert.True(header >= 0, "Section 3.4 has no inventory table.");

        return [.. section.Skip(header + 2)
            .TakeWhile(line => line.StartsWith('|'))
            .Select(line => (IReadOnlyList<string>)line.Trim('|').Split(" | ").Select(cell => cell.Trim()).ToList())];
    }
}
