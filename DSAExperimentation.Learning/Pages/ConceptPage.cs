using DSAExperimentation.Learning.Evidence;
using DSAExperimentation.Learning.Model;

namespace DSAExperimentation.Learning.Pages;

// Everything a concept page states, gathered before it is written (ARCHITECTURE 21.4): the authored
// sections first, then the generated facts - related concepts, specialization records, the contracts
// that state the concept, the implementations the index names, the experiments, and the problems
// grouped by variation. The
// renderer takes this data, so a fixture can prove the writer's rules without a concept that lacks
// prose or a benchmark that never ran.
internal sealed record RelatedProblemsView(Type Type, string Title, int ProblemCount);

internal sealed record SpecializedProblemView(string Title, string Slug, string Change);

internal sealed record ConceptPage
{
    public required string Title { get; init; }

    public required IReadOnlyList<ConceptFamily> Families { get; init; }

    public required IReadOnlyList<ConceptSection> AuthoredSections { get; init; }

    public required IReadOnlyList<RelatedConcept> Related { get; init; }

    public required IReadOnlyList<SpecializationView> Specializations { get; init; }

    public required IReadOnlyList<ContractView> Contracts { get; init; }

    public required IReadOnlyList<ImplementationView> Implementations { get; init; }

    public required IReadOnlyList<(string Arm, string Baseline, DateOnly? Measured)> Experiments { get; init; }

    public IReadOnlyList<EvidenceClassReport> Evidence { get; init; } = [];

    public required IReadOnlyList<VariationApplications> Applications { get; init; }

    public IReadOnlyList<RelatedProblemsView> RelatedProblems { get; init; } = [];

    public IReadOnlyList<SpecializedProblemView> SpecializedProblems { get; init; } = [];

    public required IReadOnlyList<ProposedApplication> Proposed { get; init; }
}
