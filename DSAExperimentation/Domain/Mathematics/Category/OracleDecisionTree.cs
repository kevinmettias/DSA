namespace DSAExperimentation.Domain.Mathematics.Category;

/// <summary>A finite oracle decision tree: the relativized-computation model behind the jump.</summary>
public abstract record OracleDecisionTree
{
    /// <summary>A leaf returning a fixed bit.</summary>
    /// <param name="Value">The constant decision bit.</param>
    /// <returns>The leaf tree.</returns>
    public static OracleDecisionTree Leaf(bool Value) => new OracleLeaf(Value);

    /// <summary>A query node branching on oracle(index).</summary>
    /// <param name="Index">The oracle index.</param>
    /// <param name="WhenFalse">The subtree for oracle(index) = false.</param>
    /// <param name="WhenTrue">The subtree for oracle(index) = true.</param>
    /// <returns>The query tree.</returns>
    public static OracleDecisionTree Query(int Index, OracleDecisionTree WhenFalse, OracleDecisionTree WhenTrue) =>
        new OracleQuery(Index, WhenFalse, WhenTrue);

    /// <summary>Runs the decision tree against an oracle.</summary>
    /// <param name="oracle">The oracle predicate.</param>
    /// <returns>The resulting decision bit.</returns>
    public bool Decide(Func<int, bool> oracle)
    {
        ArgumentNullException.ThrowIfNull(oracle);
        return this switch
        {
            OracleLeaf leaf => leaf.Value,
            OracleQuery query => oracle(query.Index)
                ? query.WhenTrue.Decide(oracle)
                : query.WhenFalse.Decide(oracle),
            _ => false,
        };
    }
}

/// <summary>An oracle decision tree leaf.</summary>
/// <param name="Value">The leaf value.</param>
public sealed record OracleLeaf(bool Value) : OracleDecisionTree;

/// <summary>An oracle decision tree query.</summary>
/// <param name="Index">The queried oracle index.</param>
/// <param name="WhenFalse">The false branch.</param>
/// <param name="WhenTrue">The true branch.</param>
public sealed record OracleQuery(int Index, OracleDecisionTree WhenFalse, OracleDecisionTree WhenTrue) : OracleDecisionTree;
