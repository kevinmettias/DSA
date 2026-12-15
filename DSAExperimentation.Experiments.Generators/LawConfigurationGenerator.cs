using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp.Syntax;

namespace DSAExperimentation.Experiments.Generators;

// Phase 5's P5.2: a family's law configurations written from its declarations. A test project marks a static partial
// class with LawConfigurationsAttribute naming the family's declaration class, and this generator writes into it one
// nested class per configuration the family declares Verified - named as declared, deriving the family's law suite
// closed over the configuration's type, its Create calling the declaration's factory. The class marked keeps what a
// declaration cannot say: the seeds and other values a factory takes and the suite's Create does not supply.
/// <summary>Writes each marked class's law configurations from its family's declarations.</summary>
[Generator(LanguageNames.CSharp)]
public sealed class LawConfigurationGenerator : IIncrementalGenerator
{
    private const string Marker = "DSAExperimentation.Experiments.Declarations.LawConfigurationsAttribute";

    /// <inheritdoc/>
    public void Initialize(IncrementalGeneratorInitializationContext context)
    {
        var holders = context.SyntaxProvider.ForAttributeWithMetadataName(
            Marker,
            static (node, _) => node is ClassDeclarationSyntax,
            static (attributed, _) => LawConfigurationWriter.Write(attributed));

        context.RegisterSourceOutput(holders, static (output, source) => output.AddSource(source.HintName, source.Text));
    }
}
