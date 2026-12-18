using DSAExperimentation.Experiments.Generators;

namespace DSAExperimentation.Benchmarks.Tests.Experiments;

// The law suite as the generator reads it, over ExperimentsGeneratorProbe's compilation: which class is a suite, what a
// configuration derives, and how a factory's parameters bind.
public sealed partial class LawSuiteShapeTests
{
    // The probe suite's Create is protected and takes the first number.
    private const string SuiteAccess = "protected";
    private const string SuiteParameters = "int first";
    private const string Passed = "first";
    private const string PassedAndSupplied = "first, Step()";

    [Fact]
    public void Find_IsTheGenericAbstractClassDeclaringAnAbstractCreate()
    {
        var compilation = ExperimentsGeneratorProbe.Compiled(ExperimentsProbeConstants.LawHolder);
        var suite = LawSuiteShape.Find(compilation, ExperimentsProbeConstants.SuiteName);

        Assert.Equal(SuiteAccess, suite?.Access);
        Assert.Equal(SuiteParameters, suite?.Parameters);
        Assert.Null(LawSuiteShape.Find(compilation, ExperimentsProbeConstants.MissingSuiteName));
        Assert.Null(LawSuiteShape.Find(compilation, ExperimentsProbeConstants.LawHolderClass));
    }

    [Fact]
    public void DerivedFor_ClosesTheSuiteOverTheFactorysReturnType()
    {
        var compilation = ExperimentsGeneratorProbe.Compiled(ExperimentsProbeConstants.LawHolder);
        var suite = LawSuiteShape.Find(compilation, ExperimentsProbeConstants.SuiteName);

        Assert.Equal(
            $"global::{ExperimentsProbeConstants.LawHolderNamespace}.{ExperimentsProbeConstants.SuiteName}<global::{ExperimentsProbeConstants.CounterName}>",
            suite?.DerivedFor(ExperimentsGeneratorProbe.Factory(compilation, ExperimentsProbeConstants.PlainFactory)));
    }

    // A parameter the suite's Create takes is passed through; one it does not is the member of that name, capitalized.
    [Fact]
    public void ArgumentsFor_PassesWhatTheSuiteTakesAndCallsAMemberForTheRest()
    {
        var compilation = ExperimentsGeneratorProbe.Compiled(ExperimentsProbeConstants.LawHolder);
        var suite = LawSuiteShape.Find(compilation, ExperimentsProbeConstants.SuiteName);

        Assert.Equal(Passed, suite?.ArgumentsFor(ExperimentsGeneratorProbe.Factory(compilation, ExperimentsProbeConstants.PlainFactory), [ExperimentsGeneratorProbe.MarkedClass(compilation, ExperimentsProbeConstants.LawHolderName)]));
        Assert.Equal(PassedAndSupplied, suite?.ArgumentsFor(ExperimentsGeneratorProbe.Factory(compilation, ExperimentsProbeConstants.SteppedFactory), [ExperimentsGeneratorProbe.MarkedClass(compilation, ExperimentsProbeConstants.LawHolderName)]));
    }
}
