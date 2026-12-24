namespace DSAExperimentation.Domain.Mathematics.Category;

/// <summary>The table of which machines halt on which words, and the program that its diagonal rules out.</summary>
public static class UndecidabilityModels
{
    /// <summary>Runs every machine on every word.</summary>
    /// <param name="machines">The machines, one per row.</param>
    /// <param name="words">The words, one per column.</param>
    /// <param name="stepLimit">The steps after which a run counts as not halting.</param>
    /// <returns>Entry [i][j] says whether machine i halts on word j within the limit.</returns>
    public static bool[][] HaltingTable(
        IReadOnlyList<ITuringMachine> machines, IReadOnlyList<string> words, int stepLimit)
    {
        ArgumentNullException.ThrowIfNull(machines);
        ArgumentNullException.ThrowIfNull(words);
        return
        [
            .. machines.Select(machine =>
                words.Select(word => TuringMachineSimulator.Run(machine, word, stepLimit).Halted).ToArray()),
        ];
    }

    /// <summary>
    /// The halting behaviour of the program that halts on word i exactly when machine i does not. No listed machine
    /// behaves this way, which is why no machine can decide halting for all of them.
    /// </summary>
    /// <param name="haltingTable">A square halting table.</param>
    /// <returns>Whether the diagonal program halts on each word.</returns>
    public static bool[] DiagonalRow(IReadOnlyList<bool[]> haltingTable) =>
        Diagonalization.CantorDiagonal(haltingTable);
}
