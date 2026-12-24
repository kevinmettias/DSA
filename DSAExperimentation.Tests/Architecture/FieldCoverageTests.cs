using System.Text.Json;
using System.Text.RegularExpressions;

namespace DSAExperimentation.Tests.Architecture;

// The field-coverage guard: recorded worklist objectives, the canonical field taxonomy and the
// checked-in canonical outlines must stay aligned; implemented claims need concrete source and
// test symbols; the outline is audited from the outline into the repository; and a complete claim
// is rejected while any open field, objective, candidate or outline item remains.
public sealed class FieldCoverageTests
{
    private static readonly string[] RequiredFields =
    [
        "mathematics", "logic", "theoretical_computer_science", "statistics", "information_theory",
        "physics", "chemistry", "astronomy", "earth_and_planetary_sciences", "materials_science",
        "biology", "genetics_and_genomics", "biochemistry", "ecology_and_evolution", "neuroscience", "medicine",
        "computer_engineering", "electrical_engineering", "mechanical_engineering", "civil_and_structural_engineering",
        "chemical_engineering", "biomedical_engineering", "aerospace_engineering", "industrial_and_operations_research",
        "environmental_engineering", "nuclear_engineering", "media_and_audio_engineering", "machine_learning",
        "economics", "finance", "game_theory", "decision_theory",
    ];

    private static readonly string[] RequiredSubjects =
    [
        "signal", "communication", "control", "learning_theory",
        "quantum_information", "quantum_computing", "quantum_complexity", "computational_complexity",
        "formal_ontology", "formal_epistemology", "computational_epistemology",
    ];

    private static readonly HashSet<string> FieldStatuses =
        new(["covered", "witnessed", "partial", "missing", "deferred", "out-of-scope"], StringComparer.Ordinal);

    private static readonly HashSet<string> ObjectiveStatuses =
        new(["implemented", "partial", "recorded", "deferred"], StringComparer.Ordinal);

    private static readonly HashSet<string> OutlineStatuses =
        new(["covered", "witnessed", "partial", "missing", "deferred", "out-of-scope"], StringComparer.Ordinal);

    private const string GenericObjectiveNote = "Recorded objective mapped by the field-coverage inventory.";

    [Fact]
    public void EveryRecordedWorklistObjective_IsMappedInTheCoverageInventory()
    {
        var root = RepositoryFiles.Root();
        var recorded = RecordedObjectives(root);
        var objectives = Json(root, "FIELD-COVERAGE.json").RootElement.GetProperty("objectives").EnumerateArray().ToList();

        var sources = objectives
            .Select(item => item.GetProperty("source").GetString() ?? string.Empty)
            .ToList();
        Assert.Equal(sources.Count, sources.Distinct(StringComparer.Ordinal).Count());

        foreach (var heading in recorded)
        {
            Assert.True(sources.Contains(heading, StringComparer.Ordinal), $"Recorded objective not mapped: {heading}");
        }

        foreach (var source in sources)
        {
            Assert.True(recorded.Contains(source), $"Coverage maps an unknown objective: {source}");
        }

        foreach (var objective in objectives)
        {
            var source = objective.GetProperty("source").GetString() ?? "(unnamed)";
            var status = objective.GetProperty("status").GetString() ?? string.Empty;
            Assert.Contains(status, ObjectiveStatuses);
            var notes = objective.GetProperty("notes").GetString() ?? string.Empty;
            Assert.False(string.IsNullOrWhiteSpace(notes), $"{source}: missing notes");
            Assert.NotEqual(GenericObjectiveNote, notes.Trim());
            if (status is "implemented" or "partial")
            {
                ValidateEvidenceAndTests(root, objective, $"objective '{source}'");
            }
        }
    }

