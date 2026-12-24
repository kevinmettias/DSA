using DSAExperimentation.Domain.Mathematics.Category;

namespace DSAExperimentation.Tests.Domain.Mathematics.Category;

public sealed class GraphIsomorphismZeroKnowledgeTests
{
    private static readonly bool[][] Triangle =
    [
        [false, true, true],
        [true, false, true],
        [true, true, false],
    ];

    private static readonly bool[][] Path =
    [
        [false, true, false],
        [true, false, true],
        [false, true, false],
    ];

    [Fact]
    public void ProveAndVerify_AcceptAValidIsomorphismWitness()
    {
        int[] witness = [1, 2, 0];
        var second = GraphIsomorphismZeroKnowledge.Permute(Triangle, witness);
        var transcript = GraphIsomorphismZeroKnowledge.Prove(Triangle, second, witness, rounds: 12, seed: 4);
        var simulator = GraphIsomorphismZeroKnowledge.Simulate(
            Triangle, second, [0, 1, 1, 0, 0, 1], rounds: 6, seed: 9);

        Assert.True(GraphIsomorphismZeroKnowledge.Verify(Triangle, second, transcript));
        Assert.True(GraphIsomorphismZeroKnowledge.Verify(Triangle, second, simulator));
    }

    [Fact]
    public void Simulator_VerifiesWithoutWitnessAndProverRejectsNonIsomorphicGraphs()
    {
        var simulated = GraphIsomorphismZeroKnowledge.Simulate(Path, Triangle, [0, 1, 0, 1], rounds: 4, seed: 2);

        Assert.True(GraphIsomorphismZeroKnowledge.Verify(Path, Triangle, simulated));
        Assert.Throws<ArgumentException>(() =>
            GraphIsomorphismZeroKnowledge.Prove(Path, Triangle, [0, 1, 2], rounds: 4));
        Assert.False(GraphIsomorphismZeroKnowledge.Verify(
            Path,
            Triangle,
            new GraphIsomorphismTranscript(
                [new GraphIsomorphismRound(Triangle, 0, [0, 1, 2])])));
    }

    // A prover may answer with anything; an answer that is no permutation fails the round.
    [Fact]
    public void Verify_AResponseThatIsNoPermutation_IsRejected()
    {
        bool[][] path = [[false, true, false], [true, false, true], [false, true, false]];

        foreach (var response in new int[][] { [0, 0, 1], [0, 1, 3], [0, 1, -1], [0, 1] })
        {
            var transcript = new GraphIsomorphismTranscript([new GraphIsomorphismRound(path, 0, response)]);

            Assert.False(GraphIsomorphismZeroKnowledge.Verify(path, path, transcript));
        }
    }
}
