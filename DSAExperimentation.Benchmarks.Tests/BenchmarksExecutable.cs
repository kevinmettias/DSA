using System.Diagnostics;
using System.Runtime.InteropServices;

namespace DSAExperimentation.Benchmarks.Tests;

// The benchmark executable started on its own, for the tests that need it apart from the test host: comparing what two
// runs build (WorkloadFingerprintTests), and reading the heap with nothing else allocating beside the reading
// (RetainedSizeLinesTests). It runs under the host `dotnet test` itself runs under, from the benchmarks assembly copied
// beside the tests, with its standard output and error redirected.
internal static class BenchmarksExecutable
{
    private const string BenchmarksAssembly = "DSAExperimentation.Benchmarks.dll";
    private const string NotStartedMessage = "The benchmark executable could not be started.";

    // The SDK names the host its children should use in this variable.
    private const string HostPathVariable = "DOTNET_HOST_PATH";

    private const string ParentDirectory = "..";
    private const string WindowsHost = "dotnet.exe";
    private const string Host = "dotnet";

    public static Process Start(IEnumerable<string> arguments)
    {
        var start = new ProcessStartInfo(DotnetHost())
        {
            RedirectStandardError = true,
            RedirectStandardOutput = true,
            UseShellExecute = false,
        };

        start.ArgumentList.Add(Path.Combine(AppContext.BaseDirectory, BenchmarksAssembly));

        foreach (var argument in arguments)
        {
            start.ArgumentList.Add(argument);
        }

        return Process.Start(start) ?? throw new InvalidOperationException(NotStartedMessage);
    }

    // The SDK sets the host path for its children, and the runtime directory's own host is three levels above it when
    // that variable is absent.
    private static string DotnetHost()
    {
        if (Environment.GetEnvironmentVariable(HostPathVariable) is { Length: > 0 } configured && File.Exists(configured))
        {
            return configured;
        }

        var root = Path.GetFullPath(Path.Combine(RuntimeEnvironment.GetRuntimeDirectory(), ParentDirectory, ParentDirectory, ParentDirectory));
        var host = Path.Combine(root, OperatingSystem.IsWindows() ? WindowsHost : Host);

        return File.Exists(host) ? host : Host;
    }
}
