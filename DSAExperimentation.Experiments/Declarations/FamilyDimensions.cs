namespace DSAExperimentation.Experiments.Declarations;

// Each family says this in a file beside its configurations, and StrategyDimensionDeclarations finds every such file by
// itself. So a new family is one more file, and there is no combined list to keep.
/// <summary>The implementations of one family, and what each of its configurations chooses.</summary>
/// <param name="family">The family's declaration class.</param>
public abstract class FamilyDimensions(Type family)
{
    /// <summary>What each implementation fixes and what it leaves open.</summary>
    public abstract IReadOnlyList<ImplementationTemplate> Templates { get; }

    /// <summary>Which implementation each configuration uses, and its choice wherever there is one.</summary>
    public abstract IReadOnlyList<ConfigurationDimensions> Configurations { get; }

    /// <summary>One implementation.</summary>
    /// <param name="name">Its name.</param>
    /// <param name="rung">How far it is specialized.</param>
    /// <param name="machinery">What it is made of.</param>
    /// <param name="dimensions">What it does about each dimension.</param>
    /// <returns>The implementation's template.</returns>
    protected ImplementationTemplate Template(string name, Rung rung, string machinery, params ImplementationDimension[] dimensions) =>
        new(family, name, rung, machinery, dimensions);

    /// <summary>One configuration.</summary>
    /// <param name="configuration">Its name.</param>
    /// <param name="template">The name of the implementation it uses.</param>
    /// <param name="selections">Its choices.</param>
    /// <returns>The configuration's dimensions.</returns>
    protected ConfigurationDimensions Configure(string configuration, string template, params DimensionRealization[] selections) =>
        new(family, configuration, template, selections);

    /// <summary>A configuration's choice for one dimension.</summary>
    /// <param name="dimension">The dimension.</param>
    /// <param name="realization">The choice.</param>
    /// <returns>The selection.</returns>
    protected static DimensionRealization Select(StrategyDimension dimension, string realization) =>
        new(dimension, realization);

    /// <summary>A dimension that is left to the configuration.</summary>
    /// <param name="dimension">The dimension.</param>
    /// <param name="compatibility">What a choice must fit.</param>
    /// <param name="validRealizations">The choices.</param>
    /// <returns>The template's entry.</returns>
    protected static ImplementationDimension Open(StrategyDimension dimension, string compatibility, params string[] validRealizations) =>
        new(dimension, ImplementationDimensionState.Open, validRealizations, compatibility);

    /// <summary>A dimension that the implementation has settled.</summary>
    /// <param name="dimension">The dimension.</param>
    /// <param name="compatibility">How it is settled.</param>
    /// <param name="validRealizations">What it is settled to.</param>
    /// <returns>The template's entry.</returns>
    protected static ImplementationDimension Bound(StrategyDimension dimension, string compatibility, params string[] validRealizations) =>
        new(dimension, ImplementationDimensionState.Bound, validRealizations, compatibility);

    /// <summary>A dimension that specializing has removed.</summary>
    /// <param name="dimension">The dimension.</param>
    /// <param name="compatibility">Why nothing is left of it.</param>
    /// <returns>The template's entry.</returns>
    protected static ImplementationDimension Eliminated(StrategyDimension dimension, string compatibility) =>
        new(dimension, ImplementationDimensionState.Eliminated, [], compatibility);

    /// <summary>A dimension that the implementation does not have.</summary>
    /// <param name="dimension">The dimension.</param>
    /// <param name="compatibility">Why it has none.</param>
    /// <returns>The template's entry.</returns>
    protected static ImplementationDimension NotApplicable(StrategyDimension dimension, string compatibility) =>
        new(dimension, ImplementationDimensionState.NotApplicable, [], compatibility);
}