    [Fact]
    public void WorklistRequirements_AreVerbatimFromTheWorklistAndDriveObjectiveStatus()
    {
        var root = RepositoryFiles.Root();
        var worklist = WorklistObjectives(root);
        var manifest = Json(root, "WORKLIST-REQUIREMENTS.json").RootElement;
        var requirementObjectives = manifest.GetProperty("objectives").EnumerateArray().ToList();
        var titles = requirementObjectives.Select(item => item.GetProperty("title").GetString() ?? string.Empty).ToList();
        Assert.Equal(worklist.Count, requirementObjectives.Count);
        Assert.Equal(worklist.Keys.Order(), titles.Order());

        var coverageObjectives = Json(root, "FIELD-COVERAGE.json").RootElement.GetProperty("objectives")
            .EnumerateArray()
            .ToDictionary(
                item => item.GetProperty("source").GetString() ?? string.Empty,
                item => item.GetProperty("status").GetString() ?? string.Empty,
                StringComparer.Ordinal);
        var allowedStatuses = new HashSet<string>(StringComparer.Ordinal)
        {
            "covered", "witnessed", "partial", "missing", "deferred", "out-of-scope", "context",
        };
        var ignored = new HashSet<string>(StringComparer.Ordinal) { "DSA", "XVPE", "API", "CLI", "GUI", "UI", "JSON", "CSV", "HTTP", "README", "GIT", "CPU", "ID", "SQLite", "SQL" };

        foreach (var objective in requirementObjectives)
        {
            var title = objective.GetProperty("title").GetString() ?? string.Empty;
            var requirements = objective.GetProperty("requirements").EnumerateArray().ToList();
            Assert.NotEmpty(requirements);
            var statuses = new List<string>();
            var unionText = string.Join("\n", requirements.Select(item => item.GetProperty("sourceText").GetString() ?? string.Empty));
            foreach (var requirement in requirements)
            {
                var id = $"{title}/{requirement.GetProperty("id").GetString()}";
                var status = requirement.GetProperty("status").GetString() ?? string.Empty;
                statuses.Add(status);
                Assert.Contains(status, allowedStatuses);
                Assert.False(string.IsNullOrWhiteSpace(requirement.GetProperty("notes").GetString()), $"{id}: missing notes");
                var sourceText = NormalizeWorklistText(requirement.GetProperty("sourceText").GetString() ?? string.Empty);
                Assert.False(string.IsNullOrWhiteSpace(sourceText), $"{id}: empty sourceText");
                Assert.Contains(sourceText, worklist[title], StringComparison.Ordinal);
                if (status is "covered" or "witnessed")
                {
                    ValidateEvidenceAndTests(root, requirement, id);
                }
            }

            foreach (var token in CapabilityTokens(worklist[title], ignored))
            {
                Assert.True(
                    Regex.IsMatch(unionText, $@"(?<![A-Za-z0-9_]){Regex.Escape(token)}(?![A-Za-z0-9_])"),
                    $"{title}: capability token '{token}' is not represented by any worklist requirement");
            }

            var derived = statuses.Any(status => status is "missing" or "partial")
                ? "partial"
                : statuses.Any(status => status is "witnessed" or "deferred")
                    ? "partial"
                    : statuses.All(status => status is "covered" or "out-of-scope" or "context")
                        ? "implemented"
                        : "partial";
            Assert.True(coverageObjectives.TryGetValue(title, out var stored), $"No FIELD-COVERAGE objective for {title}");
            Assert.Equal(derived, stored);
        }
    }

