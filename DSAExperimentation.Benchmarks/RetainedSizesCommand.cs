namespace DSAExperimentation.Benchmarks;

// The `retained` verb: each named benchmark class's retained sizes, one line per parameter combination and field
// (RetainedSizeLines), written to standard output. It reads the heap in this process, so it is no BenchmarkDotNet run
// and times nothing; a use-only twin, whose setup builds every arm's structure, is what it is for (ARCHITECTURE 21.14).
internal static class RetainedSizesCommand
{
    public const string Name = "retained";

    internal const int ExitSuccess = 0;
    internal const int UsageError = 2;
    private const string Usage = "usage: retained <benchmark class> [<benchmark class>...]";

    public static bool IsAskedFor(string[] args) =>
        args.Length > 0 && string.Equals(args[0], Name, StringComparison.Ordinal);

    public static int Run(string[] args, TextWriter output, TextWriter error)
    {
        if (args.Length < 2)
        {
            error.WriteLine(Usage);

            return UsageError;
        }

        return RunOver([.. args.Skip(1)], output, error);
    }

    // The named classes' lines, or a usage error naming every name that is not a hand-written benchmark class.
    private static int RunOver(IReadOnlyList<string> names, TextWriter output, TextWriter error)
    {
        var byName = WorkloadFingerprintLines.Types().ToDictionary(type => type.Name, StringComparer.Ordinal);
        var unknown = names.Where(name => !byName.ContainsKey(name)).ToList();

        if (unknown.Count > 0)
        {
            error.WriteLine($"{Name}: no hand-written benchmark class named {string.Join(", ", unknown)}");

            return UsageError;
        }

        Write([.. names.Select(name => byName[name])], output);

        return ExitSuccess;
    }

    private static void Write(IReadOnlyList<Type> types, TextWriter output)
    {
        foreach (var line in RetainedSizeLines.All(types, BenchmarkConfig.For([])))
        {
            output.WriteLine(line);
        }
    }
}
