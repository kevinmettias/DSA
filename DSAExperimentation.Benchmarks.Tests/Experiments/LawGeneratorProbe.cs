using DSAExperimentation.Experiments.Generators;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;

namespace DSAExperimentation.Benchmarks.Tests.Experiments;

// Small compilations for P5.2's law generator, laid out as the real projects are: LawProbeConstants' family in an
// assembly of its own, read from metadata, and a test assembly holding the family's law suite and the class marked to
// receive its configurations. The probes use the real declaration attributes, which the test host already loads.
internal static class LawGeneratorProbe
{
    private const string FamiliesAssembly = "ProbeFamilies";
    private const string TestsAssembly = "ProbeTests";

    private static readonly CSharpCompilationOptions Library = new(OutputKind.DynamicallyLinkedLibrary);

    // The platform and this repository's assemblies, the real declarations among them.
    private static readonly Lazy<MetadataReference[]> Platform = new(() =>
        [.. ((string?)AppContext.GetData("TRUSTED_PLATFORM_ASSEMBLIES") ?? string.Empty)
            .Split(Path.PathSeparator, StringSplitOptions.RemoveEmptyEntries)
            .Select(path => MetadataReference.CreateFromFile(path))]);

    // The compilation after the generator has run over it.
    public static Compilation Generated(string holder)
    {
        CSharpGeneratorDriver.Create(new LawConfigurationGenerator())
            .RunGeneratorsAndUpdateCompilation(TestCompilation(holder), out var generated, out _);

        return generated;
    }

    // Everything the generator wrote, as one text.
    public static string GeneratedText(string holder) =>
        string.Concat(CSharpGeneratorDriver.Create(new LawConfigurationGenerator()).RunGenerators(TestCompilation(holder))
            .GetRunResult().GeneratedTrees.Select(tree => tree.ToString()));

    // The test assembly before generation, referencing the family's assembly as an image.
    public static CSharpCompilation TestCompilation(string holder)
    {
        var family = CSharpCompilation.Create(
            FamiliesAssembly, [CSharpSyntaxTree.ParseText(LawProbeConstants.Family)], Platform.Value, Library);
        using var image = new MemoryStream();
        var emitted = family.Emit(image);

        Assert.True(emitted.Success, string.Join(Environment.NewLine, emitted.Diagnostics));

        return CSharpCompilation.Create(
            TestsAssembly,
            [CSharpSyntaxTree.ParseText(LawProbeConstants.Suite), CSharpSyntaxTree.ParseText(holder)],
            [.. Platform.Value, MetadataReference.CreateFromImage(image.ToArray())],
            Library);
    }

    // A factory of the probe's family, read from metadata as the generator reads it.
    public static IMethodSymbol Factory(Compilation compilation, string name) =>
        compilation.GetTypeByMetadataName(LawProbeConstants.FamilyName)?.GetMembers(name).OfType<IMethodSymbol>().Single()
            ?? throw new InvalidOperationException($"The probe's family declares no factory {name}.");

    // The class the probe marks.
    public static INamedTypeSymbol MarkedClass(Compilation compilation) =>
        compilation.GetTypeByMetadataName(LawProbeConstants.HolderName)
            ?? throw new InvalidOperationException($"The probe declares no class {LawProbeConstants.HolderName}.");
}
