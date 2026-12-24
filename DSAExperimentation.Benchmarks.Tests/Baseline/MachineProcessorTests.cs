using DSAExperimentation.Benchmarks.Baseline;

namespace DSAExperimentation.Benchmarks.Tests.Baseline;

// Which name it is depends on the machine the test runs on, so only what every machine shares is asserted.
public sealed class MachineProcessorTests
{
    [Fact]
    public void Name_IsTheSameEachTimeAndSaysHowManyCoresThereAre()
    {
        var name = MachineProcessor.Name();

        Assert.Equal(name, MachineProcessor.Name());
        Assert.True(!OperatingSystem.IsWindows() || name is not null);
        Assert.True(name is null || name.EndsWith($", {Environment.ProcessorCount} logical cores", StringComparison.Ordinal));
        Assert.True(name is null || BenchmarkRun.ProcessorOf($"{name}{BenchmarkRun.HostSeparator}.NET") == name);
    }
}
