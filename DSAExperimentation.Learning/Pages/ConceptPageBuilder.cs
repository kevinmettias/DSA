using DSAExperimentation.LeetCode.Catalog;
using DSAExperimentation.Learning.Evidence;
using DSAExperimentation.Learning.Index;
using DSAExperimentation.Learning.Model;

namespace DSAExperimentation.Learning.Pages;

// Gathers everything a concept page states from the code and the derived index (ARCHITECTURE 21.4):
// the authored prose from the concept's Markdown, the related concepts the curated relationships
// state, the specialization records declared on or at the concept, the implementations those records
// name and the library types the curation names for the concept (with how many enrolled strategies
// the index shows reaching each), the experiments the records' evidence classes declare (with the
// date the baseline table holds, or none), and the problems that apply the concept grouped by the
// variation they take. Nothing is listed by hand.
internal static class ConceptPageBuilder
{
    internal static ConceptPage Build(
        Type conceptType,
        string conceptsDirectory,
        IReadOnlyList<IndexRow> index,
        BaselineMeasurements measurements)
    {
        var documentPath = ConceptDocuments.PathOf(conceptType, conceptsDirectory);
        var document = File.ReadAllText(documentPath);
        var specializations = SpecializationsOf(conceptType, conceptsDirectory);
        var related = RelatedOf(conceptType);
        var applications = ConceptApplications.Of(conceptType);

        return new ConceptPage
        {
            Title = ConceptSet.InstanceOf(conceptType).Title,
            Families = ConceptSet.InstanceOf(conceptType).Families,
            AuthoredSections = ConceptSections.BodiesOf(document),
            Related = related,
            Specializations = specializations,
            Contracts = ContractsOf(conceptType, index),
            Implementations = ImplementationsOf(conceptType, specializations, index),
            Experiments = ExperimentsOf(specializations, index, measurements),
            Evidence = EvidenceOf(specializations, measurements),
            Applications = applications,
            RelatedProblems = RelatedProblemsOf(conceptType, related, applications),
            SpecializedProblems = SpecializedProblemsOf(conceptType, applications),
            Proposed = ProposedOf(conceptType),
        };
    }

    private static IReadOnlyList<SpecializedProblemView> SpecializedProblemsOf(
        Type conceptType,
        IReadOnlyList<VariationApplications> applications)
    {
        var direct = applications
            .SelectMany(group => group.Problems)
            .Select(problem => problem.TitleSlug)
            .ToHashSet(StringComparer.Ordinal);

        return
        [
            .. ProblemSpecializations.All
                .Where(entry => ComputationalModels.Of(entry.SharedComputation).Contains(conceptType))
                .Select(entry => (Entry: entry, Slug: ConceptApplications.SlugOf(entry.Solution)))
                .Where(entry => !direct.Contains(entry.Slug))
                .Select(entry => new SpecializedProblemView(
                    LeetCodeCatalog.Question(entry.Slug).Title,
                    entry.Slug,
                    entry.Entry.ChangeFromSharedComputation))
                .OrderBy(problem => problem.Title, StringComparer.Ordinal)
                .ThenBy(problem => problem.Slug, StringComparer.Ordinal),
        ];
    }

    private static IReadOnlyList<RelatedProblemsView> RelatedProblemsOf(
        Type conceptType,
        IReadOnlyList<RelatedConcept> related,
        IReadOnlyList<VariationApplications> applications)
    {
        if (applications.Count > 0)
        {
            return [];
        }

        return
        [
            .. related
                .Select(relationship => relationship.FromType == conceptType ? relationship.ToType : relationship.FromType)
                .Distinct()
                .Select(type => (Type: type, Applications: ConceptApplications.Of(type)))
                .Where(entry => entry.Applications.Count > 0)
                .Select(entry => new RelatedProblemsView(
                    entry.Type,
                    ConceptSet.InstanceOf(entry.Type).Title,
                    entry.Applications.Sum(group => group.Problems.Count)))
                .OrderBy(view => view.Title, StringComparer.Ordinal),
        ];
    }

