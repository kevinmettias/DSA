using DSAExperimentation.DataStructures.Associative;
using DSAExperimentation.DataStructures.Associative.Alphabets;
using DSAExperimentation.DataStructures.Graphs.Contracts.Ordering;
using DSAExperimentation.DataStructures.Graphs.Contracts.Topologies;

namespace DSAExperimentation.DataStructures.Graphs.Hamming;

// The generated-mutation arm's successor relation: HammingSearch's on-the-fly candidates with no queue
// and no visited set of its own. Every successor is a string HammingGraph.OneCharacterMutations yields
// that the allowed set holds, filtered exactly as HammingSearch filters a candidate, and the children
// are materialized per call because an IChildren view states its count before it is read. The vertices
// are the allowed strings plus the start, which a caller builds as one HammingValues representation.
/// <summary>One-character mutations of a value, filtered by an allowed string set.</summary>
/// <typeparam name="TAlphabet">The letters a mutation may write.</typeparam>
public readonly struct HammingMutationSuccessors<TAlphabet> : ISuccessors<string, ListChildren<string>>
    where TAlphabet : struct, IAlphabet
{
    private readonly Set<string> _allowed;

    /// <summary>Witnesses the mutations that stay inside an allowed set.</summary>
    /// <param name="allowed">The strings every mutation must produce to be a successor.</param>
    public HammingMutationSuccessors(Set<string> allowed) => _allowed = allowed;

    /// <inheritdoc/>
    public ListChildren<string> Successors(string vertex)
    {
        var next = new List<string>();

        foreach (var candidate in HammingGraph.OneCharacterMutations<TAlphabet>(vertex))
        {
            if (_allowed.Has(candidate))
            {
                next.Add(candidate);
            }
        }

        return new(next);
    }
}
