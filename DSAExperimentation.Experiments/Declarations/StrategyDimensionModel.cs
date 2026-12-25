namespace DSAExperimentation.Experiments.Declarations;

// The strategy-dimension model (ARCHITECTURE 21.10): the contract, implementation template, configuration
// and specialization are separate surfaces. A template exposes dimensions as open, bound, eliminated or
// not applicable; a closed configuration selects a realization for every open or bound dimension. The
// model is structured metadata beside the declarations - no data structure is made to implement common
// dimension interfaces - so a family explains why a dimension does not apply as well as which
// realization a configuration chose.
/// <summary>The strategy dimensions along which implementations specialize (ARCHITECTURE 21.10).</summary>
public enum StrategyDimension
{
    /// <summary>How a vertex, key or element is represented and identified.</summary>
    Identity,

    /// <summary>What structural guarantees the relation promises.</summary>
    Topology,

    /// <summary>How many children or slots a node has.</summary>
    Arity,

    /// <summary>The order in which children are enumerated.</summary>
    ChildOrder,

    /// <summary>How the data is stored.</summary>
    Storage,

    /// <summary>Whether a balancing policy maintains a shape.</summary>
    Balance,

    /// <summary>How a structure or element is read or reached.</summary>
    Access,

    /// <summary>The algebra or rule a computation combines by.</summary>
    Algebra,

    /// <summary>The per-node summary an augmented structure maintains.</summary>
    Augmentation,

    /// <summary>What is kept between a change and a query, from nothing to every answer.</summary>
    Retention,

    /// <summary>Temporary workspace the computation allocates.</summary>
    Workspace,

    /// <summary>How the computation is evaluated (recursion, iteration, fused hand-written code).</summary>
    Execution,
}

/// <summary>What an implementation template does with one strategy dimension (ARCHITECTURE 21.10).</summary>
public enum ImplementationDimensionState
{
    /// <summary>The dimension remains configurable by a configuration.</summary>
    Open,

    /// <summary>The template binds the dimension to a strategy while the abstraction remains.</summary>
    Bound,

    /// <summary>No machinery for the dimension remains: it is encoded in the representation.</summary>
    Eliminated,

    /// <summary>The dimension is not a dimension of this contract and template; the compatibility text says why.</summary>
    NotApplicable,
}

/// <summary>One dimension of an implementation template: identity, state, valid realizations and compatibility requirements.</summary>
/// <param name="Dimension">The dimension's identity.</param>
/// <param name="State">What the implementation does with the dimension.</param>
/// <param name="ValidRealizations">The realizations a configuration may select for an open or bound dimension.</param>
/// <param name="Compatibility">The requirements a realization must meet; for an inapplicable dimension, why it is irrelevant.</param>
public sealed record ImplementationDimension(
    StrategyDimension Dimension,
    ImplementationDimensionState State,
    IReadOnlyList<string> ValidRealizations,
    string Compatibility);

/// <summary>One realization a configured implementation selects for a dimension.</summary>
/// <param name="Dimension">The dimension selected.</param>
/// <param name="Realization">The selected realization.</param>
public sealed record DimensionRealization(StrategyDimension Dimension, string Realization);

/// <summary>An implementation template: the family it serves, its own frontier rung, the machinery it changes and its dimensions.</summary>
/// <param name="Family">The family declaration class whose contract the template serves.</param>
/// <param name="Name">The template's name, unique within its family.</param>
/// <param name="Rung">The specialization frontier rung of the implementation template itself.</param>
/// <param name="Machinery">The machinery the template changes or eliminates relative to the contract.</param>
/// <param name="Dimensions">The template's strategy dimensions.</param>
public sealed record ImplementationTemplate(
    Type Family,
    string Name,
    Rung Rung,
    string Machinery,
    IReadOnlyList<ImplementationDimension> Dimensions);

/// <summary>A closed configuration's implementation template and selected realization for each open or bound dimension.</summary>
/// <param name="Family">The family declaration class.</param>
/// <param name="Configuration">The configuration's declared name.</param>
/// <param name="Template">The implementation template the configuration instantiates.</param>
/// <param name="Selections">The realization selected for every open or bound dimension of the template.</param>
public sealed record ConfigurationDimensions(
    Type Family,
    string Configuration,
    string Template,
    IReadOnlyList<DimensionRealization> Selections);