    private static IReadOnlyList<SpecializationView> SpecializationsOf(Type conceptType, string conceptsDirectory) =>
        [.. ConceptSet.TypesIn(typeof(Concept).Assembly)
            .SelectMany(ConceptSet.SpecializationRecordsOf)
            .Where(record => record.From.Type == conceptType || record.To.Type == conceptType)
            .Select(record => ViewOf(record, conceptsDirectory))
            .OrderBy(view => view.Heading, StringComparer.Ordinal)];

    private static SpecializationView ViewOf(SpecializationRecord record, string conceptsDirectory)
    {
        var heading = ConceptDocuments.SpecializationHeading(
            ConceptSet.InstanceOf(record.From.Type),
            ConceptSet.InstanceOf(record.To.Type));
        var toDocumentPath = ConceptDocuments.PathOf(record.To.Type, conceptsDirectory);
        var toDocument = File.ReadAllText(toDocumentPath);

        return new SpecializationView(record, heading, ConceptSections.BodyUnder(toDocument, heading));
    }

    private static IReadOnlyList<RelatedConcept> RelatedOf(Type conceptType) =>
        [.. CuratedRelationships.All
            .Where(relationship => relationship.From.Kind == RelationshipEndKind.Concept
                && relationship.To.Kind == RelationshipEndKind.Concept
                && (relationship.From.Type == conceptType || relationship.To.Type == conceptType))
            .Select(relationship => new RelatedConcept(
                relationship.From.Type,
                TitleOf(relationship.From.Type),
                relationship.To.Type,
                TitleOf(relationship.To.Type),
                relationship.Kind,
                relationship.Evidence,
                relationship.Source,
                relationship.Variation))
            .OrderBy(related => related.Kind)
            .ThenBy(related => related.Evidence)
            .ThenBy(related => related.Statement, StringComparer.Ordinal)];

    private static string TitleOf(Type conceptType) => ConceptSet.InstanceOf(conceptType).Title;

    private static IReadOnlyList<ImplementationView> ImplementationsOf(
        Type conceptType,
        IReadOnlyList<SpecializationView> specializations,
        IReadOnlyList<IndexRow> index)
    {
        var identities = new SortedSet<string>(StringComparer.Ordinal);

        foreach (var view in specializations)
        {
            var ofThisConcept = view.Record.From.Type == conceptType
                ? view.Record.FromImplementations
                : view.Record.ToImplementations;

            foreach (var implementation in ofThisConcept)
            {
                identities.Add(implementation.Identity);
            }
        }

        // The curation's implementations, by identity, so a type a record already names keeps that
        // record's entry and the curated source only strengthens the same line.
        var curated = CuratedRelationships.All
            .Where(relationship => relationship.Kind == RelationshipKind.Implements
                && relationship.From.Kind is RelationshipEndKind.LibraryType or RelationshipEndKind.DomainModel
                && relationship.To.Type == conceptType)
            .GroupBy(relationship => relationship.From.Identity, StringComparer.Ordinal)
            .ToDictionary(group => group.Key, group => group.First().Source, StringComparer.Ordinal);

        foreach (var identity in curated.Keys)
        {
            identities.Add(identity);
        }

        var alternatives = CuratedRelationships.All
            .Where(relationship => relationship.Kind == RelationshipKind.AlternativeTo
                && relationship.From.Kind == RelationshipEndKind.LibraryType
                && relationship.To.Kind == RelationshipEndKind.LibraryType)
            .SelectMany(relationship => new[]
            {
                (From: relationship.From.Identity, To: relationship.To.Identity, relationship.Source),
                (From: relationship.To.Identity, To: relationship.From.Identity, relationship.Source),
            })
            .ToLookup(alternative => alternative.From, alternative => (alternative.To, alternative.Source), StringComparer.Ordinal);

        return
        [
            .. identities.Select(identity => new ImplementationView(
                identity,
                index.Count(row => row.Kind == RelationshipKind.Uses && row.To == identity),
                curated.GetValueOrDefault(identity),
                alternatives.Contains(identity) ? [.. alternatives[identity]] : null)),
        ];
    }

