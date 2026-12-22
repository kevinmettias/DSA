using DSAExperimentation.Learning.Model;
using DSAExperimentation.Learning.Tests.Concepts;

namespace DSAExperimentation.Learning.Tests;

// A concept's rule (ARCHITECTURE 21.4): it carries a title and one or more of the eleven families, its
// variations are static members that belong to exactly one concept, and each variation names its one
// change on one line. The probe concept is what each rule was first proved over; P1.3's slice
// concepts are checked beside it.
public sealed partial class ConceptTests
{
    private const string LearningConceptNamespace = "DSAExperimentation.Learning.Concepts";

    [Fact]
    public void ProbeConcept_CarriesATitleAndAtLeastOneFamily()
    {
        var concept = ConceptSet.InstanceOf(typeof(ProbeConcept));

        Assert.False(string.IsNullOrWhiteSpace(concept.Title));
        Assert.NotEmpty(concept.Families);
        Assert.Equal(concept.Families.Count, concept.Families.Distinct().Count());
    }

    [Fact]
    public void EveryConceptInTheAssemblies_CarriesATitleAndOneOrMoreFamilies() =>
        AssertNoFindings(ConceptsUnderTest().SelectMany(FindingsIn));

    [Fact]
    public void EveryVariation_BelongsToTheConceptThatDeclaresIt() =>
        AssertNoFindings(
            ConceptsUnderTest()
                .SelectMany(type => ConceptSet.VariationsOf(type)
                    .Where(variation => variation.Concept != type)
                    .Select(variation =>
                        $"{type.FullName}.{variation.Title} names {variation.Concept.FullName} as its concept.")));

    [Fact]
    public void EveryVariation_HasATitleAndOneLineOfChange() =>
        AssertNoFindings(
            ConceptsUnderTest()
                .SelectMany(type => ConceptSet.VariationsOf(type).Select(variation => (Type: type, Variation: variation)))
                .Where(entry => string.IsNullOrWhiteSpace(entry.Variation.Title)
                    || string.IsNullOrWhiteSpace(entry.Variation.Change)
                    || entry.Variation.Change.Contains('\n')
                    || entry.Variation.Change.Contains('\r'))
                .Select(entry => $"{entry.Type.FullName} declares a variation without a written title and one-line change."));

    [Fact]
    public void EveryVariation_TitleIsDeclaredOnceOnItsConcept() =>
        AssertNoFindings(
            ConceptsUnderTest()
                .SelectMany(type => ConceptSet.VariationsOf(type)
                    .GroupBy(variation => variation.Title)
                    .Where(title => title.Count() > 1)
                    .Select(title => $"{type.FullName} declares the variation {title.Key} more than once.")));

    [Fact]
    public void TheLearningProjectsConcepts_LiveInTheConceptsNamespace() =>
        AssertNoFindings(
            ConceptSet.TypesIn(typeof(Concept).Assembly)
                .Where(type => type.Namespace != LearningConceptNamespace)
                .Select(type => $"{type.FullName} is declared outside {LearningConceptNamespace}."));

    [Fact]
    public void TheLearningProjectsConcepts_HaveAuthoredMarkdownBesideThem() =>
        AssertNoFindings(
            ConceptDocuments.WithoutDocument(ConceptSet.TypesIn(typeof(Concept).Assembly), LearningConceptsFolder())
                .Select(type => $"{type.FullName} has no Markdown beside it."));

    [Fact]
    public void ConceptFamilies_AreExactlySectionsEleven() =>
        Assert.Equal(
            [
                "FrontierExploration",
                "DependencyEvaluation",
                "BoundaryMaintenance",
                "IncrementalAggregation",
                "CandidateDominance",
                "EquivalenceRelations",
                "ConstraintSatisfaction",
                "PrefixAndSuffixIndexing",
                "RecursiveDecomposition",
                "StateSpaceOptimization",
                "AdversarialSearch",
                "SequenceScanning",
                "OrderingAndSelection",
                "StructuredDataManipulation",
                "NumericAndRandomizedComputation",
                "SimulationAndText",
            ],
            Enum.GetNames<ConceptFamily>());

    // A record whose heading the specialized concept's document lacks would render without its prose;
    // the pairing check the probe proves is applied to the learning project's own records here.
    [Fact]
    public void EveryLearningRecord_PairsWithItsSpecializedDocumentsHeading()
    {
        var findings = ConceptDocuments.SpecializationFindings(
            ConceptSet.TypesIn(typeof(Concept).Assembly),
            LearningConceptsFolder());

        Assert.True(findings.Count == 0, string.Join(Environment.NewLine, findings));
    }

    // The page's authored skeleton is the same for every concept, not only the slices': each of the
    // twelve sections is present in every concept's document, so no page renders the placeholder.
    [Fact]
    public void EveryConceptDocument_CarriesAllTwelveAuthoredSections() =>
        AssertNoFindings(
            ConceptSet.TypesIn(typeof(Concept).Assembly)
                .SelectMany(MissingSectionsOf)
                .ToList());

    private static IEnumerable<string> MissingSectionsOf(Type conceptType)
    {
        var document = File.ReadAllText(ConceptDocuments.PathOf(conceptType, LearningConceptsFolder()));

        return ConceptSections.BodiesOf(document)
            .Where(section => section.Body is null)
            .Select(section => $"{conceptType.Name} lacks the '{section.Title}' section.");
    }

    private static string LearningConceptsFolder() => Path.Combine(TestRepository.FolderOf("DSAExperimentation.Learning"), "Concepts");

    // The learning project's concepts and the probe concept's assembly: the rules are stated over the
    // production concepts P1.3 and P1.4-W2 added and proved over the probe before they existed.
    private static IEnumerable<Type> ConceptsUnderTest() =>
        new[] { typeof(Concept).Assembly, typeof(ProbeConcept).Assembly }.SelectMany(ConceptSet.TypesIn).Distinct();

    private static IEnumerable<string> FindingsIn(Type conceptType)
    {
        var concept = ConceptSet.InstanceOf(conceptType);

        if (string.IsNullOrWhiteSpace(concept.Title))
        {
            yield return $"{conceptType.FullName} has no title.";
        }

        if (concept.Families.Count == 0)
        {
            yield return $"{conceptType.FullName} belongs to no family.";
        }

        if (concept.Families.Distinct().Count() != concept.Families.Count)
        {
            yield return $"{conceptType.FullName} lists a family more than once.";
        }

        foreach (var family in concept.Families.Where(family => !Enum.IsDefined(family)).Distinct())
        {
            yield return $"{conceptType.FullName} names {family}, outside ARCHITECTURE 21.4's eleven families.";
        }
    }

    private static void AssertNoFindings(IEnumerable<string> findings)
    {
        var list = findings.ToList();
        var report = string.Join(Environment.NewLine, list);

        Assert.True(list.Count == 0, report);
    }
}
