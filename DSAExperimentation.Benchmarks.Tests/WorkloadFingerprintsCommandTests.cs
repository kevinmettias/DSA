namespace DSAExperimentation.Benchmarks.Tests;

// The `workload-fingerprints` verb's arguments (ARCHITECTURE 21.5). A run that would write the file
// builds every hand-written workload, so only its refusal is driven here; the two-process test
// drives the real pass through the executable.
public sealed partial class WorkloadFingerprintsCommandTests
{
    [Fact]
    public void Handles_TheFingerprintsVerb_IsTrue() =>
        Assert.True(WorkloadFingerprintsCommand.Handles([WorkloadFingerprintsCommand.Name]));

    [Fact]
    public void Handles_NoArgument_IsFalse() => Assert.False(WorkloadFingerprintsCommand.Handles([]));

    [Fact]
    public void Run_NoFilePath_IsAUsageError()
    {
        var error = new StringWriter();

        Assert.Equal(
            WorkloadFingerprintsCommand.UsageError,
            WorkloadFingerprintsCommand.Run([WorkloadFingerprintsCommand.Name], TextWriter.Null, error));
        Assert.NotEmpty(error.ToString());
    }
}
