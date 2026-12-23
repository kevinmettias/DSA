using DSAExperimentation.Domain.Mathematics.Category;

namespace DSAExperimentation.Tests.Domain.Mathematics.Category;

public sealed class UndecidabilityModelsTests
{
    [Fact]
    public void UndecidabilityModels_ProvideDiagonalAndRiceWitnesses()
    {
        var table = new[]
        {
            new[] { true, false },
            new[] { true, true },
        };

        var diagonal = UndecidabilityModels.DiagonalRow(table);
        Assert.Equal([false, false], diagonal);
        Assert.True(Diagonalization.DiffersFromEveryRow(table, diagonal));
        Assert.True(UndecidabilityModels.IsNontrivialRiceReduction(true, false));
        Assert.False(UndecidabilityModels.IsNontrivialRiceReduction(true, true));
    }
}