    // The contracts the curation says state the concept, each with what the index derives from the code: the
    // types whose declared interfaces include it, split into the classes and structs that implement it and
    // the interfaces that refine it.
    private static IReadOnlyList<ContractView> ContractsOf(Type conceptType, IReadOnlyList<IndexRow> index) =>
    [
        .. CuratedRelationships.All
            .Where(relationship => relationship.Kind == RelationshipKind.States && relationship.To.Type == conceptType)
            .Select(relationship => ContractOf(relationship, index)),
    ];

    private static ContractView ContractOf(Relationship statement, IReadOnlyList<IndexRow> index)
    {
        var contract = statement.From.Identity;
        var implementers = index
            .Where(row => row.Kind == RelationshipKind.Implements
                && row.Evidence == EvidenceClass.Declared
                && row.Source == DeclaredRelationships.InterfaceSource
                && row.To == contract)
            .Select(row => row.From)
            .Distinct(StringComparer.Ordinal)
            .Order(StringComparer.Ordinal)
            .ToList();
        var assembly = statement.From.Type.Assembly;

        return new ContractView(
            contract,
            statement.Source,
            [.. implementers.Where(identity => assembly.GetType(identity) is not { IsInterface: true })],
            [.. implementers.Where(identity => assembly.GetType(identity) is { IsInterface: true })]);
    }

    private static IReadOnlyList<(string Arm, string Baseline, DateOnly? Measured)> ExperimentsOf(
        IReadOnlyList<SpecializationView> specializations,
        IReadOnlyList<IndexRow> index,
        BaselineMeasurements measurements)
    {
        var evidence = specializations.Select(view => view.Record.Evidence.FullName).ToHashSet(StringComparer.Ordinal);

        if (evidence.Count == 0)
        {
            return [];
        }

        return
        [
            .. index
                .Where(row => row.Kind == RelationshipKind.BenchmarkedAgainst
                    && row.Evidence == EvidenceClass.Declared
                    && evidence.Contains(ClassOf(row.From)))
                .Select(row => (Arm: row.From, Baseline: row.To, Measured: MeasuredOf(row, measurements)))
                .Distinct()
                .OrderBy(experiment => experiment.Arm, StringComparer.Ordinal)
                .ThenBy(experiment => experiment.Baseline, StringComparer.Ordinal),
        ];
    }

    private static IReadOnlyList<EvidenceClassReport> EvidenceOf(
        IReadOnlyList<SpecializationView> specializations,
        BaselineMeasurements measurements) =>
        [.. specializations
            .Select(view => view.Record.Evidence)
            .Distinct()
            .OrderBy(type => type.Name, StringComparer.Ordinal)
            .Select(type => EvidenceModel.ReportOf(type, measurements))];

    // A benchmark arm's identity is its class's full name and its method, joined by a dot; the
    // containing class is what a specialization record's evidence names.
    private static string ClassOf(string armIdentity) => armIdentity[..armIdentity.LastIndexOf('.')];


    private static DateOnly? MeasuredOf(IndexRow row, BaselineMeasurements measurements) =>
        measurements.ArmIdentities.Contains(row.From) && measurements.ArmIdentities.Contains(row.To)
            ? measurements.Captured
            : null;


    // The question-end reductions curated as proposals for this concept: applicability the code does
    // not implement, kept apart from the strategy reductions the problems section lists.
    private static IReadOnlyList<ProposedApplication> ProposedOf(Type conceptType) =>
        [.. CuratedRelationships.All
            .Where(relationship => relationship.Kind == RelationshipKind.ReducesTo
                && relationship.Evidence == EvidenceClass.Proposed
                && relationship.From.Kind == RelationshipEndKind.Question
                && relationship.To.Type == conceptType)
            .Select(relationship => new ProposedApplication(
                LeetCodeCatalog.Question(ConceptApplications.SlugOf(relationship.From.Type)).Title,
                ConceptApplications.SlugOf(relationship.From.Type),
                LeetCodeCatalog.Question(ConceptApplications.SlugOf(relationship.From.Type)).Url.AbsoluteUri,
                relationship.Variation?.Title))
            .Distinct()
            .OrderBy(application => application.Title, StringComparer.Ordinal)];
}
