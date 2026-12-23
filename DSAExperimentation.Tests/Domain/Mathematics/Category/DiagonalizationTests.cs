using DSAExperimentation.Domain.Mathematics.Category;

namespace DSAExperimentation.Tests.Domain.Mathematics.Category;

public sealed class DiagonalizationTests
{
    [Fact]
    public void CantorDiagonal_DiffersFromEveryRow()
    {
        var rows = new[]
        {
            new[] { true, false },
            new[] { true, true },
        };
        var diagonal = Diagonalization.CantorDiagonal(rows);

        Assert.Equal([false, false], diagonal);
        Assert.True(Diagonalization.DiffersFromEveryRow(rows, diagonal));
    }
}
