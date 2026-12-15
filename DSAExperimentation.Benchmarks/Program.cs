using System.Reflection;

using BenchmarkDotNet.Running;

using DSAExperimentation.Benchmarks;
using DSAExperimentation.Benchmarks.Baseline;
using DSAExperimentation.Benchmarks.Inlining;

// The config is built from the arguments rather than attached as an assembly attribute, because
// whether the pinned recording job applies depends on what the caller asked for - see
// BenchmarkConfig.For.
//
// The `baseline` verb is claimed before BenchmarkDotNet sees anything, because it is the one
// thing this executable does that is not "run the benchmarks": it is what puts a run in the
// repository and what checks a later one against it, and both of those set an exit code a
// caller has to be able to branch on.
if (BaselineCommand.Handles(args))
{
    return BaselineCommand.Run(args, Console.Out, Console.Error);
}

// `inlining` is the other: it runs one arm in this process to read the JIT's decisions about it,
// which a BenchmarkDotNet run, out of process, cannot report.
if (InliningCommand.IsAskedFor(args))
{
    return await InliningCommand.RunAsync(args, Console.Out, Console.Error);
}

// `workload-fingerprints` writes what each hand-written class's [GlobalSetup] builds, for the
// fingerprint test to compare across two processes (ARCHITECTURE 21.5).
if (WorkloadFingerprintsCommand.Handles(args))
{
    return WorkloadFingerprintsCommand.Run(args, Console.Out, Console.Error);
}

// `retained` reads what each field of a prepared class holds on the heap, which BenchmarkDotNet's
// allocation column, counting what a timed call allocates, does not report (ARCHITECTURE 21.14).
if (RetainedSizesCommand.IsAskedFor(args))
{
    return RetainedSizesCommand.Run(args, Console.Out, Console.Error);
}

// `peak` reads how far one call of each arm raises the process's peak working set, which neither the allocation column
// nor the retained sizes report (ARCHITECTURE 21.14); it takes each reading alone, through `peak-case` in a fresh run.
if (PeakWorkingSetCommand.IsAskedFor(args))
{
    return PeakWorkingSetCommand.Run(args, Console.Out, Console.Error);
}

if (PeakWorkingSetCaseCommand.IsAskedFor(args))
{
    return PeakWorkingSetCaseCommand.Run(args, Console.Out, Console.Error);
}

BenchmarkSwitcher
    .FromAssembly(Assembly.GetExecutingAssembly())
    .Run(args, BenchmarkConfig.For(args));

return 0;
