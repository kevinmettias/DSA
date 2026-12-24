using DSAExperimentation.Experiments.Declarations;

namespace DSAExperimentation.Tests.Experiments;

// A configuration a family names but has not built (P5.4): declared on the family's class, it is possible, compatible or
// excluded, says why in text a table cell and a tab-separated row can hold, and takes no built configuration's name.
public sealed partial class FamilyDeclarationsTests
{
    private static readonly ConfigurationStatus[] UnbuiltStatuses =
        [ConfigurationStatus.Possible, ConfigurationStatus.Compatible, ConfigurationStatus.Excluded];

    [Theory]
    [MemberData(nameof(Families))]
    public void Unbuilt_EachIsPossibleCompatibleOrExcludedWithAReason(string family) =>
        Assert.All(Family(family).Unbuilt, unbuilt => Assert.True(
            UnbuiltStatuses.Contains(unbuilt.Status)
                && !string.IsNullOrWhiteSpace(unbuilt.Reason)
                && unbuilt.Reason.IndexOfAny(['|', '\t', '\r', '\n']) < 0,
            $"{unbuilt.Name} is declared unbuilt as {unbuilt.Status} with reason '{unbuilt.Reason}'"));

    [Theory]
    [MemberData(nameof(Families))]
    public void Unbuilt_NamesNoBuiltConfigurationOfItsFamilyAndNoneTwice(string family)
    {
        var declared = Family(family);
        var names = declared.Unbuilt.Select(unbuilt => unbuilt.Name).ToList();

        Assert.Empty(names.Intersect(declared.Configurations.Select(configuration => configuration.Name)));
        Assert.Equal(names.Count, names.Distinct().Count());
    }

    // Reflection promises no order for attributes, and the exported rows and pages must not move between runs.
    [Fact]
    public void All_OrdersTheUnbuiltConfigurationsOfAFamilyByName() =>
        Assert.Equal(
            ["ComposedIntervalTree", "ComposedRedBlackTree", "ComposedWeightBalancedTree"],
            Family("OrderedSetConfigurations").Unbuilt.Select(unbuilt => unbuilt.Name));

    // The configurations the worklist records as considered and not built.
    [Theory]
    [InlineData("CursorSequenceConfigurations", "OverRandomAccessStore", ConfigurationStatus.Possible)]
    [InlineData("GenerationalArenaConfigurations", "WideGenerations", ConfigurationStatus.Excluded)]
    [InlineData("OrderStatisticSetConfigurations", "ComposedSizeAndSum", ConfigurationStatus.Possible)]
    [InlineData("OrderedSetConfigurations", "ComposedIntervalTree", ConfigurationStatus.Excluded)]
    [InlineData("OrderedSetConfigurations", "ComposedRedBlackTree", ConfigurationStatus.Excluded)]
    [InlineData("OrderedSetConfigurations", "ComposedWeightBalancedTree", ConfigurationStatus.Excluded)]
    public void All_ReadsTheRecordedUnbuiltConfigurations(string family, string name, ConfigurationStatus status) =>
        Assert.Equal(status, Family(family).Unbuilt.Single(unbuilt => unbuilt.Name == name).Status);
}
