using DSAExperimentation.Experiments.Generators;

namespace DSAExperimentation.Benchmarks.Tests.Experiments;

// The arm template as the generator reads it, over ExperimentsGeneratorProbe's benchmark class: which method is the
// template, and how a configuration takes its type parameter's and its parameter's places.
public sealed partial class ArmTemplateTests
{
    private const string TemplateName = "Arm";
    private const string ClosedCounter = $"global::{ExperimentsProbeConstants.CounterName}";
    private const string FactoryCall = "Made()";
    private const string TemplateReturnType = "int";
    private const string Body = $"{FactoryCall}.First + _script.Length";

    [Fact]
    public void Find_IsTheMarkedGenericMethodWhoseBodyIsOneExpression()
    {
        var compilation = ExperimentsGeneratorProbe.Compiled(ExperimentsProbeConstants.ArmHolder);

        Assert.Equal(TemplateName, ArmTemplate.Find(ExperimentsGeneratorProbe.MarkedClass(compilation, ExperimentsProbeConstants.ArmHolderName))?.Name);
        Assert.Null(ArmTemplate.Find(ExperimentsGeneratorProbe.Family(compilation)));
    }

    [Fact]
    public void ReturnTypeFor_IsTheTemplatesWithTheClosedTypeForItsTypeParameter() =>
        Assert.Equal(TemplateReturnType, Template().ReturnTypeFor(ClosedCounter));

    [Fact]
    public void BodyFor_PutsTheFactorysCallInPlaceOfTheConfiguration() =>
        Assert.Equal(Body, Template().BodyFor(ClosedCounter, FactoryCall));

    private static ArmTemplate Template() =>
        ArmTemplate.Find(ExperimentsGeneratorProbe.MarkedClass(
            ExperimentsGeneratorProbe.Compiled(ExperimentsProbeConstants.ArmHolder), ExperimentsProbeConstants.ArmHolderName))
            ?? throw new InvalidOperationException("The probe's benchmark class declares no template.");
}
