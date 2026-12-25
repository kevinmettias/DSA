using DSAExperimentation.Domain.Computing.Hashing;

namespace DSAExperimentation.Relations.Maps.Assignments;

/// <summary>Rendezvous (highest-random-weight) hashing over candidate nodes.</summary>
public static class RendezvousHashing
{
    /// <summary>Selects the node with the highest deterministic hash score for the key.</summary>
    /// <param name="key">The key.</param>
    /// <param name="nodes">The candidate nodes.</param>
    /// <returns>The selected node, or null when no nodes are supplied.</returns>
    public static TNode? Select<TNode>(string key, IReadOnlyList<TNode> nodes)
        where TNode : notnull
    {
        ArgumentNullException.ThrowIfNull(key);
        ArgumentNullException.ThrowIfNull(nodes);
        if (nodes.Count == 0)
        {
            return default;
        }

        var bestNode = nodes[0];
        var bestScore = Score(key, bestNode.ToString() ?? string.Empty);
        for (var index = 1; index < nodes.Count; index++)
        {
            var score = Score(key, nodes[index].ToString() ?? string.Empty);
            if (score > bestScore)
            {
                bestScore = score;
                bestNode = nodes[index];
            }
        }

        return bestNode;
    }

    private static ulong Score(string key, string node) =>
        StableHash.Of($"{key}#{node}");
}
