using PriorityQueueConcept = DSAExperimentation.Learning.Concepts.PriorityQueue;
using DSAExperimentation.Domain.Mathematics.Algebra.Monoids;
using DSAExperimentation.DataStructures.Capabilities.PriorityQueues;
using DSAExperimentation.Learning.Concepts;
using DSAExperimentation.Learning.Model;
using DSAExperimentation.Learning.Tests.Concepts;
using DSAExperimentation.Algorithms.Graphs.Reducing;

namespace DSAExperimentation.Learning.Tests;

// One relationship (ARCHITECTURE 21.4): every kind and evidence class is constructible over a probe
// concept, and a Proposed relationship is never stored as Uses or Implements. Potential applicability
// is a Proposed reduction - an unimplemented one - not a claim that the code already does it.
public sealed partial class RelationshipTests
{
    private const string Source = "Relationships/Probe.cs";

    [Fact]
    public void EveryRelationshipKind_IsConstructibleOverAProbeConcept() =>
        Assert.All(
            Enum.GetValues<RelationshipKind>(),
            kind =>
            {
                var relationship = new Relationship(StatementOf(kind), EvidenceClass.Declared, Source);

                Assert.Equal(kind, relationship.Kind);
                Assert.Equal(kind, relationship.Statement.Kind);
                Assert.Equal(typeof(ProbeConcept), relationship.From.Type);
                Assert.Equal(typeof(Reduce), relationship.To.Type);
            });

    [Fact]
    public void EveryEvidenceClass_IsConstructibleOverAProbeConcept() =>
        Assert.All(
            Enum.GetValues<EvidenceClass>(),
            evidence =>
            {
                var relationship = new Relationship(StatementOf(RelationshipKind.Refines), evidence, Source);

                Assert.Equal(evidence, relationship.Evidence);
            });

    [Fact]
    public void AProposedUse_IsRefused() =>
        Assert.Throws<ArgumentException>(
            () => new Relationship(StatementOf(RelationshipKind.Uses), EvidenceClass.Proposed, Source));

    [Fact]
    public void AProposedImplementation_IsRefused() =>
        Assert.Throws<ArgumentException>(
            () => new Relationship(StatementOf(RelationshipKind.Implements), EvidenceClass.Proposed, Source));

    [Fact]
    public void APotentialApplicability_IsRecordedAsAProposedReduction()
    {
        var relationship = new Relationship(StatementOf(RelationshipKind.ReducesTo), EvidenceClass.Proposed, Source);

        Assert.Equal(RelationshipKind.ReducesTo, relationship.Kind);
        Assert.Equal(EvidenceClass.Proposed, relationship.Evidence);
    }

    [Fact]
    public void ARelationshipWithoutASource_IsRefused() =>
        Assert.Throws<ArgumentException>(
            () => new Relationship(StatementOf(RelationshipKind.Refines), EvidenceClass.Declared, " "));

    [Fact]
    public void Relationship_FromAndTo_AreTheStatementsOwnEnds()
    {
        var statement = StatementOf(RelationshipKind.Refines);
        var relationship = new Relationship(statement, EvidenceClass.Declared, Source);

        Assert.Equal(statement.From, relationship.From);
        Assert.Equal(statement.To, relationship.To);
    }

    [Fact]
    public void ReducesTo_AStrategyToAConcept_KeepsTheVariationItNames()
    {
        var (solution, strategy) = TestStrategies.Any();

        var reduction = Relationship.ReducesTo(
            (solution, strategy),
            typeof(TreeFold),
            TreeFold.HeightMeasure,
            Source);

        Assert.Same(TreeFold.HeightMeasure, reduction.Variation);
        Assert.Equal(RelationshipKind.ReducesTo, reduction.Kind);
    }

    [Fact]
    public void ReducesTo_AStrategyReductionWithoutAVariation_IsRefused()
    {
        var (solution, strategy) = TestStrategies.Any();

        Assert.Throws<ArgumentException>(
            () => new Relationship(
                new RelationshipStatement(
                    RelationshipEnd.Strategy(solution, strategy),
                    RelationshipKind.ReducesTo,
                    RelationshipEnd.Concept(typeof(TreeFold))),
                EvidenceClass.Declared,
                Source));
    }

    [Fact]
    public void AVariationOnANonReduction_IsRefused()
    {
        var statement = new RelationshipStatement(
            RelationshipEnd.Concept(typeof(TreeFold)),
            RelationshipKind.Refines,
            RelationshipEnd.Concept(typeof(DagFold)));

        Assert.Throws<ArgumentException>(
            () => new Relationship(statement, EvidenceClass.Declared, Source, TreeFold.HeightMeasure));
    }

    [Fact]
    public void Refines_SpecialisedAndGeneralConcepts_StatesTheSpecialisedOneAsFrom()
    {
        var relationship = Relationship.Refines(typeof(TreeFold), typeof(DagFold), Source);

        Assert.Equal(typeof(TreeFold), relationship.From.Type);
        Assert.Equal(typeof(DagFold), relationship.To.Type);
        Assert.Equal(RelationshipKind.Refines, relationship.Kind);
    }

