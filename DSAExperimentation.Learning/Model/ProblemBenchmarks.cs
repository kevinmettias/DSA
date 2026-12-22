using DSAExperimentation.Benchmarks;

using DSAExperimentation.LeetCode.Solutions.NetworkDelayTime;

namespace DSAExperimentation.Learning.Model;

// The evidence-model bridge from an application problem to its benchmark class: every problem's
// generated ProblemSolutions benchmark is named after the solution type, with one algorithm-level
// class shared for shortest-path variants (ShortestPathAlgorithmBenchmarks measures NetworkDelayTime).
// The map is built once and a test holds it to one benchmark class per curated problem.
internal static class ProblemBenchmarks
{
    private const string BenchmarkNamespace = "DSAExperimentation.Benchmarks.ProblemSolutions";

    private static readonly Lazy<IReadOnlyDictionary<Type, Type>> BySolution = new(Build);

    internal static Type? Of(Type solutionType) =>
        BySolution.Value.TryGetValue(solutionType, out var benchmarkType) ? benchmarkType : null;

    internal static IReadOnlyDictionary<Type, Type> All => BySolution.Value;

    private static IReadOnlyDictionary<Type, Type> Build()
    {
        var benchmarkTypes = typeof(LibraryReach).Assembly
            .GetTypes()
            .Where(type => type.IsClass && string.Equals(type.Namespace, BenchmarkNamespace, StringComparison.Ordinal))
            .Where(type => type.Name.EndsWith("Benchmarks", StringComparison.Ordinal))
            .GroupBy(type => type.Name, StringComparer.Ordinal)
            .ToDictionary(group => group.Key, group => group.First(), StringComparer.Ordinal);
        var map = new Dictionary<Type, Type>();

        foreach (var solutionType in CuratedProblems.All)
        {
            var stem = solutionType.Name.EndsWith("Solution", StringComparison.Ordinal)
                ? solutionType.Name[..^"Solution".Length]
                : solutionType.Name;

            if (benchmarkTypes.TryGetValue(stem + "Benchmarks", out var benchmarkType))
            {
                map[solutionType] = benchmarkType;
            }
        }

        // The one shared algorithm-level benchmark class, named for the choice it measures.
        map[typeof(NetworkDelayTimeSolution)] = benchmarkTypes["ShortestPathAlgorithmBenchmarks"];

        return map;
    }
}
