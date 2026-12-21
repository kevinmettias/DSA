using System.Diagnostics;
using System.Reflection;

using BenchmarkDotNet.Attributes;
using BenchmarkDotNet.Running;

namespace DSAExperimentation.Benchmarks;

// A benchmark case's peak working set (ARCHITECTURE 21.14), read in this process: the process's high-water mark once the
// harness is prepared as BenchmarkDotNet prepares an invocation, and again once the arm has run one call. The operating
// system keeps one high-water mark per process and never lowers it, so the reading is how far one call raises the mark
// above the prepared state: the call at its fullest - what it builds, the garbage the collector has not yet taken back
// and the code the JIT compiles for it - beyond what preparation already reached. A preparation whose transient garbage
// peaked higher hides that much of the call, so the rise is a lower bound on what the call needs. An earlier reading's
// mark would hide a later one in the same way, so each reading is taken alone (PeakWorkingSetCaseCommand).
internal static class PeakWorkingSet
{
    private const BindingFlags AnySetup =
        BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Instance | BindingFlags.Static | BindingFlags.DeclaredOnly;

    /// <summary>One reading: the high-water mark, in bytes, once prepared and once the arm has run.</summary>
    /// <param name="Prepared">The mark after the global and iteration setups.</param>
    /// <param name="Ran">The mark after one call of the arm.</param>
    internal readonly record struct Reading(long Prepared, long Ran);

    /// <summary>Prepares the case, then reads the mark on each side of one call of its arm.</summary>
    /// <param name="benchmarkCase">The case to read: its class, parameters and arm.</param>
    /// <returns>The two marks.</returns>
    internal static Reading Of(BenchmarkCase benchmarkCase)
    {
        ArgumentNullException.ThrowIfNull(benchmarkCase);
        var instance = Prepared(benchmarkCase);
        var prepared = HighWaterMark();

        return ReadingOfOneCall(benchmarkCase, instance, prepared);
    }

    // The harness after its global setups and then the iteration setups that target the arm, as BenchmarkDotNet runs them
    // before an iteration: an arm that consumes what its iteration setup builds would otherwise run over nothing.
    private static object Prepared(BenchmarkCase benchmarkCase)
    {
        var instance = WorkloadFingerprint.Prepare(benchmarkCase);
        var arm = benchmarkCase.Descriptor.WorkloadMethod.Name;
        var setups = benchmarkCase.Descriptor.Type.GetMethods(AnySetup)
            .Where(method => method.GetCustomAttribute<IterationSetupAttribute>() is { } setup
                && (setup.Targets.Length == 0 || setup.Targets.Contains(arm, StringComparer.Ordinal)))
            .OrderBy(method => method.MetadataToken);

        foreach (var setup in setups)
        {
            setup.Invoke(setup.IsStatic ? null : instance, BindingFlags.DoNotWrapExceptions, binder: null, parameters: null, culture: null);
        }

        return instance;
    }

    // The prepared mark beside the mark once the arm has run one call. A peak cannot fall below the
    // mark already reached, so a lagging OS reading is floored there rather than reported as a drop.
    private static Reading ReadingOfOneCall(BenchmarkCase benchmarkCase, object instance, long prepared)
    {
        RunArm(benchmarkCase, instance);

        return new(prepared, Math.Max(prepared, HighWaterMark()));
    }

    // One call of the arm, handed the case's [Arguments] values in order, and waited for if it returns a task.
    private static void RunArm(BenchmarkCase benchmarkCase, object instance)
    {
        var arm = benchmarkCase.Descriptor.WorkloadMethod;
        object?[] arguments = [.. benchmarkCase.Parameters.Items.Where(parameter => parameter.IsArgument).Select(parameter => parameter.Value)];
        var result = arm.Invoke(arm.IsStatic ? null : instance, BindingFlags.DoNotWrapExceptions, binder: null, arguments, culture: null);

        if (result is Task task)
        {
            task.GetAwaiter().GetResult();
        }
    }

    // The process's peak working set as the operating system reports it now.
    private static long HighWaterMark()
    {
        using var current = Process.GetCurrentProcess();

        return current.PeakWorkingSet64;
    }
}
