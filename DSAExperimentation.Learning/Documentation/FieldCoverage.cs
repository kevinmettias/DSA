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

        Console.WriteLine($"Field coverage claim: {claim}");
        Console.WriteLine($"Fields: {fields.Count} total, {openFields.Count} partial/missing");
        Console.WriteLine($"Objectives: {objectives.Count} total, {recordedObjectives.Count} partial/recorded");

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

        if (claim == "complete" && (openFields.Count > 0 || recordedObjectives.Count > 0))
        {
            Console.Error.WriteLine("Invalid inventory: claim complete while open fields or objectives remain.");
            return 2;
        }

        return claim == "complete" ? 0 : 1;
    }
}
