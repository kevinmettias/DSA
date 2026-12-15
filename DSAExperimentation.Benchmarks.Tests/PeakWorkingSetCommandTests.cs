namespace DSAExperimentation.Benchmarks.Tests;

// The `peak` verb's arguments (ARCHITECTURE 21.14): it needs at least one class, and refuses a name that is not a
// hand-written benchmark class, naming it. Its lines are PeakWorkingSetTests' subject.
public sealed partial class PeakWorkingSetCommandTests
{
    private const string UnknownClass = "NoSuchBenchmarks";

    [Fact]
    public void IsAskedFor_ThePeakVerb_IsTrue() => Assert.True(PeakWorkingSetCommand.IsAskedFor([PeakWorkingSetCommand.Name]));

    [Fact]
    public void IsAskedFor_NoArgument_IsFalse() => Assert.False(PeakWorkingSetCommand.IsAskedFor([]));

    [Fact]
    public void Run_NoClass_IsAUsageError()
    {
        var error = new StringWriter();

        Assert.Equal(PeakWorkingSetCommand.UsageError, PeakWorkingSetCommand.Run([PeakWorkingSetCommand.Name], TextWriter.Null, error));
        Assert.NotEmpty(error.ToString());
    }

    [Fact]
    public void Run_AnUnknownClass_IsAUsageErrorNamingIt()
    {
        var error = new StringWriter();

        Assert.Equal(PeakWorkingSetCommand.UsageError, PeakWorkingSetCommand.Run([PeakWorkingSetCommand.Name, UnknownClass], TextWriter.Null, error));
        Assert.Contains(UnknownClass, error.ToString(), StringComparison.Ordinal);
    }
}
