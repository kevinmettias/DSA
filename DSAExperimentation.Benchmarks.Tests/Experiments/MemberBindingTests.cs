using DSAExperimentation.Experiments.Generators;

namespace DSAExperimentation.Benchmarks.Tests.Experiments;

// How a factory parameter takes its value from the class a configuration is generated into, over
// ExperimentsGeneratorProbe: the benchmark class declares a constant First and a property Step, the law class a
// method Step and no First at all.
public sealed partial class MemberBindingTests
{
    private const string ReadFirst = "First";
    private const string ReadStep = "Step";
    private const string CalledFirst = "First()";
    private const string CalledStep = "Step()";
    private const string Received = "first";
    private const string ReceivedAndRead = "first, Step";

    // A law configuration receives what its suite's Create takes; an arm receives nothing.
    [Fact]
    public void ArgumentsFor_PassesWhatIsReceivedAndBindsTheRest()
    {
        var compilation = ExperimentsGeneratorProbe.Compiled(ExperimentsProbeConstants.ArmHolder);
        var stepped = ExperimentsGeneratorProbe.Factory(compilation, ExperimentsProbeConstants.SteppedFactory);
        var benchmarks = ExperimentsGeneratorProbe.MarkedClass(compilation, ExperimentsProbeConstants.ArmHolderName);

        Assert.Equal(ReceivedAndRead, MemberBinding.ArgumentsFor(stepped, [Received], [benchmarks]));
        Assert.Equal($"{ReadFirst}, {ReadStep}", MemberBinding.ArgumentsFor(stepped, [], [benchmarks]));
    }

    [Fact]
    public void ValueOf_ReadsAPropertyOrFieldAndCallsAnythingElse()
    {
        var compilation = ExperimentsGeneratorProbe.Compiled(ExperimentsProbeConstants.ArmHolder);
        var stepped = ExperimentsGeneratorProbe.Factory(compilation, ExperimentsProbeConstants.SteppedFactory);
        var benchmarks = ExperimentsGeneratorProbe.MarkedClass(compilation, ExperimentsProbeConstants.ArmHolderName);
        var laws = ExperimentsGeneratorProbe.MarkedClass(
            ExperimentsGeneratorProbe.Compiled(ExperimentsProbeConstants.LawHolder), ExperimentsProbeConstants.LawHolderName);

        Assert.Equal([ReadFirst, ReadStep], stepped.Parameters.Select(parameter => MemberBinding.ValueOf(parameter, [benchmarks])));
        Assert.Equal([CalledFirst, CalledStep], stepped.Parameters.Select(parameter => MemberBinding.ValueOf(parameter, [laws])));
    }
}
