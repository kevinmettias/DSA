using System.Text.Json;
using System.Text.RegularExpressions;

namespace DSAExperimentation.Tests.Architecture;

// The field-coverage guard: recorded worklist objectives and the canonical field taxonomy must all
// be present in FIELD-COVERAGE.json, every implemented/partial claim must name existing evidence,
// and the inventory's claim may only be complete when no open field or objective remains.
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

    private static readonly HashSet<string> FieldStatuses =
        new(["implemented", "partial", "missing", "deferred", "out-of-scope"], StringComparer.Ordinal);

    private static readonly HashSet<string> ObjectiveStatuses =
        new(["implemented", "partial", "recorded", "deferred"], StringComparer.Ordinal);

    [Fact]
    public void EveryRecordedWorklistObjective_IsMappedInTheCoverageInventory()
    {
        var root = RepositoryFiles.Root();
        var recorded = RecordedObjectives(root);
        var objectives = Json(root).RootElement.GetProperty("objectives").EnumerateArray().ToList();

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
            Assert.True(recorded.Contains(source, StringComparer.Ordinal), $"Coverage maps an unknown objective: {source}");
        }

        foreach (var objective in objectives)
        {
            var status = objective.GetProperty("status").GetString() ?? string.Empty;
            Assert.Contains(status, ObjectiveStatuses);
            var notes = objective.GetProperty("notes").GetString();
            Assert.False(string.IsNullOrWhiteSpace(notes));
            if (status is "partial" or "recorded")
            {
                Assert.False(string.IsNullOrWhiteSpace(notes));
            }
        }
    }

    [Fact]
    public void PhysicsSubfields_AreAllImplementedWithEvidenceAndTheMissAuditIsRecorded()
    {
        var root = RepositoryFiles.Root();
        var document = Json(root).RootElement;
        var subfields = document.GetProperty("physicsSubfields").EnumerateArray().ToList();
        var ids = subfields.Select(item => item.GetProperty("id").GetString() ?? string.Empty).ToList();
        string[] required =
        [
            "quantum_mechanics", "quantum_information", "quantum_computing", "electromagnetism",
            "special_relativity", "general_relativity", "standard_model", "optics",
            "thermodynamics", "waves", "classical_mechanics", "solid_state",
        ];

        Assert.Equal(ids.Count, ids.Distinct(StringComparer.Ordinal).Count());
        foreach (var requiredId in required)
        {
            Assert.Contains(requiredId, ids);
        }

        foreach (var subfield in subfields)
        {
            var id = subfield.GetProperty("id").GetString();
            var status = subfield.GetProperty("status").GetString() ?? string.Empty;
            Assert.Equal("implemented", status);
            var evidence = subfield.GetProperty("evidence").EnumerateArray().Select(item => item.GetString()).ToList();
            Assert.NotEmpty(evidence);
            foreach (var path in evidence)
            {
                Assert.True(
                    path is not null && (File.Exists(Path.Combine(root, path)) || Directory.Exists(Path.Combine(root, path))),
                    $"{id}: physics subfield evidence does not exist: {path}");
            }
        }

        var audit = document.GetProperty("missedGapsAudit").EnumerateArray().ToList();
        Assert.NotEmpty(audit);
        Assert.All(audit, item =>
        {
            Assert.False(string.IsNullOrWhiteSpace(item.GetProperty("gap").GetString()));
            Assert.False(string.IsNullOrWhiteSpace(item.GetProperty("why").GetString()));
            Assert.False(string.IsNullOrWhiteSpace(item.GetProperty("correction").GetString()));
        });
    }

    [Fact]
    public void SecondaryCandidates_AreDispositionedWithExistingEvidence()
    {
        var root = RepositoryFiles.Root();
        var document = Json(root).RootElement;
        var candidates = document.GetProperty("secondaryCandidates").EnumerateArray().ToList();
        Assert.NotEmpty(candidates);

        var ids = candidates.Select(item => item.GetProperty("id").GetString() ?? string.Empty).ToList();
        Assert.Equal(ids.Count, ids.Distinct(StringComparer.Ordinal).Count());

        foreach (var candidate in candidates)
        {
            var id = candidate.GetProperty("id").GetString();
            var status = candidate.GetProperty("status").GetString() ?? string.Empty;
            Assert.Contains(status, FieldStatuses);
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

    [Fact]
    public void SubjectSubfields_AreAllImplementedWithExistingEvidence()
    {
        var root = RepositoryFiles.Root();
        var document = Json(root).RootElement;
        var subjects = document.GetProperty("subjectSubfields");
        var required = new Dictionary<string, string[]>(StringComparer.Ordinal)
        {
            ["signal"] =
            [
                "fourier_fft", "convolution", "dct", "wavelets", "sampling_nyquist",
                "z_transform", "uncertainty_principle", "compressed_sensing", "analytic_signal",
            ],
            ["communication"] =
            [
                "channel_models", "source_and_capacity", "modulation",
                "error_correcting_codes", "matched_filter_detection", "multiple_access",
            ],
            ["control"] =
            [
                "transfer_functions", "state_space", "frequency_domain",
                "kalman_filter", "stability_laws", "signal_flow_graphs",
            ],
            ["learning_theory"] =
            [
                "statistical_learning_bounds", "mistake_bound_halving", "automata_learning",
                "boosting", "bandits", "online_experts",
            ],
        };

        foreach (var (subjectName, requiredIds) in required)
        {
            Assert.True(subjects.TryGetProperty(subjectName, out var entriesElement), $"Missing subject: {subjectName}");
            var entries = entriesElement.EnumerateArray().ToList();
            var ids = entries.Select(item => item.GetProperty("id").GetString() ?? string.Empty).ToList();
            Assert.Equal(ids.Count, ids.Distinct(StringComparer.Ordinal).Count());
            foreach (var requiredId in requiredIds)
            {
                Assert.True(ids.Contains(requiredId), $"{subjectName} missing subfield: {requiredId}");
            }

            foreach (var entry in entries)
            {
                var id = entry.GetProperty("id").GetString();
                Assert.Equal("implemented", entry.GetProperty("status").GetString());
                var evidence = entry.GetProperty("evidence").EnumerateArray()
                    .Select(item => item.GetString())
                    .Where(path => !string.IsNullOrWhiteSpace(path))
                    .Select(path => path!)
                    .ToList();
                Assert.NotEmpty(evidence);
                foreach (var path in evidence)
                {
                    Assert.True(
                        File.Exists(Path.Combine(root, path)) || Directory.Exists(Path.Combine(root, path)),
                        $"{subjectName}/{id}: evidence does not exist: {path}");
                }
            }
        }
    }

    [Fact]
    public void RequiredFields_AreAllInventoriedWithHonestEvidenceAndClaimConsistency()
    {
        var root = RepositoryFiles.Root();
        var document = Json(root).RootElement;
        var fields = document.GetProperty("fields").EnumerateArray().ToList();
        var ids = fields.Select(item => item.GetProperty("id").GetString() ?? string.Empty).ToList();

        Assert.Equal(ids.Count, ids.Distinct(StringComparer.Ordinal).Count());
        foreach (var required in RequiredFields)
        {
            Assert.Contains(required, ids);
        }

        foreach (var field in fields)
        {
            var id = field.GetProperty("id").GetString();
            var status = field.GetProperty("status").GetString() ?? string.Empty;
            var notes = field.GetProperty("notes").GetString();
            Assert.Contains(status, FieldStatuses);

            var evidence = field.GetProperty("evidence").EnumerateArray()
                .Select(item => item.GetString())
                .Where(path => !string.IsNullOrWhiteSpace(path))
                .Select(path => path!)
                .ToList();

            if (status is "implemented" or "partial")
            {
                Assert.True(evidence.Count > 0, $"{id}: {status} field names no evidence.");
                foreach (var path in evidence)
                {
                    Assert.True(
                        File.Exists(Path.Combine(root, path)) || Directory.Exists(Path.Combine(root, path)),
                        $"{id}: evidence path does not exist: {path}");
                }
            }

            if (status is "missing" or "deferred" or "out-of-scope")
            {
                Assert.False(string.IsNullOrWhiteSpace(notes), $"{id}: open/deferred field needs a note.");
            }
        }

        var claim = document.GetProperty("claim").GetString();
        Assert.Contains(claim, new[] { "complete", "partial" });
        var hasOpenField = fields.Any(field => field.GetProperty("status").GetString() is "partial" or "missing")
            || document.GetProperty("objectives").EnumerateArray().Any(objective =>
                objective.GetProperty("status").GetString() is "partial" or "recorded");

        if (claim == "complete")
        {
            Assert.False(hasOpenField, "claim is complete but partial/missing fields or objectives remain.");
        }
        else
        {
            Assert.True(hasOpenField, "claim is partial but no partial/missing field or objective remains.");
        }
    }

    private static JsonDocument Json(string root) =>
        JsonDocument.Parse(File.ReadAllText(Path.Combine(root, "FIELD-COVERAGE.json")));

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
