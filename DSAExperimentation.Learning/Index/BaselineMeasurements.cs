using System.Globalization;

namespace DSAExperimentation.Learning.Index;

// The measured arms the benchmark tier's baseline table holds (DSAExperimentation.Benchmarks/
// baseline.tsv): one line per arm and parameter set, with the date, host, job and commands the table
// was captured under. A benchmarked-against row this table measured becomes a Measured row, and the
// conditions are part of what the evidence model shows, so a measurement is never presented without
// the table conditions it rests on.
internal sealed class BaselineMeasurements
{
    private const string CapturedMarker = "# captured";
    private const string CommentMarker = "#";
    private const char Tab = '\t';

    internal DateOnly Captured { get; }

    // The arms measured, each named as its class and method: the parameter sets a row may hold repeat
    // one arm and are not part of what the index states.
    internal IReadOnlySet<string> ArmIdentities { get; }

    // Every measured row in table order, with its parameter spelling, mean and allocation.
    internal IReadOnlyList<BaselineMeasurementRow> Rows { get; }

    // The comment header's conditions: host, job, captured, filter, commands and columns.
    internal IReadOnlyDictionary<string, string> Conditions { get; }

    internal string Source => $"baseline.tsv ({Captured:yyyy-MM-dd})";

    internal BaselineMeasurements(
        DateOnly captured,
        IReadOnlySet<string> armIdentities,
        IReadOnlyList<BaselineMeasurementRow> rows,
        IReadOnlyDictionary<string, string> conditions)
    {
        Captured = captured;
        ArmIdentities = armIdentities;
        Rows = rows;
        Conditions = conditions;
    }

    internal static BaselineMeasurements Read(string path)
    {
        DateOnly? captured = null;
        var armIdentities = new HashSet<string>(StringComparer.Ordinal);
        var rows = new List<BaselineMeasurementRow>();
        var conditions = new Dictionary<string, string>(StringComparer.Ordinal);

        foreach (var line in File.ReadLines(path))
        {
            if (line.StartsWith(CapturedMarker, StringComparison.Ordinal))
            {
                var value = line[CapturedMarker.Length..].Trim();
                captured = DateOnly.Parse(value, CultureInfo.InvariantCulture);
                conditions["captured"] = value;
                continue;
            }

            if (IsCommentLine(line))
            {
                ReadCondition(line, conditions);
                continue;
            }

            rows.Add(RowOf(line));
            armIdentities.Add(ArmIdentityOf(line));
        }

        if (captured is not { } date)
        {
            throw new InvalidOperationException($"{path} states no '{CapturedMarker}' date.");
        }

        return new BaselineMeasurements(date, armIdentities, rows, conditions);
    }

    private static bool IsCommentLine(string line) =>
        line.Length == 0 || line[0] == '#' || char.IsWhiteSpace(line[0]);

    private static void ReadCondition(string line, Dictionary<string, string> conditions)
    {
        var text = line.TrimStart();

        if (!text.StartsWith(CommentMarker, StringComparison.Ordinal))
        {
            return;
        }

        var content = text[CommentMarker.Length..].TrimStart();
        var tab = content.IndexOf(Tab);

        if (tab <= 0)
        {
            return;
        }

        conditions[content[..tab].Trim()] = content[(tab + 1)..];
    }

    private static BaselineMeasurementRow RowOf(string line)
    {
        var columns = line.Split(Tab);
        var name = columns[0];
        var parameters = ParametersOf(name);
        var arm = ArmIdentityOf(line);
        var mean = columns.Length > 1 && double.TryParse(columns[1], NumberStyles.Float, CultureInfo.InvariantCulture, out var parsedMean)
            ? parsedMean
            : 0;
        var allocated = columns.Length > 2 && long.TryParse(columns[2], NumberStyles.Integer, CultureInfo.InvariantCulture, out var parsedAllocated)
            ? parsedAllocated
            : 0;

        return new BaselineMeasurementRow(arm, parameters, mean, allocated);
    }

    // DSAExperimentation.Benchmarks.StrategySwaps.FoldTierBenchmarks.TreeTier(NodeCount: 10000) and
    // the mean and allocation columns after it -> ...FoldTierBenchmarks.TreeTier.
    private static string ArmIdentityOf(string row)
    {
        var name = NameColumn(row);
        var parameters = name.IndexOf('(');

        return parameters < 0 ? name : name[..parameters];
    }

    private static string NameColumn(string row)
    {
        var tab = row.IndexOf(Tab);

        return tab >= 0 ? row[..tab] : row;
    }

    private static string ParametersOf(string name)
    {
        var open = name.IndexOf('(');
        var close = name.LastIndexOf(')');

        return open >= 0 && close > open ? name[(open + 1)..close] : string.Empty;
    }
}

// One measured row of baseline.tsv: the arm identity (class.method), its parameter spelling when the
// row has one, and the mean and allocation columns the table records.
internal sealed record BaselineMeasurementRow(
    string Arm,
    string Parameters,
    double MeanNanoseconds,
    long AllocatedBytes);
