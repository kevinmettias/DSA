using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp.Syntax;

namespace DSAExperimentation.Experiments.Generators;

// Phase 5's P5.3: a family's benchmark arms written from its declarations. A benchmark class marked
// ArmConfigurationsAttribute naming the family's declaration class, and holding one ArmTemplateAttribute method, gets
// one [Benchmark] arm per configuration the family declares benchmarked: named as declared, its body the template's
// over the configuration's closed type and factory call, the declared baseline marked so. The class keeps the workload
// and the values a factory takes - a seed, a capacity, a parameter BenchmarkDotNet sets.
/// <summary>Writes each marked benchmark class's arms from its family's declarations.</summary>
[Generator(LanguageNames.CSharp)]
public sealed class ArmConfigurationGenerator : IIncrementalGenerator
{
    private const string Marker = "DSAExperimentation.Experiments.Declarations.ArmConfigurationsAttribute";

    /// <inheritdoc/>
    public void Initialize(IncrementalGeneratorInitializationContext context)
    {
        var holders = context.SyntaxProvider.ForAttributeWithMetadataName(
            Marker,
            static (node, _) => node is ClassDeclarationSyntax,
            static (attributed, _) => ArmConfigurationWriter.Write(attributed));

        context.RegisterSourceOutput(holders, static (output, source) => output.AddSource(source.HintName, source.Text));
    }
}
