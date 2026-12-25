namespace DSAExperimentation.Relations.Graphs.Acyclic.Forests.Trees.Binary.Search.Augmented;

// The configuration of the composed search tree that keeps no summary (program S, R6): the trivial monoid over
// EmptySummary, so the plain ordered sets - unbalanced, AVL, treap - are configurations of the same engine as the
// augmented ones. The node still carries the empty field; what that costs against the dedicated trees is the
// measurement's question.
/// <summary>The augmentation that keeps nothing: the trivial monoid.</summary>
/// <typeparam name="TValue">The value type.</typeparam>
public readonly struct NoAugmentation<TValue> : ISubtreeAugmentation<TValue, EmptySummary>
{
    /// <inheritdoc/>
    public static EmptySummary Identity => default;

    /// <inheritdoc/>
    public static EmptySummary Combine(EmptySummary left, EmptySummary right) => default;

    /// <inheritdoc/>
    public static EmptySummary Lift(TValue value) => default;
}
