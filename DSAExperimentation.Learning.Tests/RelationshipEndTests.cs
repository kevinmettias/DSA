using System.Reflection;

using DSAExperimentation.Algorithms.Reducing;
using DSAExperimentation.Domain.Devices.Compass;
using DSAExperimentation.Learning.Model;
using DSAExperimentation.Learning.Tests.Concepts;

namespace DSAExperimentation.Learning.Tests;

// A relationship's ends (ARCHITECTURE 21.4): a concept type, a library type, a strategy named by its
// solution type and method, a question, or a Domain model. Each factory refuses a type that is not of
// its own tier, so a curated relationship's typeof is held to the tier it claims.
public sealed partial class RelationshipEndTests
{
    private const string SolutionsAssemblyName = "DSAExperimentation.LeetCode.Solutions";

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
        var (solution, method) = AStrategy();

        var end = RelationshipEnd.Strategy(solution, method.Name);

        Assert.Equal(RelationshipEndKind.Strategy, end.Kind);
        Assert.Equal(method.Name, end.Member);
        Assert.Equal($"{solution.FullName}.{method.Name}", end.Identity);
    }

    [Fact]
    public void Strategy_AMethodTheTypeDoesNotDeclare_IsRefused()
    {
        var (solution, _) = AStrategy();

        Assert.Throws<ArgumentException>(() => RelationshipEnd.Strategy(solution, "NoSuchStrategy"));
    }

    [Fact]
    public void Question_StatesASolutionType()
    {
        var (solution, _) = AStrategy();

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
        var (solution, method) = AStrategy();

        RelationshipEnd[] ends =
        [
            RelationshipEnd.Concept(typeof(ProbeConcept)),
            RelationshipEnd.LibraryType(typeof(Reduce)),
            RelationshipEnd.Strategy(solution, method.Name),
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
        var (solution, method) = AStrategy();
        var question = RelationshipEnd.Question(solution);
        var strategy = RelationshipEnd.Strategy(solution, method.Name);

        Assert.Equal(solution.FullName, question.Identity);
        Assert.Equal($"{solution.FullName}.{method.Name}", strategy.Identity);
    }

    // The solutions are internal to their project, and the item grants that project's internals to the
    // learning project alone, not to its tests, so the probe reads one solution type and method by
    // reflection rather than naming them.
    private static (Type Solution, MethodInfo Method) AStrategy()
    {
        var solutions = Assembly.Load(SolutionsAssemblyName);
        var solution = solutions.GetTypes()
            .Where(type => type.IsClass && type.Namespace?.StartsWith($"{SolutionsAssemblyName}.", StringComparison.Ordinal) == true)
            .OrderBy(type => type.FullName, StringComparer.Ordinal)
            .First(type => StrategyMethodsOf(type).Any());

        return (solution, StrategyMethodsOf(solution).First());
    }

    private static IEnumerable<MethodInfo> StrategyMethodsOf(Type type) =>
        type.GetMethods(BindingFlags.Public | BindingFlags.Static | BindingFlags.DeclaredOnly)
            .Where(method => !method.IsSpecialName);
}
