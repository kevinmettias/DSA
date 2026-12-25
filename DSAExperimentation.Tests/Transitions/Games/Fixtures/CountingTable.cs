using DSAExperimentation.Domain.Games.PositionalGames;
using DSAExperimentation.Transitions.Games;

namespace DSAExperimentation.Tests.Transitions.Games.Fixtures;

// A transposition table over a dictionary whose positions a test can read back (program S, R7): beneath the symmetric
// table it shows what was stored and under which positions, and used plainly it gives the count to compare against.
// A struct around the dictionary, as TranspositionTable is, so the search's copy shares the one table.
internal readonly struct CountingTable() : ITranspositionTable<BitboardPosition, int>
{
    private readonly Dictionary<BitboardPosition, TableEntry<int>> _entries = [];

    public int Count => _entries.Count;

    public IEnumerable<BitboardPosition> Positions => _entries.Keys;

    public bool TryRecall(BitboardPosition state, out TableEntry<int> entry) => _entries.TryGetValue(state, out entry);

    public void Remember(BitboardPosition state, TableEntry<int> entry) => _entries[state] = entry;
}
