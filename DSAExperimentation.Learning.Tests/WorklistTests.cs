using System.Text.RegularExpressions;

namespace DSAExperimentation.Learning.Tests;

// The worklist holds open work only. It had grown to 416 KB with a tenth of it open, and every session that asked what to do
// next read the rest as well.
public sealed class WorklistTests
{
    private const int MostBytes = 40 * 1024;

    // An item, or a row of a table, that says of itself that it is finished.
    private static readonly Regex Finished = new(
        @"^(?:\s*- \*\*[^*]*\b(?:DONE|RETIRED|ANSWERED|MOVED)\b|\s*- \*\*[^*]+\*\*\s+(?:DONE|Done)\b|\|.*\bDONE\b)",
        RegexOptions.Multiline | RegexOptions.CultureInvariant);

    [Theory]
    [InlineData("- **L1. Time units — DONE** (`c632570f`).")]
    [InlineData("- **D4.** DONE (2026-12-24): documented.")]
    [InlineData("  - **B9, other lattices. ANSWERED** by the owner.")]
    [InlineData("| D6 | DONE | The baseline |")]
    public void Finished_AnItemThatSaysSo_IsFound(string line) => Assert.Matches(Finished, line);

    [Theory]
    [InlineData("- **L7. The most general form.** Left: LC 497.")]
    [InlineData("- **L6. A contract for every layer.** Its rest is open. Done for LC 208.")]
    public void Finished_AnItemWithSomethingLeft_IsNotFound(string line) => Assert.DoesNotMatch(Finished, line);

    [Fact]
    public void Worklist_HoldsOpenWorkOnly()
    {
        var path = Path.Combine(TestRepository.Root(), "IMPROVEMENT-WORKLIST.md");
        var text = File.ReadAllText(path);
        var finished = Finished.Matches(text).Select(match => match.Value.Trim()).ToList();

        Assert.True(
            finished.Count == 0,
            "Delete what is finished; the commit that finishes it is its record: " + string.Join("; ", finished));
        Assert.True(
            text.Length <= MostBytes,
            $"IMPROVEMENT-WORKLIST.md has {text.Length} characters and may have {MostBytes}. Shorten entries, or move a design "
            + "to IMPROVEMENT-WORKLIST-PROGRAM.md.");
    }
}
