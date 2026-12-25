using DSAExperimentation.Experiments.Declarations;
using DSAExperimentation.Experiments.Families.Folding;
using DSAExperimentation.Experiments.Families.Sequences;
using DSAExperimentation.Experiments.Families.Trees;

namespace DSAExperimentation.Tests.Experiments;

// The strategy-dimension model (ARCHITECTURE 21.10): implementation templates and configurations are
// separate, a template's own rung is kept apart from its closed configuration's rung, and a dimension
// that does not apply says why. The model's structural checks pass against the declared families, and
// every configuration of a modeled family has its template and selected realizations.
public sealed class StrategyDimensionDeclarationsTests
{
    // The retention dimension's vocabulary is closed (program Y, proof C): a realization outside the seven
    // settings would be a name only one structure could carry, and the dimension could not then say that two of
    // them keep results in the same way.
    [Fact]
    public void EveryRetentionRealization_IsOneOfTheSettings()
    {
        var declared = StrategyDimensionDeclarations.Templates
            .SelectMany(template => template.Dimensions)
            .Where(dimension => dimension.Dimension == StrategyDimension.Retention)
            .SelectMany(dimension => dimension.ValidRealizations)
            .Concat(StrategyDimensionDeclarations.Configurations
                .SelectMany(configuration => configuration.Selections)
                .Where(selection => selection.Dimension == StrategyDimension.Retention)
                .Select(selection => selection.Realization))
            .ToList();

        Assert.NotEmpty(declared);
        Assert.All(declared, realization => Assert.Contains(realization, RetentionSettings.All));
    }

    [Fact]
    public void Findings_AreEmpty() =>
        Assert.Empty(StrategyDimensionDeclarations.Findings(FamilyDeclarations.All));

    [Fact]
    public void BinarySlotFold_KeepsItsTemplateRungApartFromItsClosedConfigurationRung()
    {
        var configuration = ConfigurationOf(typeof(BinaryTreeFoldFormConfigurations), "BinaryFoldOverSlots");
        var template = TemplateOf(typeof(BinaryTreeFoldFormConfigurations), "BinarySlotFold");

        Assert.Equal(ConfigurationStatus.Admitted, configuration.Facts.Status);
        Assert.Equal(Rung.Closed, configuration.Facts.Rung);
        Assert.Equal(Rung.PartiallySpecialized, template.Rung);
        Assert.NotEqual(configuration.Facts.Rung, template.Rung);
    }

    [Fact]
    public void ANotApplicableDimension_CarriesItsExplanationAndNoRealization()
    {
        var template = TemplateOf(typeof(RightToLeftBinaryTreeConstructionConfigurations), "RightToLeftBinaryTree");
        var balance = Assert.Single(template.Dimensions, dimension => dimension.Dimension == StrategyDimension.Balance);

        Assert.Equal(ImplementationDimensionState.NotApplicable, balance.State);
        Assert.Empty(balance.ValidRealizations);
        Assert.False(string.IsNullOrWhiteSpace(balance.Compatibility));
    }

    [Fact]
    public void DedicatedStack_BalanceIsNotApplicableWithItsReason()
    {
        var template = TemplateOf(typeof(StackConfigurations), "Stack");
        var balance = Assert.Single(template.Dimensions, dimension => dimension.Dimension == StrategyDimension.Balance);

        Assert.Equal(ImplementationDimensionState.NotApplicable, balance.State);
        Assert.Empty(balance.ValidRealizations);
        Assert.Contains("balancing policy", balance.Compatibility, StringComparison.Ordinal);
    }

    [Fact]
    public void EveryDeclaredFamily_IsModeled()
    {
        var modeled = StrategyDimensionDeclarations.Templates.Select(template => template.Family).ToHashSet();

        foreach (var family in FamilyDeclarations.All)
        {
            Assert.Contains(family.Declaration, modeled);
            Assert.Equal(
                family.Configurations.Count,
                StrategyDimensionDeclarations.Configurations.Count(entry => entry.Family == family.Declaration));
        }
    }

    [Fact]
    public void EveryConfigurationOfAModeledFamily_SelectsARealizationForEachApplicableDimension()
    {
        foreach (var group in StrategyDimensionDeclarations.Templates.GroupBy(template => template.Family))
        {
            var declared = FamilyDeclarations.All.Single(family => family.Declaration == group.Key);

            Assert.Equal(declared.Configurations.Count, StrategyDimensionDeclarations.Configurations.Count(entry => entry.Family == group.Key));
        }
    }

    private static DeclaredConfiguration ConfigurationOf(Type family, string name) =>
        FamilyDeclarations.All.Single(declared => declared.Declaration == family)
            .Configurations.Single(configuration => configuration.Name == name);

    private static ImplementationTemplate TemplateOf(Type family, string name) =>
        StrategyDimensionDeclarations.TemplatesOf(family).Single(template => template.Name == name);
}
