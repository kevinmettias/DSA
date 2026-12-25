using DSAExperimentation.Domain.Devices.Compass;
using DSAExperimentation.Learning.Model;
using DSAExperimentation.Learning.Tests.Concepts;
using DSAExperimentation.Algorithms.Graphs.Reducing;
using DSAExperimentation.Operations.Monoids;
using DSAExperimentation.Relations.Graphs;
using DSAExperimentation.Values.Numbers;

namespace DSAExperimentation.Learning.Tests;

// A relationship's ends (ARCHITECTURE 21.4): a concept type, a library type, a strategy named by its
// solution type and method, a question, or a Domain model. Each factory refuses a type that is not of
// its own tier, so a curated relationship's typeof is held to the tier it claims.
public sealed partial class RelationshipEndTests
{
    [Fact]
    public void Concept_StatesAConceptType()
    {
        var end = RelationshipEnd.Concept(typeof(ProbeConcept));

        Assert.Equal(RelationshipEndKind.Concept, end.Kind);
        Assert.Equal(typeof(ProbeConcept), end.Type);
        Assert.Null(end.Member);
        Assert.Equal(typeof(ProbeConcept).FullName, end.Identity);
    }

    [Fact]
    public void Concept_ATypeThatIsNotAConcept_IsRefused() =>
        Assert.Throws<ArgumentException>(() => RelationshipEnd.Concept(typeof(Reduce)));

    // One type of each family that is not under the four the index began with.
    [Theory]
    [InlineData(typeof(IRoundedMonoid<>))]
    [InlineData(typeof(IWeightMatrix<>))]
    [InlineData(typeof(RoundingError))]
    public void LibraryType_StatesATypeOfAnyFamily(Type type) =>
        Assert.Equal(type.FullName, RelationshipEnd.LibraryType(type).Identity);

    [Fact]
    public void LibraryType_StatesALibraryTypeAndRefusesADomainType()
    {
        var end = RelationshipEnd.LibraryType(typeof(Reduce));

        Assert.Equal(RelationshipEndKind.LibraryType, end.Kind);
        Assert.Equal(typeof(Reduce).FullName, end.Identity);
        Assert.Throws<ArgumentException>(() => RelationshipEnd.LibraryType(typeof(CompassPoint)));
    }

    [Fact]
    public void Strategy_StatesASolutionTypeAndItsMethod()
    {
        var (solution, strategy) = TestStrategies.Any();

        var end = RelationshipEnd.Strategy(solution, strategy);

        Assert.Equal(RelationshipEndKind.Strategy, end.Kind);
        Assert.Equal(strategy, end.Member);
        Assert.Equal($"{solution.FullName}.{strategy}", end.Identity);
    }

    [Fact]
    public void Strategy_AMethodTheTypeDoesNotDeclare_IsRefused()
    {
        var (solution, _) = TestStrategies.Any();

        Assert.Throws<ArgumentException>(() => RelationshipEnd.Strategy(solution, "NoSuchStrategy"));
    }

    [Fact]
    public void Question_StatesASolutionType()
    {
        var (solution, _) = TestStrategies.Any();

        var end = RelationshipEnd.Question(solution);

        Assert.Equal(RelationshipEndKind.Question, end.Kind);
        Assert.Equal(solution.FullName, end.Identity);
    }

    [Fact]
    public void DomainModel_StatesADomainTypeAndRefusesALibraryType()
    {
        var end = RelationshipEnd.DomainModel(typeof(CompassPoint));

        Assert.Equal(RelationshipEndKind.DomainModel, end.Kind);
        Assert.Equal(typeof(CompassPoint).FullName, end.Identity);
        Assert.Throws<ArgumentException>(() => RelationshipEnd.DomainModel(typeof(Reduce)));
    }

    [Fact]
    public void EveryKindOfEnd_IsConstructibleInOnePlace()
    {
        var (solution, strategy) = TestStrategies.Any();

        RelationshipEnd[] ends =
        [
            RelationshipEnd.Concept(typeof(ProbeConcept)),
            RelationshipEnd.LibraryType(typeof(Reduce)),
            RelationshipEnd.Strategy(solution, strategy),
            RelationshipEnd.Question(solution),
            RelationshipEnd.DomainModel(typeof(CompassPoint)),
        ];

        Assert.Equal(
            [
                RelationshipEndKind.Concept,
                RelationshipEndKind.LibraryType,
                RelationshipEndKind.Strategy,
                RelationshipEndKind.Question,
                RelationshipEndKind.DomainModel,
            ],
            ends.Select(end => end.Kind));
    }

    [Fact]
    public void RelationshipEnd_Identity_IsTheTypesFullNameAndAStrategysMethodSuffix()
    {
        var (solution, strategy) = TestStrategies.Any();
        var question = RelationshipEnd.Question(solution);
        var strategyEnd = RelationshipEnd.Strategy(solution, strategy);

        Assert.Equal(solution.FullName, question.Identity);
        Assert.Equal($"{solution.FullName}.{strategy}", strategyEnd.Identity);
    }
}
