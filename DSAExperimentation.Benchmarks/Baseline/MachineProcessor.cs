using Microsoft.Win32;

namespace DSAExperimentation.Benchmarks.Baseline;

// The name of the processor this program runs on. BenchmarkDotNet asks a Windows tool that newer versions of Windows
// no longer have, and then writes "Unknown processor" for every machine. The registry still has the name.
//
// PROCESSOR_IDENTIFIER names only a family, which the i9-13900K shares with the i9-14900K, so it is the second choice.
// The number of logical cores goes with either name, because a machine that runs on fewer of them is another machine to a
// benchmark.
internal static class MachineProcessor
{
    private const string NameKey = @"HKEY_LOCAL_MACHINE\HARDWARE\DESCRIPTION\System\CentralProcessor\0";
    private const string NameValue = "ProcessorNameString";
    private const string FamilyVariable = "PROCESSOR_IDENTIFIER";

    // Null when the machine does not say, which is not the same as a machine of an unknown kind.
    public static string? Name()
    {
        var name = OperatingSystem.IsWindows() ? Registry.GetValue(NameKey, NameValue, null) as string : null;
        name = string.IsNullOrWhiteSpace(name) ? Environment.GetEnvironmentVariable(FamilyVariable) : name;

        return string.IsNullOrWhiteSpace(name) ? null : $"{name.Trim()}, {Environment.ProcessorCount} logical cores";
    }
}
