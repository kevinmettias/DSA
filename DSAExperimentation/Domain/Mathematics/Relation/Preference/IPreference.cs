namespace DSAExperimentation.Domain.Mathematics.Relation.Preference;

// A preference relation is a preorder on alternatives: reflexive and transitive, not necessarily
// antisymmetric. A utility representation is monotone when it agrees with the preference order.
/// <summary>A preference preorder over alternatives.</summary>
/// <typeparam name="TItem">The alternative type.</typeparam>
public interface IPreference<TItem>
{
    /// <summary>Says whether one alternative is at least as good as another.</summary>
    /// <param name="left">The first alternative.</param>
    /// <param name="right">The second alternative.</param>
    /// <returns>True when left is weakly preferred to right.</returns>
    bool AtLeastAsGoodAs(TItem left, TItem right);
}

/// <summary>A utility representation over alternatives.</summary>
/// <typeparam name="TItem">The alternative type.</typeparam>
public interface IUtility<TItem>
{
    /// <summary>Evaluates the utility of an alternative.</summary>
    /// <param name="item">The alternative.</param>
    /// <returns>The utility value.</returns>
    double Utility(TItem item);
}

/// <summary>A preference induced by a utility representation.</summary>
/// <typeparam name="TItem">The alternative type.</typeparam>
/// <param name="utility">The utility representation.</param>
public readonly struct UtilityPreference<TItem>(IUtility<TItem> utility) : IPreference<TItem>
{
    /// <inheritdoc/>
    public bool AtLeastAsGoodAs(TItem left, TItem right) => utility.Utility(left) >= utility.Utility(right);
}
