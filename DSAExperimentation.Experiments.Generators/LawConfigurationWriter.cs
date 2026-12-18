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
            return LawText.Refusal(holder, $"names {family.Name}, whose law suite '{lawSuite}' is no generic abstract class of one type parameter declaring an abstract Create here");
        }

        var configurations = DeclarationReader.ConfigurationsOf(family)
            .Where(declared => DeclarationReader.IsVerified(declared.Facts))
            .Select(declared => ConfigurationOf(declared.Factory, declared.Facts, suite, holder));

        return LawText.Holder(holder, family, lawSuite, configurations);
    }

    // One configuration, its unsupplied values bound in the marked class or a hand-written part of its own class.
    private static string ConfigurationOf(IMethodSymbol factory, AttributeData facts, LawSuiteShape suite, INamedTypeSymbol holder)
    {
        var name = DeclarationReader.NameOf(factory, facts);
        INamedTypeSymbol[] scopes = [holder, .. holder.GetTypeMembers(name)];

        return LawText.Configuration(name, factory, suite, scopes);
    }
}
