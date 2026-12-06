using DSAExperimentation.Benchmarks.Fixtures;
using DSAExperimentation.Domain.Computing.Hashing;
using DSAExperimentation.Domain.Science.Dna;
using DSAExperimentation.LeetCode.Solutions.MinimumGeneticMutation;
using DSAExperimentation.DataStructures.Associative;
using DSAExperimentation.DataStructures.Graphs.Hamming;

namespace DSAExperimentation.Benchmarks.ProblemSolutions;

// Harness only: both arms are MinimumGeneticMutationSolution's. Same workload
// shape as WordLadderBenchmarks, narrowed to the 4-letter DNA alphabet - which is
// the whole measurable difference between LC 433 and LC 127, now that they share
// DataStructures.Graphs.Hamming. GeneCount stops at LC 433's own bound of 10 genes in
// the bank.
public class MinimumGeneticMutationBenchmarks
{
    private const int GeneLength = 8;
    private const int RandomSeed = 433; private Set<string> _bank = new();

    private HammingGraph _graph = null!;
    private string _startGene = "";
    private string _endGene = "";
    // LC problem number

    [Params(3, 10)]
    public int GeneCount { get; set; }

    [GlobalSetup]
    public void Setup()
    {
        var (genes, startGene, endGene) =
            HammingWorkloads.BuildChain<DnaBases>(GeneCount, GeneLength, seed: RandomSeed);

        _startGene = startGene;
        _endGene = endGene;
        _bank = new Set<string>(genes, ProcessIndependentStringComparer.Instance);
        _graph = HammingGraph.Build(startGene, genes, ProcessIndependentStringComparer.Instance);
    }

    [Benchmark(Baseline = true)]
    public int MutationQueueBfs() =>
        MinimumGeneticMutationSolution.MinMutationByMutationQueue(
            new MinimumGeneticMutationSolution.StartGene(_startGene),
            new MinimumGeneticMutationSolution.EndGene(_endGene),
            _bank);

    [Benchmark]
    public int ReduceGraphBfs() => MinimumGeneticMutationSolution.MinMutationByReduceGraph(_graph, _endGene);
}