    [Fact]
    public void AlternativeTo_TwoConcepts_StatesTheFirstAsFrom()
    {
        var relationship = Relationship.AlternativeTo(typeof(TreeFold), typeof(DagFold), Source);

        Assert.Equal(typeof(TreeFold), relationship.From.Type);
        Assert.Equal(typeof(DagFold), relationship.To.Type);
        Assert.Equal(RelationshipKind.AlternativeTo, relationship.Kind);
        Assert.Null(relationship.Variation);
    }

    [Fact]
    public void EquivalentTo_TwoFormulationsOfOneComputation_StatesTheFirstAsFrom()
    {
        var relationship = Relationship.EquivalentTo(typeof(TreeFold), typeof(DagFold), Source);

        Assert.Equal(typeof(TreeFold), relationship.From.Type);
        Assert.Equal(typeof(DagFold), relationship.To.Type);
        Assert.Equal(RelationshipKind.EquivalentTo, relationship.Kind);
        Assert.Null(relationship.Variation);
    }

    [Fact]
    public void TheIndex_RecordsTheLowerBoundAsASpecializationOfMonotoneBoundarySearch() =>
        Assert.Contains(
            CuratedRelationships.All,
            relationship => relationship.Kind == RelationshipKind.Refines
                && relationship.From.Type == typeof(LowerBoundSearch)
                && relationship.To.Type == typeof(MonotoneBoundarySearch));

    [Fact]
    public void TheIndex_DoesNotCallTheLowerBoundEquivalentToTheGeneralBoundarySearch() =>
        Assert.DoesNotContain(
            CuratedRelationships.All,
            relationship => relationship.Kind == RelationshipKind.EquivalentTo
                && relationship.From.Type == typeof(LowerBoundSearch)
                && relationship.To.Type == typeof(MonotoneBoundarySearch));

    [Fact]
    public void TheIndex_ViewsTheMemoizedRecurrenceAsARepresentationOfDagDependencyEvaluation()
    {
        Assert.Contains(
            CuratedRelationships.All,
            relationship => relationship.Kind == RelationshipKind.Represents
                && relationship.From.Type == typeof(MemoizedRecurrence)
                && relationship.To.Type == typeof(DagFold));
        Assert.DoesNotContain(
            CuratedRelationships.All,
            relationship => relationship.Kind == RelationshipKind.Composes
                && relationship.From.Type == typeof(MemoizedRecurrence)
                && relationship.To.Type == typeof(DagFold));
    }

    [Fact]
    public void ReducesTo_GeneralAndSpecializedConcepts_StatesTheGeneralAsFrom()
    {
        var relationship = Relationship.ReducesTo(typeof(OrderedSet), typeof(LowerBoundSearch), Source);

        Assert.Equal(typeof(OrderedSet), relationship.From.Type);
        Assert.Equal(typeof(LowerBoundSearch), relationship.To.Type);
        Assert.Equal(RelationshipKind.ReducesTo, relationship.Kind);
        Assert.Null(relationship.Variation);
    }

    [Fact]
    public void Composes_WithAVariation_KeepsTheVariationThatScopesIt()
    {
        var relationship = Relationship.Composes(
            typeof(RangeAggregation), typeof(TreeFold), RangeAggregation.HierarchicalHalving, Source);

        Assert.Equal(RelationshipKind.Composes, relationship.Kind);
        Assert.Same(RangeAggregation.HierarchicalHalving, relationship.Variation);
    }

    [Fact]
    public void AlternativeImplementation_TwoLibraryTypes_StatesThemAsAlternativeTo()
    {
        var relationship = Relationship.AlternativeImplementation(
            typeof(DSAExperimentation.DataStructures.Graphs.Dags.Trees.Forests.FenwickTree<,>),
            typeof(DSAExperimentation.DataStructures.Graphs.Dags.Trees.Binary.Segment.SegmentTree<,>),
            Source);

        Assert.Equal(RelationshipEndKind.LibraryType, relationship.From.Kind);
        Assert.Equal(RelationshipEndKind.LibraryType, relationship.To.Kind);
        Assert.Equal(RelationshipKind.AlternativeTo, relationship.Kind);
        Assert.Null(relationship.Variation);
    }

    [Fact]
    public void Represents_ARepresentationAndTheConceptItPresents_StatesTheRepresentationAsFrom()
    {
        var relationship = Relationship.Represents(typeof(BinaryHeap), typeof(PriorityQueueConcept), Source);

        Assert.Equal(typeof(BinaryHeap), relationship.From.Type);
        Assert.Equal(typeof(PriorityQueueConcept), relationship.To.Type);
        Assert.Equal(RelationshipKind.Represents, relationship.Kind);
        Assert.Null(relationship.Variation);
    }