    [Fact]
    public void RequiredFields_AreAllInventoriedWithHonestEvidenceAndClaimConsistency()
    {
        var root = RepositoryFiles.Root();
        var document = Json(root, "FIELD-COVERAGE.json").RootElement;
        var fields = document.GetProperty("fields").EnumerateArray().ToList();
        var ids = fields.Select(item => item.GetProperty("id").GetString() ?? string.Empty).ToList();

        Assert.Equal(ids.Count, ids.Distinct(StringComparer.Ordinal).Count());
        foreach (var required in RequiredFields)
        {
            Assert.Contains(required, ids);
        }

        foreach (var field in fields)
        {
            var id = field.GetProperty("id").GetString() ?? "(unnamed)";
            var status = field.GetProperty("status").GetString() ?? string.Empty;
            Assert.Contains(status, FieldStatuses);
            var notes = field.GetProperty("notes").GetString() ?? string.Empty;
            Assert.False(string.IsNullOrWhiteSpace(notes), $"{id}: missing notes");

            var evidence = field.GetProperty("evidence").EnumerateArray().Select(item => item.GetString() ?? string.Empty).ToList();
            var tests = field.GetProperty("tests").EnumerateArray().Select(item => item.GetString() ?? string.Empty).ToList();
            Assert.NotEmpty(evidence);
            Assert.NotEmpty(tests);
            foreach (var path in evidence.Concat(tests))
            {
                Assert.True(
                    File.Exists(Path.Combine(root, path)) || Directory.Exists(Path.Combine(root, path)),
                    $"{id}: field evidence does not exist: {path}");
            }
        }

        var claim = document.GetProperty("claim").GetString();
        Assert.Contains(claim, new[] { "complete", "partial" });
        var hasOpenField = fields.Any(field => field.GetProperty("status").GetString() != "covered");
        var hasOpenObjective = document.GetProperty("objectives").EnumerateArray()
            .Any(objective => objective.GetProperty("status").GetString() is "partial" or "recorded" or "deferred");
        var hasOpenOutline = Json(root, "COVERAGE-OUTLINES.json").RootElement
            .GetProperty("fields").EnumerateObject()
            .SelectMany(field => field.Value.GetProperty("items").EnumerateArray())
            .Any(item => item.GetProperty("status").GetString() is "witnessed" or "partial" or "missing" or "deferred");
        var hasOpenSubject = Json(root, "COVERAGE-OUTLINES.json").RootElement
            .GetProperty("subjects").EnumerateObject()
            .SelectMany(subject => subject.Value.GetProperty("items").EnumerateArray())
            .Any(item => item.GetProperty("status").GetString() is "witnessed" or "partial" or "missing" or "deferred");

        if (claim == "complete")
        {
            Assert.False(hasOpenField, "claim is complete but a field is not covered.");
            Assert.False(hasOpenObjective, "claim is complete but an objective is open.");
            Assert.False(hasOpenOutline, "claim is complete but an outline item is open.");
            Assert.False(hasOpenSubject, "claim is complete but a subject outline item is open.");
        }
        else
        {
            Assert.True(
                hasOpenField || hasOpenObjective || hasOpenOutline || hasOpenSubject,
                "claim is partial but no open field, objective or outline item remains.");
        }
    }

    [Fact]
    public void CanonicalOutlines_CoverEveryFieldAndSubjectAndVerifyCapabilities()
    {
        var root = RepositoryFiles.Root();
        var coverage = Json(root, "FIELD-COVERAGE.json").RootElement;
        var outlines = Json(root, "COVERAGE-OUTLINES.json").RootElement;

        var fieldIds = coverage.GetProperty("fields").EnumerateArray()
            .Select(field => field.GetProperty("id").GetString() ?? string.Empty)
            .ToHashSet(StringComparer.Ordinal);
        var outlineFields = outlines.GetProperty("fields").EnumerateObject()
            .ToDictionary(property => property.Name, property => property.Value, StringComparer.Ordinal);
        Assert.Equal(fieldIds.Count, outlineFields.Count);
        foreach (var fieldId in fieldIds)
        {
            Assert.True(outlineFields.ContainsKey(fieldId), $"Missing canonical outline for field: {fieldId}");
        }

        foreach (var fieldId in outlineFields.Keys)
        {
            Assert.True(fieldIds.Contains(fieldId), $"Outline names unknown field: {fieldId}");
        }

        var subjects = outlines.GetProperty("subjects").EnumerateObject()
            .ToDictionary(property => property.Name, property => property.Value, StringComparer.Ordinal);
        foreach (var subject in RequiredSubjects)
        {
            Assert.True(subjects.ContainsKey(subject), $"Missing canonical outline for subject: {subject}");
        }

        foreach (var (name, group) in outlineFields.Concat(subjects))
        {
            ValidateOutlineGroup(root, name, group);
        }

        foreach (var field in coverage.GetProperty("fields").EnumerateArray())
        {
            var id = field.GetProperty("id").GetString() ?? string.Empty;
            var declared = field.GetProperty("status").GetString() ?? string.Empty;
            var items = outlineFields[id].GetProperty("items").EnumerateArray().ToList();
            var statuses = items.Select(item => item.GetProperty("status").GetString() ?? string.Empty).ToList();
            var derived = statuses.Any(status => status is "missing" or "partial")
                ? "partial"
                : statuses.Any(status => status is "witnessed" or "deferred")
                    ? "witnessed"
                    : statuses.Any(status => status == "covered")
                        ? "covered"
                        : "deferred";
            Assert.True(
                declared == derived,
                $"{id}: field status '{declared}' disagrees with canonical outline disposition '{derived}'.");
        }
    }

