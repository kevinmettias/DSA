using System.Numerics;

namespace DSAExperimentation.Algorithms.Search.GameSearch;

// The deeper search keeps the slot: an entry searched to a greater depth stood for more work and answers
// more later searches, so a shallower one does not displace it; an entry at least as deep does.
/// <summary>A replacement policy under which only an entry searched at least as deep displaces the resident one.</summary>
public readonly struct DeeperReplaces : ITableReplacement
{
    /// <inheritdoc/>
    public static bool ShouldReplace<TScore>(TableEntry<TScore> resident, TableEntry<TScore> incoming)
        where TScore : INumber<TScore>, IMinMaxValue<TScore> => incoming.Depth >= resident.Depth;
}
