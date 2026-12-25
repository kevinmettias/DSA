using System.Text.RegularExpressions;

namespace DSAExperimentation.Tests.Architecture;

// Every public contract of a structural family must have an executable witness (a production or
// test type implementing it) and must be named by at least one test source. This is the local
// coverage guard for the law-suite convention: a contract with no witness is untested abstraction,
// and a contract no test names has no law suite guarding it.
public sealed class LawSuiteCoverageTests
{
    private static readonly string[] StructuralNamespaces =
        [.. RepositoryTiers.Families.Where(family => family != "Domain").Select(RepositoryTiers.NamespaceOfFamily)];

    private static readonly Lazy<IReadOnlyList<Type>> Contracts = new(FindContracts);
    private static readonly Lazy<IReadOnlyList<Type>> Witnesses = new(FindWitnesses);
    private static readonly Lazy<string> TestSource = new(ReadTestSource);

    [Fact]
    public void EveryStructuralContract_HasAWitnessAndATest()
    {
        var offences = Contracts.Value
            .Select(contract => new
            {
                Contract = contract,
                HasWitness = Witnesses.Value.Any(witness => Implements(witness, contract)),
                HasTest = Regex.IsMatch(
                        TestSource.Value,
                        $@"\b{Regex.Escape(contract.Name.Split('`')[0])}\b",
                        RegexOptions.CultureInvariant)
                    || Witnesses.Value.Any(witness =>
                        Implements(witness, contract)
                        && Regex.IsMatch(
                            TestSource.Value,
                            $@"\b{Regex.Escape(witness.Name.Split('`')[0])}\b",
                            RegexOptions.CultureInvariant)),
            })
            .Where(entry => !entry.HasWitness || !entry.HasTest)
            .Select(entry => $"{entry.Contract.FullName}: witness={entry.HasWitness}, test={entry.HasTest}")
            .ToList();

        Assert.True(offences.Count == 0, string.Join(Environment.NewLine, offences));
    }

    [Fact]
    public void Sweep_FindsTheStructuralContracts()
    {
        Assert.True(Contracts.Value.Count >= 60, $"{Contracts.Value.Count} contracts found.");
    }

    private static IReadOnlyList<Type> FindContracts()
    {
        var assembly = typeof(DSAExperimentation.Relations.Spaces.ConvexSets.IConvexSet<>).Assembly;
        return
        [
            .. assembly.GetTypes()
                .Where(type => type.IsInterface && type.IsPublic)
                .Where(type => StructuralNamespaces.Any(family => type.Namespace?.StartsWith(family, StringComparison.Ordinal) == true))
                .OrderBy(type => type.FullName, StringComparer.Ordinal),
        ];
    }

    private static IReadOnlyList<Type> FindWitnesses()
    {
        var framework = typeof(DSAExperimentation.Relations.Spaces.ConvexSets.IConvexSet<>).Assembly;
        var tests = typeof(LawSuiteCoverageTests).Assembly;
        return [.. framework.GetTypes().Concat(tests.GetTypes()).Where(type => !type.IsInterface)];
    }

    private static bool Implements(Type candidate, Type contract)
    {
        if (!contract.IsGenericTypeDefinition)
        {
            return contract.IsAssignableFrom(candidate);
        }

        return candidate.GetInterfaces().Any(implemented =>
            implemented.IsGenericType && implemented.GetGenericTypeDefinition() == contract);
    }

    private static string ReadTestSource()
    {
        var root = RepositoryFiles.Root();
        var files = RepositoryFiles.SourceFilesIn(Path.Combine(root, "DSAExperimentation.Tests"))
            .Concat(RepositoryFiles.SourceFilesIn(Path.Combine(root, "DSAExperimentation.Learning.Tests")));
        return string.Join(Environment.NewLine, files.Select(file => File.ReadAllText(file)));
    }
}
