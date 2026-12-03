using BenchmarkDotNet.Columns;
using BenchmarkDotNet.Reports;

namespace DSAExperimentation.Benchmarks;

// Puts the Workload column in every run's table. It lives in this file of its own so a later column
// provider lands beside it rather than editing BenchmarkConfig more than its one added line.
internal sealed class WorkloadColumnProvider : IColumnProvider
{
    public static WorkloadColumnProvider Instance { get; } = new();

    public IEnumerable<IColumn> GetColumns(Summary summary) => [WorkloadColumn.Instance];
}