    [Fact]
    public void Composes_WholeAndPart_StatesTheWholeAsFrom()
    {
        var relationship = Relationship.Composes(typeof(TreeFold), typeof(DagFold), Source);

        Assert.Equal(typeof(TreeFold), relationship.From.Type);
        Assert.Equal(typeof(DagFold), relationship.To.Type);
        Assert.Equal(RelationshipKind.Composes, relationship.Kind);
        Assert.Null(relationship.Variation);
    }

    [Fact]
    public void Requires_ADependentConceptAndItsRequirement_StatesTheDependentAsFrom()
    {
        var relationship = Relationship.Requires(typeof(TreeFold), typeof(DagFold), Source);

        Assert.Equal(typeof(TreeFold), relationship.From.Type);
        Assert.Equal(typeof(DagFold), relationship.To.Type);
        Assert.Equal(RelationshipKind.Requires, relationship.Kind);
    }

    [Fact]
    public void ImplementsDomain_ADomainModelAndAConcept_StatesTheModelAsFrom()
    {
        var relationship = Relationship.ImplementsDomain(
            typeof(DSAExperimentation.Domain.Mathematics.Algebra.Monoids.Minimum<int>), typeof(TreeFold), Source);

        Assert.Equal(RelationshipEndKind.DomainModel, relationship.From.Kind);
        Assert.Equal(typeof(TreeFold), relationship.To.Type);
        Assert.Equal(RelationshipKind.Implements, relationship.Kind);
    }

    [Fact]
    public void ProposedReduction_AQuestionAndAConcept_IsProposedAndNamesTheQuestionAsFrom()
    {
        var (solution, _) = TestStrategies.Any();

        var relationship = Relationship.ProposedReduction(solution, typeof(TreeFold), TreeFold.HeightMeasure, Source);

        Assert.Equal(RelationshipEndKind.Question, relationship.From.Kind);
        Assert.Equal(typeof(TreeFold), relationship.To.Type);
        Assert.Equal(RelationshipKind.ReducesTo, relationship.Kind);
        Assert.Equal(EvidenceClass.Proposed, relationship.Evidence);
        Assert.Same(TreeFold.HeightMeasure, relationship.Variation);
    }

    [Fact]
    public void Implements_ALibraryTypeAndAConcept_StatesTheTypeAsFrom()
    {
        var relationship = Relationship.Implements(typeof(Reduce), typeof(TreeFold), Source);

        Assert.Equal(typeof(Reduce), relationship.From.Type);
        Assert.Equal(RelationshipEndKind.LibraryType, relationship.From.Kind);
        Assert.Equal(typeof(TreeFold), relationship.To.Type);
        Assert.Equal(RelationshipEndKind.Concept, relationship.To.Kind);
        Assert.Equal(RelationshipKind.Implements, relationship.Kind);
    }

    [Fact]
    public void States_AContractAndAConcept_StatesTheContractAsFrom()
    {
        var relationship = Relationship.States(typeof(IPriorityQueue<,>), typeof(PriorityQueueConcept), Source);

        Assert.Equal(RelationshipEndKind.LibraryType, relationship.From.Kind);
        Assert.Equal(typeof(PriorityQueueConcept), relationship.To.Type);
        Assert.Equal(RelationshipKind.States, relationship.Kind);
        Assert.Equal(EvidenceClass.Declared, relationship.Evidence);
    }

    [Fact]
    public void StatesDomain_ADomainContractAndAConcept_StatesTheModelAsFrom()
    {
        var relationship = Relationship.StatesDomain(typeof(IMonoid<>), typeof(AlgebraicLaw), Source);

        Assert.Equal(RelationshipEndKind.DomainModel, relationship.From.Kind);
        Assert.Equal(RelationshipKind.States, relationship.Kind);
    }

    [Fact]
    public void States_AClassInPlaceOfAnInterface_IsRefused() =>
        Assert.Throws<ArgumentException>(() => Relationship.States(typeof(Reduce), typeof(TreeFold), Source));

    [Fact]
    public void RelationshipKinds_AreExactlySectionsThirteen() =>
        Assert.Equal(
            [
                "Refines",
                "Composes",
                "Implements",
                "Represents",
                "ReducesTo",
                "Requires",
                "Eliminates",
                "AlternativeTo",
                "Uses",
                "BenchmarkedAgainst",
                "EquivalentTo",
                "DualOf",
                "States",
            ],
            Enum.GetNames<RelationshipKind>());

    [Fact]
    public void EvidenceClasses_AreExactlySectionsFive() =>
        Assert.Equal(
            ["Declared", "Derived", "Verified", "Measured", "Proposed"],
            Enum.GetNames<EvidenceClass>());

    private static RelationshipStatement StatementOf(RelationshipKind kind) =>
        new(RelationshipEnd.Concept(typeof(ProbeConcept)), kind, RelationshipEnd.LibraryType(typeof(Reduce)));
}
