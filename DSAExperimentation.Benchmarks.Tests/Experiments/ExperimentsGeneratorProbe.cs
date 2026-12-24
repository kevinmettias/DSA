using System.Reflection;
using System.Runtime.Loader;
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
    public static string GeneratedText(string holder, params string[] others) =>
        string.Concat(Driver().RunGenerators(Compiled(holder, others)).GetRunResult().GeneratedTrees.Select(tree => tree.ToString()));

    // The consuming assembly before generation, with any other sources of its own, referencing the family's assembly as an
    // image.
    public static CSharpCompilation Compiled(string holder, params string[] others)
    {
        var family = CSharpCompilation.Create(
            FamiliesAssembly, [CSharpSyntaxTree.ParseText(ExperimentsProbeConstants.Family)], Platform.Value, Library);
        using var image = new MemoryStream();
        var emitted = family.Emit(image);

        Assert.True(emitted.Success, string.Join(Environment.NewLine, emitted.Diagnostics));

        return CSharpCompilation.Create(
            ConsumerAssembly,
            [CSharpSyntaxTree.ParseText(ExperimentsProbeConstants.Suite), .. others.Prepend(holder).Select(source => CSharpSyntaxTree.ParseText(source))],
            [.. Platform.Value, MetadataReference.CreateFromImage(image.ToArray())],
            Library);
    }

    // Both generators over a family source and its consumer sources, emitted and loaded for the registration law:
    // the family image is made fresh from familySource, and every consumer source is the test's fixed holder or suite.
    public static LoadedProbe Loaded(string familySource, params string[] consumerSources)
    {
        var family = CSharpCompilation.Create(
            FamiliesAssembly, [CSharpSyntaxTree.ParseText(familySource)], Platform.Value, Library);
        using var familyImage = new MemoryStream();
        var familyEmit = family.Emit(familyImage);
        Assert.True(familyEmit.Success, string.Join(Environment.NewLine, familyEmit.Diagnostics));

        var consumer = CSharpCompilation.Create(
            ConsumerAssembly,
            [.. consumerSources.Select(source => CSharpSyntaxTree.ParseText(source))],
            [.. Platform.Value, MetadataReference.CreateFromImage(familyImage.ToArray())],
            Library);
        Driver().RunGeneratorsAndUpdateCompilation(consumer, out var generated, out _);

        using var consumerImage = new MemoryStream();
        var consumerEmit = generated.Emit(consumerImage);
        Assert.True(consumerEmit.Success, string.Join(Environment.NewLine, consumerEmit.Diagnostics));

        var context = new ProbeLoadContext();
        using var familyStream = new MemoryStream(familyImage.ToArray());
        context.LoadFromStream(familyStream);
        using var consumerStream = new MemoryStream(consumerImage.ToArray());

        return new LoadedProbe(context.LoadFromStream(consumerStream), context);
    }

    // A factory of the probe's family, read from metadata as the generators read it.
    public static IMethodSymbol Factory(Compilation compilation, string name) =>
        Family(compilation).GetMembers(name).OfType<IMethodSymbol>().Single();

    // The probe's family, read from metadata.
    public static INamedTypeSymbol Family(Compilation compilation) =>
        FamilyNamed(compilation, ExperimentsProbeConstants.FamilyName);

    // A named family the probe declares, read from metadata.
    public static INamedTypeSymbol FamilyNamed(Compilation compilation, string metadataName) =>
        compilation.GetTypeByMetadataName(metadataName)
            ?? throw new InvalidOperationException($"The probe declares no family {metadataName}.");

    // A class the probe marks.
    public static INamedTypeSymbol MarkedClass(Compilation compilation, string name) =>
        compilation.GetTypeByMetadataName(name) ?? throw new InvalidOperationException($"The probe declares no class {name}.");

    private static CSharpGeneratorDriver Driver() =>
        CSharpGeneratorDriver.Create(new LawConfigurationGenerator(), new ArmConfigurationGenerator());

    // The emitted consumer assembly in its own load context, so the test can discover its law facts and benchmark arms.
    public sealed class LoadedProbe(Assembly assembly, AssemblyLoadContext context) : IDisposable
    {
        /// <summary>Gets the emitted consumer assembly.</summary>
        public Assembly Assembly { get; } = assembly;

        /// <summary>Gets the type with the given metadata name, or throws naming it.</summary>
        public Type Type(string metadataName) =>
            Assembly.GetType(metadataName) ?? throw new InvalidOperationException($"The emitted assembly declares no {metadataName}.");

        /// <summary>Unloads the emitted assembly's load context.</summary>
        public void Dispose() => context.Unload();
    }

    // The platform's assemblies resolve to their loaded instances; the emitted family and consumer stay in this context.
    private sealed class ProbeLoadContext() : AssemblyLoadContext(isCollectible: true)
    {
        protected override Assembly? Load(AssemblyName assemblyName)
        {
            foreach (var assembly in Default.Assemblies)
            {
                if (string.Equals(assembly.GetName().Name, assemblyName.Name, StringComparison.Ordinal))
                {
                    return assembly;
                }
            }

            return null;
        }
    }
}
