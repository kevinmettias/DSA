using System.Text.Json;

namespace DSAExperimentation.Learning.Documentation;

// The field-coverage report: reads the checked-in inventory and refuses a silent complete claim
// while any field is partial, missing or deferred without explicit status.
internal static class FieldCoverageReport
{
    public static int Write(string root)
    {
        using var document = JsonDocument.Parse(File.ReadAllText(Path.Combine(root, "FIELD-COVERAGE.json")));
        var entry = document.RootElement;
        var claim = entry.GetProperty("claim").GetString() ?? "unknown";
        var fields = entry.GetProperty("fields").EnumerateArray().ToList();
        var objectives = entry.GetProperty("objectives").EnumerateArray().ToList();
        var openFields = fields
            .Where(field => field.GetProperty("status").GetString() is "partial" or "missing")
            .ToList();
        var recordedObjectives = objectives
            .Where(objective => objective.GetProperty("status").GetString() is "partial" or "recorded")
            .ToList();
        var secondaryCandidates = entry.TryGetProperty("secondaryCandidates", out var secondary)
            ? secondary.EnumerateArray().ToList()
            : [];
        var openSecondary = secondaryCandidates
            .Where(candidate => candidate.GetProperty("status").GetString() is "partial" or "missing" or "recorded")
            .ToList();
        var subjectSubfields = entry.TryGetProperty("subjectSubfields", out var subjects)
            ? subjects.EnumerateObject().SelectMany(subject => subject.Value.EnumerateArray()).ToList()
            : [];
        var openSubjectSubfields = subjectSubfields
            .Where(subfield => subfield.GetProperty("status").GetString() is "partial" or "missing" or "recorded")
            .ToList();

        Console.WriteLine($"Field coverage claim: {claim}");
        Console.WriteLine($"Fields: {fields.Count} total, {openFields.Count} partial/missing");
        Console.WriteLine($"Objectives: {objectives.Count} total, {recordedObjectives.Count} partial/recorded");
        Console.WriteLine($"Secondary candidates: {secondaryCandidates.Count} total, {openSecondary.Count} partial/missing/recorded");
        Console.WriteLine($"Subject subfields: {subjectSubfields.Count} total, {openSubjectSubfields.Count} partial/missing/recorded");

        foreach (var field in openFields)
        {
            Console.WriteLine(
                $"  OPEN {field.GetProperty("id").GetString()} [{field.GetProperty("status").GetString()}]: "
                + field.GetProperty("notes").GetString());
        }

        foreach (var objective in recordedObjectives)
        {
            Console.WriteLine(
                $"  RECORDED {objective.GetProperty("source").GetString()} [{objective.GetProperty("status").GetString()}]");
        }

        foreach (var candidate in openSecondary)
        {
            Console.WriteLine(
                $"  RECORDED {candidate.GetProperty("id").GetString()} [{candidate.GetProperty("status").GetString()}]");
        }

        foreach (var subfield in openSubjectSubfields)
        {
            Console.WriteLine(
                $"  RECORDED {subfield.GetProperty("id").GetString()} [{subfield.GetProperty("status").GetString()}]");
        }

        if (claim == "complete"
            && (openFields.Count > 0 || recordedObjectives.Count > 0 || openSecondary.Count > 0
                || openSubjectSubfields.Count > 0))
        {
            Console.Error.WriteLine(
                "Invalid inventory: claim complete while open fields, objectives, candidates or subject subfields remain.");
            return 2;
        }

        return claim == "complete" ? 0 : 1;
    }
}
