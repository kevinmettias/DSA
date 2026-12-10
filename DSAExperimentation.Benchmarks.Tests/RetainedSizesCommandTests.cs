namespace DSAExperimentation.Benchmarks.Tests;

// The `retained` verb's arguments (ARCHITECTURE 21.14): it needs at least one class, and refuses a name that is not a
// hand-written benchmark class, naming it. The lines themselves are RetainedSizeLinesTests' subject.
public sealed partial class RetainedSizesCommandTests
{
    private const string UnknownClass = "NoSuchBenchmarks";

    [Fact]
    public void IsAskedFor_TheRetainedVerb_IsTrue() => Assert.True(RetainedSizesCommand.IsAskedFor([RetainedSizesCommand.Name]));

    [Fact]
    public void IsAskedFor_NoArgument_IsFalse() => Assert.False(RetainedSizesCommand.IsAskedFor([]));

    [Fact]
    public void Run_NoClass_IsAUsageError()
    {
        var error = new StringWriter();

        Assert.Equal(RetainedSizesCommand.UsageError, RetainedSizesCommand.Run([RetainedSizesCommand.Name], TextWriter.Null, error));
        Assert.NotEmpty(error.ToString());
    }

    [Fact]
    public void Run_AnUnknownClass_IsAUsageErrorNamingIt()
    {
        var error = new StringWriter();

        Assert.Equal(RetainedSizesCommand.UsageError, RetainedSizesCommand.Run([RetainedSizesCommand.Name, UnknownClass], TextWriter.Null, error));
        Assert.Contains(UnknownClass, error.ToString(), StringComparison.Ordinal);
    }
}
