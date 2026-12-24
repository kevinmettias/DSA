namespace DSAExperimentation.Domain.Mathematics.Relation;

/// <summary>Belnap-Dunn four-valued paraconsistent logic operations.</summary>
public static class BelnapLogic
{
    /// <summary>Conjunction is told true when both values are, and told false when either is.</summary>
    /// <param name="left">The left value.</param>
    /// <param name="right">The right value.</param>
    /// <returns>The conjunction value.</returns>
    public static BelnapValue Conjunction(BelnapValue left, BelnapValue right) =>
        new(left.IsTrue && right.IsTrue, left.IsFalse || right.IsFalse);

    /// <summary>Disjunction is told true when either value is, and told false when both are.</summary>
    /// <param name="left">The left value.</param>
    /// <param name="right">The right value.</param>
    /// <returns>The disjunction value.</returns>
    public static BelnapValue Disjunction(BelnapValue left, BelnapValue right) =>
        new(left.IsTrue || right.IsTrue, left.IsFalse && right.IsFalse);

    /// <summary>Truth-preserving entailment between finite values.</summary>
    /// <param name="premise">The premise value.</param>
    /// <param name="conclusion">The conclusion value.</param>
    /// <returns>True when a designated premise forces a designated conclusion.</returns>
    public static bool Entails(BelnapValue premise, BelnapValue conclusion) =>
        !premise.IsDesignated || conclusion.IsDesignated;
}
