namespace DSAExperimentation.Benchmarks;

// The `workload-fingerprints` verb: every hand-written benchmark's realized-workload fingerprint,
// written to a file. BenchmarkDotNet builds [GlobalSetup] in a child process that a report column
// cannot see into, so WorkloadFingerprintTests runs this verb in two separate processes and compares
// what each built; a class whose lines differ builds a different workload in each (ARCHITECTURE 21.5).
internal static class WorkloadFingerprintsCommand
{
    public const string Name = "workload-fingerprints";

    internal const int ExitSuccess = 0;
    internal const int UsageError = 2;
    private const string Usage = "usage: workload-fingerprints <file>";

    public static bool Handles(string[] args) =>
        args.Length > 0 && string.Equals(args[0], Name, StringComparison.Ordinal);

    public static int Run(string[] args, TextWriter output, TextWriter error)
    {
        if (args.Length != 2)
        {
            error.WriteLine(Usage);

            return UsageError;
        }

        var count = Write(args[1]);
        output.WriteLine($"{Name}: {count} fingerprints written to {args[1]}");

        return ExitSuccess;
    }

    // Written as each arm is prepared and flushed, so a setup that hangs leaves the class it was
    // preparing as the file's last line rather than an empty file with no way to name it.
    private static int Write(string path)
    {
        var config = BenchmarkConfig.For([]);
        var count = 0;

        using var writer = new StreamWriter(path) { AutoFlush = true };

        foreach (var line in WorkloadFingerprintLines.All([.. WorkloadFingerprintLines.Types()], config))
        {
            writer.WriteLine(line);
            count++;
        }

        return count;
    }
}
