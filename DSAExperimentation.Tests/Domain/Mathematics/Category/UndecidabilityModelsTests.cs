using DSAExperimentation.Domain.Mathematics.Category;

namespace DSAExperimentation.Tests.Domain.Mathematics.Category;

public sealed class UndecidabilityModelsTests
{
    [Fact]
    public void DiagonalOfARealHaltingTable_IsNoRowOfIt()
    {
        var table = UndecidabilityModels.HaltingTable(
            [ScriptedTuringMachine.HaltsOnA, ScriptedTuringMachine.Halts, ScriptedTuringMachine.NeverHalts],
            ["a", "b", ""],
            100);

        Assert.Equal([true, false, false], table[0]);
        Assert.Equal([true, true, true], table[1]);
        Assert.Equal([false, false, false], table[2]);

        var diagonal = UndecidabilityModels.DiagonalRow(table);

        Assert.Equal([false, false, true], diagonal);
        Assert.True(Diagonalization.DiffersFromEveryRow(table, diagonal));
    }
}
