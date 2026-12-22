using DSAExperimentation.Algorithms.Graphs.Connectivity;
using DSAExperimentation.Algorithms.Graphs.Reducing;
using DSAExperimentation.DataStructures.Graphs;
using DSAExperimentation.DataStructures.Graphs.Properties;

namespace DSAExperimentation.Domain.Mathematics.Topology;

// The homotopy-theoretic shadow of finite types and finite 1-complexes: h-levels as a U8 chain,
// pi0 as the connected-component count delegated to ConnectedComponents, and pi1 of a finite
// graph-shaped complex as the free-group rank E - V + components. Higher homotopy, stable homotopy
// and infinity-groupoids stay modeled; univalence is recorded as the substitutability principle.
/// <summary>Truncation levels of homotopy types, from contractible to general groupoids.</summary>
public enum HLevel
{
    /// <summary>Contractible type, h-level -2.</summary>
    Contractible = -2,

    /// <summary>Proposition (at most one element), h-level -1.</summary>
    Proposition = -1,

    /// <summary>Set (identity types are propositions), h-level 0.</summary>
    Set = 0,

    /// <summary>1-groupoid, h-level 1.</summary>
    Groupoid = 1,

    /// <summary>Higher groupoid, h-level at least 2.</summary>
    Higher = 2,
}

/// <summary>The U8 order on h-levels by increasing truncation level.</summary>
public readonly struct HLevelOrder : Relation.IPartialOrder<HLevel>
{
    /// <inheritdoc/>
    public static bool LessThanOrEqual(HLevel left, HLevel right) => (int)left <= (int)right;
}

/// <summary>Finite homotopy computations.</summary>
public static class HomotopyGroups
{
    /// <summary>The h-level of a finite set with decidable equality by cardinality.</summary>
    /// <param name="cardinality">The number of elements.</param>
    /// <returns>Contractible for one element, Proposition for empty, Set otherwise.</returns>
    public static HLevel FiniteSetLevel(int cardinality)
    {
        if (cardinality < 0)
        {
            throw new ArgumentOutOfRangeException(nameof(cardinality));
        }

        return cardinality switch
        {
            1 => HLevel.Contractible,
            0 => HLevel.Proposition,
            _ => HLevel.Set,
        };
    }

    /// <summary>Counts pi0 (connected components) through the existing ConnectedComponents engine.</summary>
    /// <typeparam name="TNode">The node type.</typeparam>
    /// <typeparam name="TTopology">The graph topology.</typeparam>
    /// <typeparam name="TChildren">The children container.</typeparam>
    /// <typeparam name="TOrderStrategy">The exploration order.</typeparam>
    /// <param name="nodes">The nodes of the finite type.</param>
    /// <returns>The number of connected components.</returns>
    public static int Pi0Count<TNode, TTopology, TChildren, TOrderStrategy>(IEnumerable<TNode> nodes)
        where TNode : class
        where TTopology : struct, IGraphTopology<TNode, TChildren>
        where TChildren : struct, IChildren<TNode>
        where TOrderStrategy : struct, IReduceOrderStrategy<TNode> =>
        ConnectedComponents.Count<TNode, TTopology, TChildren, TOrderStrategy>(nodes);

    /// <summary>The rank of pi1 for a finite connected 1-complex (free group rank E - V + components).</summary>
    /// <param name="vertices">The number of vertices.</param>
    /// <param name="edges">The number of edges.</param>
    /// <param name="components">The number of connected components.</param>
    /// <returns>The free-group rank.</returns>
    public static int FirstHomotopyRank(int vertices, int edges, int components)
    {
        if (vertices < 0 || edges < 0 || components < 0)
        {
            throw new ArgumentOutOfRangeException(nameof(vertices));
        }

        return edges - vertices + components;
    }
}

/// <summary>Documented homotopy laws and limits.</summary>
public static class HomotopyTheorems
{
    /// <summary>Univalence is recorded as substitutability of equivalent types, not checked at runtime.</summary>
    public const string Univalence = "Equivalent types are interchangeable (univalence as substitutability).";

    /// <summary>Freudenthal suspension and Bott periodicity describe the stable range left modeled.</summary>
    public const string StableRange = "The Freudenthal suspension bridge leads to U16 Bott periodicity in the stable range.";
}
