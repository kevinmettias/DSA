namespace DSAExperimentation.Experiments.Declarations;

// The specialization-matrix model (ARCHITECTURE 21.10): a major family's representations and the
// algorithms they expose are two independent specialization axes, as the right-to-left binary-tree
// experiments show. A matrix records the representation tiers in general-to-specialized order, what
// each tier guarantees, how each tier stands to another (refinement, restriction, representation, composition,
// reduction or alternative implementation - not every edge is a strict refinement), the algorithm
// tiers the family compares, and which legal representation-algorithm combinations have a
// configuration. The model is structured metadata beside the declarations; it does not force the
// library's structures to implement a common taxonomy.

/// <summary>How one representation or algorithm tier stands to another (ARCHITECTURE 21.10).</summary>
public enum SpecializationRelationKind
{
    /// <summary>The specialized tier adds a guarantee and keeps what the general one answers.</summary>
    Refinement,

    /// <summary>The specialized tier gives operations up and gains a law that those operations would break.</summary>
    Restriction,

    /// <summary>The specialized tier presents the same capability through a different representation.</summary>
    Representation,

    /// <summary>The specialized tier builds on the general one as a sub-computation.</summary>
    Composition,

    /// <summary>The general computation is reformulated in terms of the specialized one.</summary>
    Reduction,

    /// <summary>Two tiers answer the same capability by different mechanisms; neither refines the other.</summary>
    AlternativeImplementation,
}

/// <summary>One representation tier of a specialization matrix.</summary>
/// <param name="Name">The representation's name, unique within its matrix.</param>
/// <param name="Guarantee">What the representation guarantees or exposes.</param>
public sealed record RepresentationTier(string Name, string Guarantee);

/// <summary>How one representation tier stands to another in a specialization matrix.</summary>
/// <param name="From">The general or first tier's name.</param>
/// <param name="To">The specialized or second tier's name.</param>
/// <param name="Kind">The kind of relationship, which need not be a strict refinement.</param>
/// <param name="Reason">Why the relationship has this kind.</param>
/// <param name="Separations">What the first tier takes and the second refuses. A refinement and a restriction have at least one.</param>
public sealed record RepresentationRelation(
    string From,
    string To,
    SpecializationRelationKind Kind,
    string Reason,
    IReadOnlyList<TierSeparation> Separations);

/// <summary>One algorithm tier of a specialization matrix.</summary>
/// <param name="Name">The algorithm's name, unique within its matrix.</param>
/// <param name="Operation">The operation the algorithm answers.</param>
public sealed record AlgorithmTier(string Name, string Operation);

/// <summary>The declared experiment that realizes one matrix cell.</summary>
/// <param name="Family">The family declaration class.</param>
/// <param name="Configuration">The configuration's declared name.</param>
public sealed record MatrixExperiment(Type Family, string Configuration);

/// <summary>One legal representation-algorithm combination of a specialization matrix.</summary>
/// <param name="Representation">The representation tier's name.</param>
/// <param name="Algorithm">The algorithm tier's name.</param>
/// <param name="Experiment">The experiment configuration realizing the cell, or null when none is declared yet.</param>
public sealed record MatrixCell(string Representation, string Algorithm, MatrixExperiment? Experiment);

/// <summary>A major family's representation-by-algorithm specialization matrix (ARCHITECTURE 21.10).</summary>
/// <param name="Name">The matrix's name, unique in the model.</param>
/// <param name="Title">The family's human-readable title.</param>
/// <param name="Representations">The representation tiers, general first.</param>
/// <param name="Relations">How the representation tiers stand to one another.</param>
/// <param name="Algorithms">The algorithm tiers whose legal combinations are recorded.</param>
/// <param name="Cells">The legal representation-algorithm cells, each with its experiment when one exists.</param>
public sealed record SpecializationMatrix(
    string Name,
    string Title,
    IReadOnlyList<RepresentationTier> Representations,
    IReadOnlyList<RepresentationRelation> Relations,
    IReadOnlyList<AlgorithmTier> Algorithms,
    IReadOnlyList<MatrixCell> Cells);
