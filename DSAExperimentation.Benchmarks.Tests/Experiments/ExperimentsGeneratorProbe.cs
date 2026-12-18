using DSAExperimentation.Experiments.Generators;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;

namespace DSAExperimentation.Benchmarks.Tests.Experiments;

// Small compilations for phase 5's generators, laid out as the real projects are: ExperimentsProbeConstants' family in
// an assembly of its own, read from metadata, and a consuming assembly holding the law suite and a marked class. Both
// generators run over it, each acting on its own mark. The probes use the real declaration attributes, and BenchmarkDotNet
// for the arms' attribute, both of which the test host already loads.
internal static class ExperimentsGeneratorProbe
{
    private const string FamiliesAssembly = "ProbeFamilies";
    private const string ConsumerAssembly = "ProbeConsumer";

    private static readonly CSharpCompilationOptions Library = new(OutputKind.DynamicallyLinkedLibrary);

    // The platform and this repository's assemblies, the real declarations among them.
    private static readonly Lazy<MetadataReference[]> Platform = new(() =>
        [.. ((string?)AppContext.GetData("TRUSTED_PLATFORM_ASSEMBLIES") ?? string.Empty)
            .Split(Path.PathSeparator, StringSplitOptions.RemoveEmptyEntries)
            .Select(path => MetadataReference.CreateFromFile(path))]);

    // The compilation after both generators have run over it.
    public static Compilation Generated(string holder)
    {
        Driver().RunGeneratorsAndUpdateCompilation(Compiled(holder), out var generated, out _);

        return generated;
    }

    // Everything the generators wrote, as one text.
    public static string GeneratedText(string holder) =>
        string.Concat(Driver().RunGenerators(Compiled(holder)).GetRunResult().GeneratedTrees.Select(tree => tree.ToString()));

    // The consuming assembly before generation, referencing the family's assembly as an image.
    public static CSharpCompilation Compiled(string holder)
    {
        var family = CSharpCompilation.Create(
            FamiliesAssembly, [CSharpSyntaxTree.ParseText(ExperimentsProbeConstants.Family)], Platform.Value, Library);
        using var image = new MemoryStream();
        var emitted = family.Emit(image);

        Assert.True(emitted.Success, string.Join(Environment.NewLine, emitted.Diagnostics));

        return CSharpCompilation.Create(
            ConsumerAssembly,
            [CSharpSyntaxTree.ParseText(ExperimentsProbeConstants.Suite), CSharpSyntaxTree.ParseText(holder)],
            [.. Platform.Value, MetadataReference.CreateFromImage(image.ToArray())],
            Library);
    }

    // A factory of the probe's family, read from metadata as the generators read it.
    public static IMethodSymbol Factory(Compilation compilation, string name) =>
        Family(compilation).GetMembers(name).OfType<IMethodSymbol>().Single();

    // The probe's family, read from metadata.
    public static INamedTypeSymbol Family(Compilation compilation) =>
        compilation.GetTypeByMetadataName(ExperimentsProbeConstants.FamilyName)
            ?? throw new InvalidOperationException($"The probe declares no family {ExperimentsProbeConstants.FamilyName}.");

    // A class the probe marks.
    public static INamedTypeSymbol MarkedClass(Compilation compilation, string name) =>
        compilation.GetTypeByMetadataName(name) ?? throw new InvalidOperationException($"The probe declares no class {name}.");

    private static CSharpGeneratorDriver Driver() =>
        CSharpGeneratorDriver.Create(new LawConfigurationGenerator(), new ArmConfigurationGenerator());
}
