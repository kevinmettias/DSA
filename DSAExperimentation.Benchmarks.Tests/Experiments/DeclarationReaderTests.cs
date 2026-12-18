using DSAExperimentation.Experiments.Generators;
using Microsoft.CodeAnalysis;

namespace DSAExperimentation.Benchmarks.Tests.Experiments;

// The probe family's declarations as the generators read them from metadata (ExperimentsGeneratorProbe).
public sealed partial class DeclarationReaderTests
{
    private const string LawSuite = "LawSuite";
    private const string Benchmark = "Benchmark";
    private const string Incomparable = "Incomparable";
    private const string Benchmarked = "Benchmarked";
    private const string Baseline = "Baseline";

    [Fact]
    public void FamilyOf_IsTheFamilyTheMarkNames() =>
        Assert.Contains(
            $"from {ExperimentsProbeConstants.FamilyName}:",
            ExperimentsGeneratorProbe.GeneratedText(ExperimentsProbeConstants.ArmHolder),
            StringComparison.Ordinal);

    [Fact]
    public void FamilyArgument_IsWhatTheFamilyAttributeSetsByName()
    {
        var family = ExperimentsGeneratorProbe.Family(ExperimentsGeneratorProbe.Compiled(ExperimentsProbeConstants.LawHolder));

        Assert.Equal(ExperimentsProbeConstants.SuiteName, DeclarationReader.FamilyArgument(family, LawSuite));
        Assert.Equal(ExperimentsProbeConstants.ArmHolderClass, DeclarationReader.FamilyArgument(family, Benchmark));
        Assert.Null(DeclarationReader.FamilyArgument(family, Incomparable));
    }

    [Fact]
    public void ConfigurationsOf_IsEachDeclaringFactoryInDeclarationOrder() =>
        Assert.Equal(
            [ExperimentsProbeConstants.PlainFactory, ExperimentsProbeConstants.SteppedFactory, ExperimentsProbeConstants.UnlawfulFactory, ExperimentsProbeConstants.DoubledFactory],
            Declared().Select(declared => declared.Factory.Name));

    [Fact]
    public void NameOf_IsTheDeclaredNameNotTheFactorys() =>
        Assert.Equal(
            [ExperimentsProbeConstants.PlainFactory, ExperimentsProbeConstants.SteppedFactory, ExperimentsProbeConstants.BenchmarkedName, ExperimentsProbeConstants.DoubledFactory],
            Declared().Select(declared => DeclarationReader.NameOf(declared.Factory, declared.Facts)));

    [Fact]
    public void IsVerified_ReadsTheStatusByItsMembersName() =>
        Assert.Equal([true, true, false, true], Declared().Select(declared => DeclarationReader.IsVerified(declared.Facts)));

    [Fact]
    public void IsSet_IsTrueOnlyForAFlagSetTrue()
    {
        var declared = Declared();

        Assert.Equal([true, true, true, false], declared.Select(configuration => DeclarationReader.IsSet(configuration.Facts, Benchmarked)));
        Assert.Equal([true, false, false, false], declared.Select(configuration => DeclarationReader.IsSet(configuration.Facts, Baseline)));
    }

    [Fact]
    public void LawSuiteArgumentsOf_IsWhatTheConfigurationSuppliesAfterItsClosedType()
    {
        var compilation = ExperimentsGeneratorProbe.Compiled(ExperimentsProbeConstants.LawHolder);
        var ordered = ExperimentsGeneratorProbe.FamilyNamed(compilation, "Probe.Families.OrderedConfigurations");
        var (_, facts) = DeclarationReader.ConfigurationsOf(ordered).Single();

        Assert.Equal("int", Assert.Single(DeclarationReader.LawSuiteArgumentsOf(facts)).ToDisplayString());
        Assert.Empty(DeclarationReader.LawSuiteArgumentsOf(Declared().Select(declared => declared.Facts).First()));
    }

    private static List<(IMethodSymbol Factory, AttributeData Facts)> Declared() =>
        [.. DeclarationReader.ConfigurationsOf(ExperimentsGeneratorProbe.Family(ExperimentsGeneratorProbe.Compiled(ExperimentsProbeConstants.LawHolder)))];
}
