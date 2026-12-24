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

    // A second abstract class of the suite's name, in another namespace, leaves open which one is meant. The marked class
    // becomes an error that names both.
    [Fact]
    public void Find_TwoSuitesOfOneName_IsNoneAndTheGeneratorNamesBoth()
    {
        const string Other = $"namespace Elsewhere {{ public abstract class {ExperimentsProbeConstants.SuiteName}<T> {{ protected abstract T Create(int first); }} }}";
        var compilation = ExperimentsGeneratorProbe.Compiled(ExperimentsProbeConstants.LawHolder, Other);
        var text = ExperimentsGeneratorProbe.GeneratedText(ExperimentsProbeConstants.LawHolder, Other);

        Assert.Null(LawSuiteShape.Find(compilation, ExperimentsProbeConstants.SuiteName));
        Assert.Contains("#error", text, StringComparison.Ordinal);
        Assert.Contains($"Elsewhere.{ExperimentsProbeConstants.SuiteName}<T>", text, StringComparison.Ordinal);
        Assert.Contains($"{ExperimentsProbeConstants.LawHolderNamespace}.{ExperimentsProbeConstants.SuiteName}<", text, StringComparison.Ordinal);
        Assert.DoesNotContain("#error", ExperimentsGeneratorProbe.GeneratedText(ExperimentsProbeConstants.LawHolder), StringComparison.Ordinal);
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
