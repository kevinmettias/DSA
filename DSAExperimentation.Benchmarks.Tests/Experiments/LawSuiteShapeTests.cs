using DSAExperimentation.Experiments.Generators;

namespace DSAExperimentation.Benchmarks.Tests.Experiments;

// The law suite as the generator reads it, over LawGeneratorProbe's compilation: which class is a suite, what a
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
        var compilation = LawGeneratorProbe.TestCompilation(LawProbeConstants.Holder);
        var suite = LawSuiteShape.Find(compilation, LawProbeConstants.SuiteName);

        Assert.Equal(SuiteAccess, suite?.Access);
        Assert.Equal(SuiteParameters, suite?.Parameters);
        Assert.Null(LawSuiteShape.Find(compilation, LawProbeConstants.MissingSuiteName));
        Assert.Null(LawSuiteShape.Find(compilation, LawProbeConstants.HolderClass));
    }

    [Fact]
    public void DerivedFor_ClosesTheSuiteOverTheFactorysReturnType()
    {
        var compilation = LawGeneratorProbe.TestCompilation(LawProbeConstants.Holder);
        var suite = LawSuiteShape.Find(compilation, LawProbeConstants.SuiteName);

        Assert.Equal(
            $"global::{LawProbeConstants.HolderNamespace}.{LawProbeConstants.SuiteName}<global::{LawProbeConstants.CounterName}>",
            suite?.DerivedFor(LawGeneratorProbe.Factory(compilation, LawProbeConstants.PlainFactory)));
    }

    // A parameter the suite's Create takes is passed through; one it does not is the member of that name, capitalized.
    [Fact]
    public void ArgumentsFor_PassesWhatTheSuiteTakesAndCallsAMemberForTheRest()
    {
        var compilation = LawGeneratorProbe.TestCompilation(LawProbeConstants.Holder);
        var suite = LawSuiteShape.Find(compilation, LawProbeConstants.SuiteName);

        Assert.Equal(Passed, suite?.ArgumentsFor(LawGeneratorProbe.Factory(compilation, LawProbeConstants.PlainFactory)));
        Assert.Equal(PassedAndSupplied, suite?.ArgumentsFor(LawGeneratorProbe.Factory(compilation, LawProbeConstants.SteppedFactory)));
    }
}
