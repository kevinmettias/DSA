namespace DSAExperimentation.Learning.Model;

// The families concepts are grouped by (ARCHITECTURE 21.4): computational behaviour rather than how
// the input looks, so the groups overlap - Dijkstra belongs to frontier exploration and to
// state-space optimization. Each concept names one or more of these.
internal enum ConceptFamily
{
    FrontierExploration,
    DependencyEvaluation,
    BoundaryMaintenance,
    IncrementalAggregation,
    CandidateDominance,
    EquivalenceRelations,
    ConstraintSatisfaction,
    PrefixAndSuffixIndexing,
    RecursiveDecomposition,
    StateSpaceOptimization,
    AdversarialSearch,
    SequenceScanning,
    OrderingAndSelection,
    StructuredDataManipulation,
    NumericAndRandomizedComputation,
    SimulationAndText,
}
