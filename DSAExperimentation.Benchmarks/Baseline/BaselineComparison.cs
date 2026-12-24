namespace DSAExperimentation.Benchmarks.Baseline;

// The verdict of one comparison, with the three ways a comparison can be worthless kept
// apart from the one way the code can have got slower.
//
// A baseline whose job no longer matches, that another machine measured, or whose arms no
// longer all appear, is not a baseline for this run: the numbers either side of it are not comparable, and reporting
// that as "no regressions" would be the most misleading answer available. Missing and
// added arms are separated from each other for the same reason - a deleted arm and a
// newly added one call for different responses, and one `Count` covering both would hide
// which happened.
//
// `WithinTolerance` is counted here rather than left to the caller to derive, because a
// comparison that accounts for every arm is the only kind whose silence means anything.
//
// A run's host is its processor and its runtime. Another processor ends the comparison, and
// so does one that is not named, since it may be another.
// Another runtime does not, because updates of it arrive every month and seldom change a
// mean, but the reader is told, since the runtime may then be what got slower.
internal sealed record BaselineComparison(
    string BaselineJob,
    string CurrentJob,
    string BaselineHost,
    string CurrentHost,
    IReadOnlyList<BenchmarkDelta> Regressions,
    IReadOnlyList<BenchmarkDelta> Improvements,
    IReadOnlyList<string> Missing,
    IReadOnlyList<string> Added,
    int WithinTolerance)
{
    public bool JobsMatch => string.Equals(BaselineJob, CurrentJob, StringComparison.Ordinal);

    // Whether both runs say which processor they are from. When one does not, nothing shows that it was the same.
    public bool ProcessorsAreNamed =>
        BenchmarkRun.ProcessorOf(BaselineHost) is not null && BenchmarkRun.ProcessorOf(CurrentHost) is not null;

    public bool ProcessorsMatch => ProcessorsAreNamed
        && string.Equals(BenchmarkRun.ProcessorOf(BaselineHost), BenchmarkRun.ProcessorOf(CurrentHost), StringComparison.Ordinal);

    public bool HostsMatch => string.Equals(BaselineHost, CurrentHost, StringComparison.Ordinal);

    public bool DescribesTheRun => Missing.Count == 0;

    public bool IsUsable => JobsMatch && ProcessorsMatch && DescribesTheRun;

    public bool Regressed => Regressions.Count > 0;
}
