using System.Collections.Generic;
using System.Linq;
using Microsoft.CodeAnalysis;

namespace DSAExperimentation.Experiments.Generators;

// One marked class's law configurations, read from its family's declarations (DeclarationReader). The family names its
// law suite (LawSuiteShape); each factory whose configuration is declared Verified becomes one configuration (LawText).
// A configuration declared anything else is no law configuration and is not written. A class or family the writer
// cannot read becomes an #error naming the class marked.
internal static class LawConfigurationWriter
{
    private const string LawSuiteArgument = "LawSuite";

    /// <summary>The marked class's hint name and generated part.</summary>
    public static (string HintName, string Text) Write(GeneratorAttributeSyntaxContext attributed)
    {
        if (attributed.TargetSymbol is not INamedTypeSymbol holder)
        {
            return (LawGeneratorConstants.HintName, LawText.Refusal(attributed.TargetSymbol, LawGeneratorConstants.MarksNoClass));
        }

        var family = DeclarationReader.FamilyOf(attributed);

        return (LawText.HintOf(holder), TextOf(holder, family, attributed.SemanticModel.Compilation));
    }

    private static string TextOf(INamedTypeSymbol holder, INamedTypeSymbol? family, Compilation compilation)
    {
        if (family is null)
        {
            return LawText.Refusal(holder, LawGeneratorConstants.NamesNoFamily);
        }

        if (holder.ContainingType is not null)
        {
            return LawText.Refusal(holder, LawGeneratorConstants.IsNested);
        }

        var lawSuite = DeclarationReader.FamilyArgument(family, LawSuiteArgument);

        if (lawSuite is null || LawSuiteShape.Find(compilation, lawSuite) is not { } suite)
        {
            return LawText.Refusal(holder, $"names {family.Name}, whose law suite '{lawSuite}' {LawSuiteShape.WhyNone(compilation, lawSuite)}");
        }

        var configurations = new List<string>();

        foreach (var declared in DeclarationReader.ConfigurationsOf(family).Where(declared => DeclarationReader.IsVerified(declared.Facts)))
        {
            var configurationSuiteName = DeclarationReader.LawSuiteOf(declared.Facts) ?? lawSuite;
            var configurationSuite = configurationSuiteName == lawSuite
                ? suite
                : LawSuiteShape.Find(compilation, configurationSuiteName);

            if (configurationSuite is null)
            {
                return LawText.Refusal(
                    holder,
                    $"names {family.Name}, whose configuration {DeclarationReader.NameOf(declared.Factory, declared.Facts)} names law suite '{configurationSuiteName}', which {LawSuiteShape.WhyNone(compilation, configurationSuiteName)}");
            }

            var extra = DeclarationReader.LawSuiteArgumentsOf(declared.Facts);
            var expected = configurationSuite.Arity == 0 ? 0 : configurationSuite.Arity - 1;

            if (extra.Count != expected)
            {
                return LawText.Refusal(
                    holder,
                    $"names {family.Name}, whose law suite '{configurationSuiteName}' takes {configurationSuite.Arity} type parameters, but {DeclarationReader.NameOf(declared.Factory, declared.Facts)} supplies {extra.Count} law-suite arguments after its closed type");
            }

            configurations.Add(ConfigurationOf(declared.Factory, declared.Facts, configurationSuite, holder, extra));
        }

        return LawText.Holder(holder, family, lawSuite, configurations);
    }

    // One configuration, its unsupplied values bound in the marked class or a hand-written part of its own class.
    private static string ConfigurationOf(
        IMethodSymbol factory,
        AttributeData facts,
        LawSuiteShape suite,
        INamedTypeSymbol holder,
        IReadOnlyList<ITypeSymbol> lawSuiteArguments)
    {
        var name = DeclarationReader.NameOf(factory, facts);
        INamedTypeSymbol[] scopes = [holder, .. holder.GetTypeMembers(name)];

        return LawText.Configuration(name, factory, suite, scopes, lawSuiteArguments);
    }
}
