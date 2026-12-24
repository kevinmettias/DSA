using DSAExperimentation.Experiments.Declarations;
using DSAExperimentation.Learning.Index;
using DSAExperimentation.Learning.Pages;

namespace DSAExperimentation.Learning.Tests;

// The configurations a family names but has not built (P5.4): the page lists each with its reason, apart from the built
// ones and outside their counts; the index exports the same facts; and both refuse a status only a built one has.
public sealed partial class CoveragePageTests
{
    private const string UnbuiltHeading = "### Not built";
    private const string UnbuiltReason = "Nothing asks for it.";

    [Fact]
    public void Render_ListsExactlyTheConfigurationsEachFamilyDeclaresUnbuilt()
    {
        var content = CoveragePage.Render();
        var families = DeclaredConfigurations.Families();

        Assert.Contains(families, family => family.Unbuilt.Count > 0);

        foreach (var family in families)
        {
            var section = SectionOf(content, family.Name);

            Assert.NotNull(section);
            Assert.Equal(family.Unbuilt.Count > 0, section.Contains(UnbuiltHeading, StringComparison.Ordinal));
            Assert.All(family.Unbuilt, unbuilt => Assert.Contains(
                $"| {unbuilt.Name} | {unbuilt.Role} | {unbuilt.Rung} | {unbuilt.Status} | {unbuilt.Reason} |", section, StringComparison.Ordinal));
        }
    }

    [Fact]
    public void Render_CountsOnlyBuiltConfigurations()
    {
        var content = CoveragePage.Render([FamilyWith(MeasuredConfiguration(), Unbuilt(ConfigurationStatus.Possible, UnbuiltReason))]);

        Assert.Contains("| Family | 1 configurations: Measured |", content, StringComparison.Ordinal);
        Assert.Contains("| Frontier | rungs: 4 Closed (1) |", content, StringComparison.Ordinal);
        Assert.Contains("| Experimental | Measured (1);", content, StringComparison.Ordinal);
        Assert.Contains($"| Later | General | FullySpecialized | Possible | {UnbuiltReason} |", content, StringComparison.Ordinal);
    }

    [Fact]
    public void Rows_ExportTheStatusRungRoleAndReasonOfAnUnbuiltConfiguration()
    {
        var rows = DeclaredConfigurations.Rows([FamilyWith(MeasuredConfiguration(), Unbuilt(ConfigurationStatus.Excluded, UnbuiltReason))])
            .Where(row => row.From == "Example.FamilyConfigurations.Later")
            .Select(row => (row.FactKind, row.To));

        Assert.Equal(
            [
                (DeclaredConfigurations.StatusKind, "Excluded"),
                (DeclaredConfigurations.RungKind, "FullySpecialized"),
                (DeclaredConfigurations.RoleKind, "General"),
                (DeclaredConfigurations.UnbuiltReasonKind, UnbuiltReason),
            ],
            rows);
    }

    [Theory]
    [InlineData(ConfigurationStatus.Implemented, UnbuiltReason)]
    [InlineData(ConfigurationStatus.Admitted, UnbuiltReason)]
    [InlineData(ConfigurationStatus.Verified, UnbuiltReason)]
    [InlineData(ConfigurationStatus.Measured, UnbuiltReason)]
    [InlineData(ConfigurationStatus.Excluded, " ")]
    public void RenderAndRows_RefuseAnUnbuiltConfigurationWithABuiltStatusOrNoReason(ConfigurationStatus status, string reason)
    {
        var family = FamilyWith(MeasuredConfiguration(), Unbuilt(status, reason));

        Assert.Throws<InvalidOperationException>(() => CoveragePage.Render([family]));
        Assert.Throws<InvalidOperationException>(() => DeclaredConfigurations.Rows([family]));
    }

    private static UnbuiltConfigurationExport Unbuilt(ConfigurationStatus status, string reason) =>
        new("Later", "Example.FamilyConfigurations.Later", Rung.FullySpecialized, ConfigurationRole.General, status, reason);
}
