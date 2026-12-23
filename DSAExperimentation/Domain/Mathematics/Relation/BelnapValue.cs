namespace DSAExperimentation.Domain.Mathematics.Relation;

/// <summary>Belnap-Dunn four-valued paraconsistent values.</summary>
/// <param name="IsTrue">Whether the value has a truth marker.</param>
/// <param name="IsFalse">Whether the value has a falsity marker.</param>
public readonly record struct BelnapValue(bool IsTrue, bool IsFalse)
{
    /// <summary>True only.</summary>
    public static BelnapValue True => new(true, false);

    /// <summary>False only.</summary>
    public static BelnapValue False => new(false, true);

    /// <summary>Both true and false (paraconsistent contradiction).</summary>
    public static BelnapValue Both => new(true, true);

    /// <summary>Neither true nor false.</summary>
    public static BelnapValue Neither => new(false, false);

    /// <summary>Whether the value is designated (has a truth marker).</summary>
    public bool IsDesignated => IsTrue;

    /// <summary>Paraconsistent negation swaps the truth and falsity markers.</summary>
    /// <returns>The negated value.</returns>
    public BelnapValue Negate() => new(IsFalse, IsTrue);
}

/// <summary>Belnap-Dunn four-valued paraconsistent logic operations.</summary>
public static class ParaconsistentLogic
{
    /// <summary>Conjunction combines truth and falsity by minimum markers.</summary>
    /// <param name="left">The left value.</param>
    /// <param name="right">The right value.</param>
    /// <returns>The conjunction value.</returns>
    public static BelnapValue Conjunction(BelnapValue left, BelnapValue right) =>
        new(left.IsTrue && right.IsTrue, left.IsFalse && right.IsFalse);

    /// <summary>Disjunction combines truth and falsity by maximum markers.</summary>
    /// <param name="left">The left value.</param>
    /// <param name="right">The right value.</param>
    /// <returns>The disjunction value.</returns>
    public static BelnapValue Disjunction(BelnapValue left, BelnapValue right) =>
        new(left.IsTrue || right.IsTrue, left.IsFalse || right.IsFalse);

    /// <summary>Truth-preserving entailment between finite values.</summary>
    /// <param name="premise">The premise value.</param>
    /// <param name="conclusion">The conclusion value.</param>
    /// <returns>True when a designated premise forces a designated conclusion.</returns>
    public static bool Entails(BelnapValue premise, BelnapValue conclusion) =>
        !premise.IsDesignated || conclusion.IsDesignated;
}
