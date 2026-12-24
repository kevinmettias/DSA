namespace DSAExperimentation.Benchmarks.Baseline;

// Everything a report says about a run that is not one arm's numbers: the job that
// produced them, the machine they were produced on, and the arms themselves.
//
// The first two are carried beside the numbers rather than assumed, because neither is
// recoverable from the numbers and both change what they mean. A mean of 4 ns measured
// by a different job is a different measurement, not a faster or slower version of this
// one, and the only moment that is cheap to notice is before the comparison is read.
internal sealed record BenchmarkRun(
    string Job,
    string Host,
    IReadOnlyList<BenchmarkReading> Readings)
{
    // Between the processor and the runtime in Host.
    public const string HostSeparator = " | ";

    // What the processor of a report is called when BenchmarkDotNet could not name it, or wrote nothing about it.
    private const string UnnamedPrefix = "unknown";

    // The processor of a host, or null when it has no name. Two unnamed processors are not known to be the same.
    public static string? ProcessorOf(string host)
    {
        var processor = host.Split(HostSeparator)[0];

        return processor.StartsWith(UnnamedPrefix, StringComparison.OrdinalIgnoreCase) ? null : processor;
    }

    // This run with a name for its processor, if the report has none and one is given.
    public BenchmarkRun MeasuredOn(string? processor) =>
        processor is null || ProcessorOf(Host) is not null
            ? this
            : this with { Host = string.Join(HostSeparator, Host.Split(HostSeparator).Skip(1).Prepend(processor)) };
}