    [Fact]
    public void SecondaryCandidates_AreDispositionedWithExistingEvidence()
    {
        var root = RepositoryFiles.Root();
        var document = Json(root, "FIELD-COVERAGE.json").RootElement;
        var candidates = document.GetProperty("secondaryCandidates").EnumerateArray().ToList();
        Assert.NotEmpty(candidates);

        var ids = candidates.Select(item => item.GetProperty("id").GetString() ?? string.Empty).ToList();
        Assert.Equal(ids.Count, ids.Distinct(StringComparer.Ordinal).Count());

        foreach (var candidate in candidates)
        {
            var id = candidate.GetProperty("id").GetString();
            var status = candidate.GetProperty("status").GetString() ?? string.Empty;
            Assert.Contains(status, OutlineStatuses.Concat(new[] { "implemented" }));
            var evidence = candidate.GetProperty("evidence").EnumerateArray()
                .Select(item => item.GetString())
                .Where(path => !string.IsNullOrWhiteSpace(path))
                .Select(path => path!)
                .ToList();
            Assert.NotEmpty(evidence);
            foreach (var path in evidence)
            {
                Assert.True(
                    File.Exists(Path.Combine(root, path)) || Directory.Exists(Path.Combine(root, path)),
                    $"{id}: secondary-candidate evidence does not exist: {path}");
            }
        }

        var claim = document.GetProperty("claim").GetString();
        if (claim == "complete")
        {
            Assert.All(candidates, candidate =>
                Assert.Equal("implemented", candidate.GetProperty("status").GetString()));
        }
    }

    private static void ValidateOutlineGroup(string root, string name, JsonElement group)
    {
        var source = group.GetProperty("canonicalSource").GetString() ?? string.Empty;
        Assert.False(string.IsNullOrWhiteSpace(source), $"{name}: missing canonicalSource");
        var items = group.GetProperty("items").EnumerateArray().ToList();
        Assert.NotEmpty(items);
        var ids = items.Select(item => item.GetProperty("id").GetString() ?? string.Empty).ToList();
        Assert.Equal(ids.Count, ids.Distinct(StringComparer.Ordinal).Count());

        foreach (var item in items)
        {
            var id = $"{name}/{item.GetProperty("id").GetString()}";
            var status = item.GetProperty("status").GetString() ?? string.Empty;
            Assert.Contains(status, OutlineStatuses);
            var notes = item.GetProperty("notes").GetString() ?? string.Empty;
            Assert.False(string.IsNullOrWhiteSpace(notes), $"{id}: missing notes");
            if (status is "covered" or "witnessed")
            {
                ValidateEvidenceAndTests(root, item, id);
            }
        }
    }

    private static void ValidateEvidenceAndTests(string root, JsonElement entry, string label)
    {
        var evidence = entry.GetProperty("evidence").EnumerateArray()
            .Select(item => item.GetString() ?? string.Empty)
            .Where(path => !string.IsNullOrWhiteSpace(path))
            .ToList();
        var tests = entry.GetProperty("tests").EnumerateArray()
            .Select(item => item.GetString() ?? string.Empty)
            .Where(path => !string.IsNullOrWhiteSpace(path))
            .ToList();
        Assert.NotEmpty(evidence);
        Assert.NotEmpty(tests);

        var symbol = entry.GetProperty("symbol").GetString() ?? string.Empty;
        var testSymbol = entry.GetProperty("testSymbol").GetString() ?? string.Empty;
        Assert.False(string.IsNullOrWhiteSpace(symbol), $"{label}: missing capability symbol");
        Assert.False(string.IsNullOrWhiteSpace(testSymbol), $"{label}: missing test symbol");

        var evidenceText = EvidenceText(root, evidence);
        Assert.True(ContainsSymbol(evidenceText, symbol), $"{label}: symbol '{symbol}' not found in evidence files");

        var testText = EvidenceText(root, tests);
        Assert.Matches(new Regex(@"\[(?:Fact|Theory)"), testText);
        Assert.True(ContainsSymbol(testText, testSymbol), $"{label}: test symbol '{testSymbol}' not found in test files");
        Assert.True(ContainsSymbol(testText, symbol), $"{label}: no listed test uses the symbol '{symbol}'");
    }

