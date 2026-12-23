using DSAExperimentation.Domain.Mathematics.Relation;

namespace DSAExperimentation.Domain.Mathematics.Category;

/// <summary>The quantifier prefix kind of an arithmetical hierarchy class.</summary>
public enum ArithmeticalKind
{
    /// <summary>Existential prefix Σ.</summary>
    Sigma,

    /// <summary>Universal prefix Π.</summary>
    Pi,

    /// <summary>Decidable Δ.</summary>
    Delta,
}

/// <summary>A class of the arithmetical hierarchy with its inclusion order.</summary>
/// <param name="Kind">The quantifier kind.</param>
/// <param name="Level">The alternation level.</param>
public readonly record struct ArithmeticalClass(ArithmeticalKind Kind, int Level)
    : IPartialOrder<ArithmeticalClass>
{
    /// <summary>The decidable class Δ₀.</summary>
    public static ArithmeticalClass Decidable => new(ArithmeticalKind.Delta, 0);

    /// <summary>The halting problem's Σ₁ class.</summary>
    public static ArithmeticalClass Halting => new(ArithmeticalKind.Sigma, 1);

    /// <summary>Says whether one class is contained in another by the known hierarchy inclusions.</summary>
    /// <param name="left">The candidate subclass.</param>
    /// <param name="right">The candidate superclass.</param>
    /// <returns>True when left ⊆ right.</returns>
    public static bool LessThanOrEqual(ArithmeticalClass left, ArithmeticalClass right)
    {
        if (left.Level < right.Level)
        {
            return true;
        }

        if (left.Level > right.Level)
        {
            return false;
        }

        if (right.Kind == ArithmeticalKind.Delta)
        {
            return left.Kind == ArithmeticalKind.Delta;
        }

        return left.Kind == ArithmeticalKind.Delta || left.Kind == right.Kind;
    }
}

/// <summary>The finite jump chain of Turing degrees with the jump operation.</summary>
/// <param name="Level">The number of jumps above the computable degree.</param>
public readonly record struct TuringDegree(int Level) : IPartialOrder<TuringDegree>
{
    /// <summary>The computable degree 0.</summary>
    public static TuringDegree Zero => new(0);

    /// <summary>The Turing jump 0^(n+1) of this degree.</summary>
    public TuringDegree Jump => new(Level + 1);

    /// <summary>Says whether one jump level is below or equal to another.</summary>
    /// <param name="left">The left degree.</param>
    /// <param name="right">The right degree.</param>
    /// <returns>True when left ≤ right.</returns>
    public static bool LessThanOrEqual(TuringDegree left, TuringDegree right) => left.Level <= right.Level;
}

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

/// <summary>Documented recursion-theoretic laws whose undecidable conclusions have no engine.</summary>
public static class RecursionTheorems
{
    /// <summary>Rice's theorem: every nontrivial semantic property of programs is undecidable.</summary>
    public const string Rice = "Every nontrivial semantic property of programs is undecidable.";

    /// <summary>The halting problem is Σ₁-complete in the arithmetical hierarchy.</summary>
    public const string HaltingComplete = "The halting set is Σ₁-complete.";
}
