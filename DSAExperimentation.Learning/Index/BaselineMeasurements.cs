using System.Globalization;

namespace DSAExperimentation.Learning.Index;

// The measured arms the benchmark tier's baseline table holds (DSAExperimentation.Benchmarks/
// baseline.tsv): one line per arm and parameter set, with the date the table was captured. A
// benchmarked-against row this table measured becomes a Measured row, and the date is part of the
// source, so a measurement is never presented as more recent than it is.
internal sealed class BaselineMeasurements
{
    private const string CapturedMarker = "# captured";

    internal DateOnly Captured { get; }

    // The arms measured, each named as its class and method: the parameter sets a row may hold repeat
    // one arm and are not part of what the index states.
    internal IReadOnlySet<string> ArmIdentities { get; }

    internal string Source => $"baseline.tsv ({Captured:yyyy-MM-dd})";

    private BaselineMeasurements(DateOnly captured, IReadOnlySet<string> armIdentities)
    {
        Captured = captured;
        ArmIdentities = armIdentities;
    }

    internal static BaselineMeasurements Read(string path)
    {
        DateOnly? captured = null;
        var armIdentities = new HashSet<string>(StringComparer.Ordinal);

        foreach (var line in File.ReadLines(path))
        {
            if (line.StartsWith(CapturedMarker, StringComparison.Ordinal))
            {
                captured = DateOnly.Parse(line[CapturedMarker.Length..].Trim(), CultureInfo.InvariantCulture);
                continue;
            }

            if (IsCommentLine(line))
            {
                continue;
            }

            armIdentities.Add(ArmIdentityOf(line));
        }

        if (captured is not { } date)
        {
            throw new InvalidOperationException($"{path} states no '{CapturedMarker}' date.");
        }

        return new BaselineMeasurements(date, armIdentities);
    }

    private static bool IsCommentLine(string line) => line.Length == 0 || line[0] == '#' || char.IsWhiteSpace(line[0]);

    // DSAExperimentation.Benchmarks.StrategySwaps.FoldTierBenchmarks.TreeTier(NodeCount: 10000) and
    // the mean and allocation columns after it -> ...FoldTierBenchmarks.TreeTier.
    private static string ArmIdentityOf(string row)
    {
        var tab = row.IndexOf('\t');
        var name = row;

        if (tab >= 0)
        {
            name = row[..tab];
        }

        var parameters = name.IndexOf('(');

        if (parameters < 0)
        {
            return name;
        }

        return name[..parameters];
    }
}
