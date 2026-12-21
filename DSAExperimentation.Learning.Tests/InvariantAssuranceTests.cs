using System.Reflection;

using DSAExperimentation.Learning.Model;

namespace DSAExperimentation.Learning.Tests;

// The invariant-assurance catalog (ARCHITECTURE §21.7): every concrete top-level tier witness has a
// recorded realization, the catalog names only existing witnesses, and the three realizations stay
// distinct on the witnesses whose contracts depend on them.
public sealed class InvariantAssuranceTests
{
    private const string SuccessorsInterface = "DSAExperimentation.DataStructures.Graphs.Dags.IDagSuccessors`2";
    private const string TopologyInterface = "DSAExperimentation.DataStructures.Graphs.Dags.IDagTopology`2";
    private const string ParentStepInterface = "DSAExperimentation.DataStructures.Graphs.Dags.Trees.IParentStep`1";

    [Fact]
    public void EveryConcreteTierWitness_HasARecordedRealization()
    {
        var catalog = InvariantAssuranceCatalog.All
            .Select(record => record.Witness)
            .ToHashSet(StringComparer.Ordinal);
        var witnesses = WitnessAssemblies()
            .SelectMany(assembly => assembly.GetTypes())
            .Where(IsConcreteTierWitness)
            .Select(type => SimpleNameOf(type))
            .Distinct(StringComparer.Ordinal)
            .ToList();
        var missing = witnesses.Where(witness => !catalog.Contains(witness)).ToList();

        Assert.NotEmpty(witnesses);
        Assert.True(missing.Count == 0, $"Tier witnesses with no invariant-assurance record: {string.Join(", ", missing)}.");
    }

    [Fact]
    public void EveryRecordedWitness_NamesAnExistingType()
    {
        var names = WitnessAssemblies()
            .SelectMany(assembly => assembly.GetTypes())
            .Select(type => SimpleNameOf(type))
            .ToHashSet(StringComparer.Ordinal);

        Assert.All(InvariantAssuranceCatalog.All, record => Assert.Contains(record.Witness, names));
    }

    [Theory]
    [InlineData("BinaryTreeTopology", "Trusted")]
    [InlineData("BinaryTreeForm", "Validated")]
    [InlineData("HeapArraySuccessors", "ConstructionPreserved")]
    [InlineData("ParentArraySuccessors", "Validated")]
    [InlineData("StaticTreeSuccessors", "Inherited")]
    [InlineData("TrieTopology", "ConstructionPreserved")]
    public void Realization_DistinguishesConstructionValidationAndTrust(string witness, string expected)
    {
        Assert.Equal(expected, InvariantAssuranceCatalog.All.Single(record => record.Witness == witness).Realization.ToString());
    }

    private static IEnumerable<Assembly> WitnessAssemblies() =>
        [
            typeof(DSAExperimentation.Algorithms.Graphs.Reducing.Reduce).Assembly,
            Assembly.Load("DSAExperimentation.LeetCode.Solutions"),
        ];

    private static bool IsConcreteTierWitness(Type type) =>
        (type.IsClass || (type.IsValueType && !type.IsEnum))
        && !type.IsAbstract
        && !type.IsNestedPrivate
        && !type.IsDefined(typeof(System.Runtime.CompilerServices.CompilerGeneratedAttribute), inherit: false)
        && !type.Name.StartsWith('<')
        && ImplementsTierInterface(type);

    private static bool ImplementsTierInterface(Type type)
    {
        foreach (var implemented in type.GetInterfaces())
        {
            if (!implemented.IsGenericType)
            {
                continue;
            }

            var definition = implemented.GetGenericTypeDefinition();
            var name = definition.FullName ?? definition.Name;

            if (name is SuccessorsInterface or TopologyInterface or ParentStepInterface)
            {
                return true;
            }
        }

        return false;
    }

    private static string SimpleNameOf(Type type)
    {
        var name = type.Name;
        var tick = name.IndexOf('`', StringComparison.Ordinal);
        return tick < 0 ? name : name[..tick];
    }
}