    private static string EvidenceText(string root, IEnumerable<string> paths)
    {
        var text = new List<string>();
        foreach (var path in paths)
        {
            var full = Path.Combine(root, path);
            if (File.Exists(full))
            {
                text.Add(File.ReadAllText(full));
            }
            else if (Directory.Exists(full))
            {
                foreach (var file in Directory.EnumerateFiles(full, "*.cs", SearchOption.AllDirectories)
                    .Where(file => !file.Contains($"{Path.DirectorySeparatorChar}bin{Path.DirectorySeparatorChar}")
                        && !file.Contains($"{Path.DirectorySeparatorChar}obj{Path.DirectorySeparatorChar}")))
                {
                    text.Add(File.ReadAllText(file));
                }
            }
        }

        return string.Join("\n", text);
    }

    private static bool ContainsSymbol(string text, string symbol) =>
        Regex.IsMatch(text, $@"\b{Regex.Escape(symbol)}\b", RegexOptions.CultureInvariant);

    private static string NormalizeWorklistText(string text) =>
        Regex.Replace(text.Replace("**", string.Empty), @"\s+", " ").Trim();

    private static Dictionary<string, string> WorklistObjectives(string root)
    {
        var pattern = new Regex(@"^\*\*(?<title>[^*]+?)\s+\(recorded [0-9-]+", RegexOptions.CultureInvariant);
        var result = new Dictionary<string, string>(StringComparer.Ordinal);
        foreach (var line in File.ReadLines(Path.Combine(root, "IMPROVEMENT-WORKLIST.md")))
        {
            var match = pattern.Match(line);
            if (match.Success)
            {
                result[match.Groups["title"].Value.Trim()] = NormalizeWorklistText(line);
            }
        }

        return result;
    }

    private static IEnumerable<string> CapabilityTokens(string normalizedLine, HashSet<string> ignored)
    {
        foreach (Match match in Regex.Matches(normalizedLine, @"\b[A-Z]{2,}[0-9]*\b"))
        {
            if (!ignored.Contains(match.Value))
            {
                yield return match.Value;
            }
        }

        foreach (Match match in Regex.Matches(normalizedLine, "`([^`]+)`"))
        {
            var token = match.Groups[1].Value.Trim();
            if (token.Length < 2 || token.Contains('/') || token.EndsWith(".cs") || token.EndsWith(".md")
                || token.EndsWith(".json") || token.EndsWith(".tsv") || token.EndsWith(".txt")
                || Regex.IsMatch(token, @"^[0-9a-fA-F]{7,40}$")
                || !Regex.IsMatch(token, @"^[A-Za-z][A-Za-z0-9_]*$") || ignored.Contains(token))
            {
                continue;
            }

            yield return token;
        }
    }

    private static JsonDocument Json(string root, string relativePath) =>
        JsonDocument.Parse(File.ReadAllText(Path.Combine(root, relativePath)));

    private static List<string> RecordedObjectives(string root)
    {
        var pattern = new Regex(@"^\*\*(?<title>[^*]+?)\s+\(recorded [0-9-]+", RegexOptions.CultureInvariant);
        var headings = new List<string>();

        foreach (var line in File.ReadLines(Path.Combine(root, "IMPROVEMENT-WORKLIST.md")))
        {
            var match = pattern.Match(line);
            if (match.Success)
            {
                headings.Add(match.Groups["title"].Value.Trim());
            }
        }

        return headings;
    }
}
