using System.Text.Json;
using System.Text.RegularExpressions;

namespace DSAExperimentation.Learning.Documentation;

// The field-coverage report: the recorded worklist requirements are the source of truth. It audits
// requirement text back to IMPROVEMENT-WORKLIST.md, requirement/outline evidence to concrete source
// and test symbols, and refuses a complete claim while any field, objective, candidate, outline item
// or worklist requirement remains open.
internal static class FieldCoverageReport
{
    private static readonly HashSet<string> RequirementStatuses = new(StringComparer.Ordinal)
    {
        "covered", "witnessed", "partial", "missing", "deferred", "out-of-scope", "context",
    };

    private static readonly HashSet<string> OutlineStatuses = new(StringComparer.Ordinal)
    {
        "covered", "witnessed", "partial", "missing", "deferred", "out-of-scope",
    };

    public static int Write(string root)
    {
        using var document = JsonDocument.Parse(File.ReadAllText(Path.Combine(root, "FIELD-COVERAGE.json")));
        var entry = document.RootElement;
        using var outlineDocument = JsonDocument.Parse(File.ReadAllText(Path.Combine(root, "COVERAGE-OUTLINES.json")));
        var outlines = outlineDocument.RootElement;
        using var requirementDocument = JsonDocument.Parse(File.ReadAllText(Path.Combine(root, "WORKLIST-REQUIREMENTS.json")));
        var requirementRoot = requirementDocument.RootElement;
        var claim = entry.GetProperty("claim").GetString() ?? "unknown";
        var fields = entry.GetProperty("fields").EnumerateArray().ToList();
        var objectives = entry.GetProperty("objectives").EnumerateArray().ToList();
        var openFields = fields.Where(field => field.GetProperty("status").GetString() != "covered").ToList();
        var recordedObjectives = objectives
            .Where(objective => objective.GetProperty("status").GetString() is "partial" or "recorded" or "deferred")
            .ToList();
        var secondaryCandidates = entry.TryGetProperty("secondaryCandidates", out var secondary)
            ? secondary.EnumerateArray().ToList()
            : [];
        var openSecondary = secondaryCandidates
            .Where(candidate => candidate.GetProperty("status").GetString() is not ("implemented" or "covered" or "out-of-scope"))
            .ToList();

        var worklist = WorklistObjectives(root);
        var requirementObjectives = requirementRoot.GetProperty("objectives").EnumerateArray().ToList();
        if (worklist.Count != requirementObjectives.Count
            || !worklist.Keys.Order().SequenceEqual(requirementObjectives.Select(item => item.GetProperty("title").GetString() ?? string.Empty).Order()))
        {
            Console.Error.WriteLine("Invalid worklist requirements: objective titles do not match IMPROVEMENT-WORKLIST.md.");
            return 2;
        }

        var objectiveStatusByTitle = objectives.ToDictionary(
            objective => objective.GetProperty("source").GetString() ?? string.Empty,
            objective => objective.GetProperty("status").GetString() ?? string.Empty,
            StringComparer.Ordinal);

        var requirementRows = new List<(string Title, JsonElement Requirement)>();
        var requirementErrors = new List<string>();
        foreach (var objective in requirementObjectives)
        {
            var title = objective.GetProperty("title").GetString() ?? string.Empty;
            if (!worklist.TryGetValue(title, out var normalizedLine))
            {
                requirementErrors.Add($"requirement objective not in worklist: {title}");
                continue;
            }

            var requirements = objective.GetProperty("requirements").EnumerateArray().ToList();
            if (requirements.Count == 0)
            {
                requirementErrors.Add($"{title}: no requirements");
            }

            var statuses = new List<string>();
            foreach (var requirement in requirements)
            {
                var id = requirement.GetProperty("id").GetString() ?? "(unnamed)";
                var status = requirement.GetProperty("status").GetString() ?? string.Empty;
                var sourceText = requirement.GetProperty("sourceText").GetString() ?? string.Empty;
                var notes = requirement.GetProperty("notes").GetString() ?? string.Empty;
                var normalizedSource = Normalize(sourceText);
                requirementRows.Add((title, requirement));
                statuses.Add(status);
                if (!RequirementStatuses.Contains(status))
                {
                    requirementErrors.Add($"{title}/{id}: unknown status '{status}'");
                }

                if (string.IsNullOrWhiteSpace(notes))
                {
                    requirementErrors.Add($"{title}/{id}: missing notes");
                }

                if (normalizedSource.Length == 0 || !normalizedLine.Contains(normalizedSource, StringComparison.Ordinal))
                {
                    requirementErrors.Add($"{title}/{id}: sourceText is not verbatim in the worklist objective");
                }

                if (status is "covered" or "witnessed")
                {
                    if (!ValidateEvidenceAndTests(root, requirement, $"{title}/{id}", requirementErrors))
                    {
                        // Error details were appended by the helper.
                    }
                }
            }

            var derived = statuses.Any(status => status is "missing" or "partial")
                ? "partial"
                : statuses.Any(status => status is "witnessed" or "deferred")
                    ? "partial"
                    : statuses.All(status => status is "covered" or "out-of-scope" or "context")
                        ? "implemented"
                        : "partial";
            if (!objectiveStatusByTitle.TryGetValue(title, out var stored) || stored != derived)
            {
                requirementErrors.Add($"{title}: objective status '{stored}' disagrees with requirements-derived '{derived}'");
            }
        }

        if (requirementErrors.Count > 0)
        {
            foreach (var error in requirementErrors)
            {
                Console.Error.WriteLine($"Worklist requirement audit failed: {error}");
            }

            return 2;
        }

        var outlineItems = outlines.GetProperty("fields").EnumerateObject()
            .SelectMany(field => field.Value.GetProperty("items").EnumerateArray().Select(item => (Group: field.Name, Item: item)))
            .Concat(outlines.GetProperty("subjects").EnumerateObject()
                .SelectMany(subject => subject.Value.GetProperty("items").EnumerateArray().Select(item => (Group: subject.Name, Item: item))))
            .ToList();

        var unknownOutline = outlineItems
            .Where(entryItem => !OutlineStatuses.Contains(entryItem.Item.GetProperty("status").GetString() ?? string.Empty))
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
            if (status is "covered" or "witnessed")
            {
                ValidateEvidenceAndTests(root, item, $"{group}/{item.GetProperty("id").GetString()}", auditErrors);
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

        var openRequirements = requirementRows
            .Where(row => row.Requirement.GetProperty("status").GetString() is "witnessed" or "partial" or "missing" or "deferred")
            .ToList();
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
        Console.WriteLine(
            $"Worklist requirements: {requirementRows.Count} total, {openRequirements.Count} open "
            + $"(source: IMPROVEMENT-WORKLIST.md)");
        var coveredOutline = outlineItems.Count(entryItem => entryItem.Item.GetProperty("status").GetString() == "covered");
        var witnessedOutline = outlineItems.Count(entryItem => entryItem.Item.GetProperty("status").GetString() == "witnessed");
        var deferredOutline = outlineItems.Count(entryItem => entryItem.Item.GetProperty("status").GetString() == "deferred");
        var partialOutline = outlineItems.Count(entryItem => entryItem.Item.GetProperty("status").GetString() is "partial" or "missing");
        Console.WriteLine(
            $"Canonical outline: {outlineItems.Count} items — {coveredOutline} covered, {witnessedOutline} witnessed, "
            + $"{deferredOutline} deferred, {partialOutline} partial/missing, {outOfScope.Count} out-of-scope "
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

        foreach (var (title, requirement) in openRequirements)
        {
            Console.WriteLine(
                $"  REQUIREMENT {requirement.GetProperty("id").GetString()} "
                + $"[{requirement.GetProperty("status").GetString()}] {title}: "
                + $"{requirement.GetProperty("sourceText").GetString()} — "
                + requirement.GetProperty("notes").GetString());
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

        var anyOpen = openFields.Count > 0 || recordedObjectives.Count > 0 || openSecondary.Count > 0
            || openRequirements.Count > 0 || openOutline.Count > 0;
        if (claim == "complete" && anyOpen)
        {
            Console.Error.WriteLine(
                "Invalid inventory: claim complete while fields, objectives, candidates, requirements or outline items remain open.");
            return 2;
        }

        if (claim == "partial" && !anyOpen)
        {
            Console.Error.WriteLine(
                "Invalid inventory: claim partial but no open field, objective, candidate, requirement or outline item remains.");
            return 2;
        }

        return claim == "complete" ? 0 : 1;
    }

    private static Dictionary<string, string> WorklistObjectives(string root)
    {
        var pattern = new Regex(@"^\*\*(?<title>[^*]+?)\s+\(recorded [0-9-]+", RegexOptions.CultureInvariant);
        var result = new Dictionary<string, string>(StringComparer.Ordinal);
        foreach (var line in File.ReadLines(Path.Combine(root, "IMPROVEMENT-WORKLIST.md")))
        {
            var match = pattern.Match(line);
            if (match.Success)
            {
                result[match.Groups["title"].Value.Trim()] = Normalize(line);
            }
        }

        return result;
    }

    private static string Normalize(string text) =>
        Regex.Replace(text.Replace("**", string.Empty), @"\s+", " ").Trim();

    private static bool ValidateEvidenceAndTests(
        string root, JsonElement entry, string label, List<string> errors)
    {
        var evidence = entry.GetProperty("evidence").EnumerateArray()
            .Select(value => value.GetString() ?? string.Empty)
            .Where(value => !string.IsNullOrWhiteSpace(value))
            .ToList();
        var tests = entry.GetProperty("tests").EnumerateArray()
            .Select(value => value.GetString() ?? string.Empty)
            .Where(value => !string.IsNullOrWhiteSpace(value))
            .ToList();
        var symbol = entry.GetProperty("symbol").GetString() ?? string.Empty;
        var testSymbol = entry.GetProperty("testSymbol").GetString() ?? string.Empty;
        if (evidence.Count == 0 || tests.Count == 0)
        {
            errors.Add($"{label}: evidence and tests are required");
            return false;
        }

        if (!EvidenceContains(root, evidence, symbol))
        {
            errors.Add($"{label}: source symbol '{symbol}' not found");
            return false;
        }

        if (!EvidenceContains(root, tests, testSymbol) || !TestsContainXUnit(root, tests))
        {
            errors.Add($"{label}: test symbol '{testSymbol}' or xUnit test not found");
            return false;
        }

        // A symbol that its own tests never name was matched by a word and not read.
        if (!EvidenceContains(root, tests, symbol))
        {
            errors.Add($"{label}: no listed test uses the symbol '{symbol}'");
            return false;
        }

        return true;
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

    private static bool TestsContainXUnit(string root, IReadOnlyList<string> paths) =>
        EvidenceTexts(root, paths).Any(text => Regex.IsMatch(text, @"\[(?:Fact|Theory)", RegexOptions.CultureInvariant));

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
