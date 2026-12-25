using DSAExperimentation.Relations.Graphs.Acyclic.Forests.Trees.Terms;

namespace DSAExperimentation.Relations.Graphs.Acyclic.Forests.Trees.Proofs;

/// <summary>A tree of rule applications that claims to prove a sequent.</summary>
/// <param name="Rule">The last rule.</param>
/// <param name="Formula">The formula that the rule is about: the one with the connective, the shared one, or the one cut.</param>
/// <param name="Conclusion">The sequent at the root.</param>
/// <param name="Premises">The proofs that the rule starts from.</param>
public sealed record SequentProof(SequentRule Rule, BooleanFormula Formula, Sequent Conclusion, params IReadOnlyList<SequentProof> Premises);

// The parts of a formula that a rule puts into its premises, in the order of the premises. All rules share one form: each
// premise may use whatever the conclusion has, and besides these parts. That a premise need not have all of it builds the
// structural rules in, which add a formula or drop a copy, and keeps the principal formula at hand.
internal static class SequentRules
{
    private static readonly BooleanFormula[] Nothing = [];

    /// <summary>What each premise of a rule may have beyond the conclusion.</summary>
    /// <param name="rule">The rule.</param>
    /// <param name="formula">The formula it is about.</param>
    /// <returns>For each premise the additions on the left and on the right, or null when the formula lacks the connective.</returns>
    public static (BooleanFormula[] Left, BooleanFormula[] Right)[]? Additions(SequentRule rule, BooleanFormula formula) => (rule, formula) switch
    {
        (SequentRule.Identity, _) => [],
        (SequentRule.Cut, _) => [(Nothing, [formula]), ([formula], Nothing)],
        (SequentRule.LeftNot, BooleanNot(var inner)) => [(Nothing, [inner])],
        (SequentRule.RightNot, BooleanNot(var inner)) => [([inner], Nothing)],
        (SequentRule.LeftAnd, BooleanAnd(var left, var right)) => [([left, right], Nothing)],
        (SequentRule.RightAnd, BooleanAnd(var left, var right)) => [(Nothing, [left]), (Nothing, [right])],
        (SequentRule.LeftOr, BooleanOr(var left, var right)) => [([left], Nothing), ([right], Nothing)],
        (SequentRule.RightOr, BooleanOr(var left, var right)) => [(Nothing, [left, right])],
        (SequentRule.LeftImply, BooleanImply(var left, var right)) => [(Nothing, [left]), ([right], Nothing)],
        (SequentRule.RightImply, BooleanImply(var left, var right)) => [([left], [right])],
        _ => null,
    };

    /// <summary>The rule that uses or proves a formula, by its connective.</summary>
    /// <param name="formula">The formula.</param>
    /// <param name="isOnTheLeft">Whether to use it rather than prove it.</param>
    /// <returns>The rule, or null for an atom.</returns>
    public static SequentRule? RuleFor(BooleanFormula formula, bool isOnTheLeft) => formula switch
    {
        BooleanNot => isOnTheLeft ? SequentRule.LeftNot : SequentRule.RightNot,
        BooleanAnd => isOnTheLeft ? SequentRule.LeftAnd : SequentRule.RightAnd,
        BooleanOr => isOnTheLeft ? SequentRule.LeftOr : SequentRule.RightOr,
        BooleanImply => isOnTheLeft ? SequentRule.LeftImply : SequentRule.RightImply,
        _ => null,
    };
}
