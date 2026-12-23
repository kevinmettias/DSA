using System.Text.Json;
using System.Text.RegularExpressions;

namespace DSAExperimentation.Learning.Documentation;

// The field-coverage report: audits from the checked-in canonical outlines into the inventory and
// refuses a silent complete claim while any field, objective, candidate or outline item remains open.
internal static class FieldCoverageReport
{
    public static int Write(string root)
    {
        using var document = JsonDocument.Parse(File.ReadAllText(Path.Combine(root, "FIELD-COVERAGE.json")));
        var entry = document.RootElement;
        using var outlineDocument = JsonDocument.Parse(File.ReadAllText(Path.Combine(root, "COVERAGE-OUTLINES.json")));
        var outlines = outlineDocument.RootElement;
        var claim = entry.GetProperty("claim").GetString() ?? "unknown";
        var fields = entry.GetProperty("fields").EnumerateArray().ToList();
        var objectives = entry.GetProperty("objectives").EnumerateArray().ToList();
        var openFields = fields
            .Where(field => field.GetProperty("status").GetString() != "covered")
            .ToList();
        var recordedObjectives = objectives
            .Where(objective => objective.GetProperty("status").GetString() is "partial" or "recorded" or "deferred")
            .ToList();
        var secondaryCandidates = entry.TryGetProperty("secondaryCandidates", out var secondary)
            ? secondary.EnumerateArray().ToList()
            : [];
        var openSecondary = secondaryCandidates
            .Where(candidate => candidate.GetProperty("status").GetString() is not ("implemented" or "covered" or "out-of-scope"))
            .ToList();

        var outlineItems = outlines.GetProperty("fields").EnumerateObject()
            .SelectMany(field => field.Value.GetProperty("items").EnumerateArray()
                .Select(item => (Group: field.Name, Item: item)))
            .Concat(outlines.GetProperty("subjects").EnumerateObject()
                .SelectMany(subject => subject.Value.GetProperty("items").EnumerateArray()
                    .Select(item => (Group: subject.Name, Item: item))))
            .ToList();

        var allowedOutlineStatuses = new HashSet<string>(StringComparer.Ordinal)
        {
            "covered", "witnessed", "partial", "missing", "deferred", "out-of-scope",
        };
        var unknownOutline = outlineItems
            .Where(entryItem => !allowedOutlineStatuses.Contains(entryItem.Item.GetProperty("status").GetString() ?? string.Empty))
            .ToList();
        if (unknownOutline.Count > 0)
        {
            foreach (var (group, item) in unknownOutline)
            {
                Console.Error.WriteLine(
                    $"Invalid outline disposition: {group}/{item.GetProperty("id").GetString()} "
                    + $"[{item.GetProperty("status").GetString()}]");
            }

            return 2;
        }

        var auditErrors = new List<string>();
        foreach (var (group, item) in outlineItems)
        {
            var status = item.GetProperty("status").GetString();
            if (status is not ("covered" or "witnessed"))
            {
                continue;
            }

            var evidence = item.GetProperty("evidence").EnumerateArray()
                .Select(value => value.GetString() ?? string.Empty)
                .Where(value => !string.IsNullOrWhiteSpace(value))
                .ToList();
            var tests = item.GetProperty("tests").EnumerateArray()
                .Select(value => value.GetString() ?? string.Empty)
                .Where(value => !string.IsNullOrWhiteSpace(value))
                .ToList();
            var symbol = item.GetProperty("symbol").GetString() ?? string.Empty;
            var testSymbol = item.GetProperty("testSymbol").GetString() ?? string.Empty;
            if (!EvidenceContains(root, evidence, symbol))
            {
                auditErrors.Add($"{group}/{item.GetProperty("id").GetString()}: source symbol '{symbol}' not found");
            }

            if (!EvidenceContains(root, tests, testSymbol) || !TestsContainXUnit(root, tests))
            {
                auditErrors.Add($"{group}/{item.GetProperty("id").GetString()}: test symbol '{testSymbol}' or xUnit test not found");
            }
        }

        if (auditErrors.Count > 0)
        {
            foreach (var error in auditErrors)
            {
                Console.Error.WriteLine($"Outline audit failed: {error}");
            }

            return 2;
        }

        var openOutline = outlineItems
            .Where(entryItem => entryItem.Item.GetProperty("status").GetString() is "witnessed" or "partial" or "missing" or "deferred")
            .ToList();
        var outOfScope = outlineItems
            .Where(entryItem => entryItem.Item.GetProperty("status").GetString() == "out-of-scope")
            .ToList();

        Console.WriteLine($"Field coverage claim: {claim}");
        Console.WriteLine($"Fields: {fields.Count} total, {openFields.Count} not covered");
        Console.WriteLine($"Objectives: {objectives.Count} total, {recordedObjectives.Count} open");
        Console.WriteLine($"Secondary candidates: {secondaryCandidates.Count} total, {openSecondary.Count} open");
        var coveredOutline = outlineItems.Count(entryItem => entryItem.Item.GetProperty("status").GetString() == "covered");
        var witnessedOutline = outlineItems.Count(entryItem => entryItem.Item.GetProperty("status").GetString() == "witnessed");
        var deferredOutline = outlineItems.Count(entryItem => entryItem.Item.GetProperty("status").GetString() == "deferred");
        var invalidOutline = outlineItems.Count(entryItem =>
            entryItem.Item.GetProperty("status").GetString() is "partial" or "missing" or null);
        Console.WriteLine(
            $"Canonical outline: {outlineItems.Count} items — {coveredOutline} covered, {witnessedOutline} witnessed, "
            + $"{deferredOutline} deferred, {outOfScope.Count} out-of-scope, {invalidOutline} partial/missing "
            + $"({openOutline.Count} open)");

        foreach (var field in openFields)
        {
            Console.WriteLine(
                $"  FIELD {field.GetProperty("id").GetString()} [{field.GetProperty("status").GetString()}]: "
                + field.GetProperty("notes").GetString());
        }

        foreach (var objective in recordedObjectives)
        {
            Console.WriteLine(
                $"  OBJECTIVE {objective.GetProperty("source").GetString()} [{objective.GetProperty("status").GetString()}]");
        }

        foreach (var candidate in openSecondary)
        {
            Console.WriteLine(
                $"  CANDIDATE {candidate.GetProperty("id").GetString()} [{candidate.GetProperty("status").GetString()}]");
        }

        foreach (var (group, item) in openOutline)
        {
            Console.WriteLine(
                $"  OUTLINE {group}/{item.GetProperty("id").GetString()} [{item.GetProperty("status").GetString()}]: "
                + item.GetProperty("notes").GetString());
        }

        foreach (var (group, item) in outOfScope)
        {
            Console.WriteLine(
                $"  OUT-OF-SCOPE {group}/{item.GetProperty("id").GetString()}: "
                + item.GetProperty("notes").GetString());
        }

        if (claim == "complete"
            && (openFields.Count > 0 || recordedObjectives.Count > 0 || openSecondary.Count > 0
                || openOutline.Count > 0))
        {
            Console.Error.WriteLine(
                "Invalid inventory: claim complete while fields, objectives, candidates or outline items remain open.");
            return 2;
        }

        if (claim == "partial"
            && openFields.Count == 0 && recordedObjectives.Count == 0 && openSecondary.Count == 0
                && openOutline.Count == 0)
        {
            Console.Error.WriteLine(
                "Invalid inventory: claim partial but no open field, objective, candidate or outline item remains.");
            return 2;
        }

        return claim == "complete" ? 0 : 1;
    }

    private static bool EvidenceContains(string root, IReadOnlyList<string> paths, string symbol)
    {
        if (string.IsNullOrWhiteSpace(symbol))
        {
            return false;
        }

        foreach (var text in EvidenceTexts(root, paths))
        {
            if (Regex.IsMatch(text, $@"\b{Regex.Escape(symbol)}\b", RegexOptions.CultureInvariant))
            {
                return true;
            }
        }

        return false;
    }

    private static bool TestsContainXUnit(string root, IReadOnlyList<string> paths)
    {
        return EvidenceTexts(root, paths)
            .Any(text => Regex.IsMatch(text, @"\[(?:Fact|Theory)", RegexOptions.CultureInvariant));
    }

    private static IEnumerable<string> EvidenceTexts(string root, IReadOnlyList<string> paths)
    {
        foreach (var path in paths)
        {
            var full = Path.Combine(root, path);
            var files = File.Exists(full)
                ? [full]
                : Directory.Exists(full)
                    ? Directory.EnumerateFiles(full, "*.cs", SearchOption.AllDirectories)
                        .Where(file => !file.Contains($"{Path.DirectorySeparatorChar}bin{Path.DirectorySeparatorChar}")
                            && !file.Contains($"{Path.DirectorySeparatorChar}obj{Path.DirectorySeparatorChar}"))
                    : [];
            foreach (var file in files)
            {
                yield return File.ReadAllText(file);
            }
        }
    }
}
