using DSAExperimentation.Transitions.Protocols;

namespace DSAExperimentation.Tests.Transitions.Protocols;

// Circuit/quantum complexity class containments and the interactive colouring proof.
public sealed class InteractiveProofsTests
{
    [Fact]
    public void ComplexityHierarchies_OrderTheirClasses()
    {
        Assert.True(CircuitComplexity.IsContainedIn(CircuitClass.Ac0, CircuitClass.Nc1));
        Assert.True(CircuitComplexity.IsContainedIn(CircuitClass.Nc, CircuitClass.Ac));

        // AC^i is inside NC^(i+1), so the unions over i are one class.
        Assert.True(CircuitComplexity.IsContainedIn(CircuitClass.Ac, CircuitClass.Nc));
        Assert.False(CircuitComplexity.IsContainedIn(CircuitClass.Ac, CircuitClass.Nc1));
        Assert.True(CircuitComplexity.IsContainedIn(CircuitClass.Ac, CircuitClass.PolynomialSize));
        Assert.False(CircuitComplexity.IsContainedIn(CircuitClass.PolynomialSize, CircuitClass.Nc));

        Assert.True(QuantumComplexity.IsContainedIn(QuantumComplexityClass.Bpp, QuantumComplexityClass.Bqp));
        Assert.True(QuantumComplexity.IsContainedIn(QuantumComplexityClass.Bqp, QuantumComplexityClass.Qma));
        Assert.True(QuantumComplexity.IsContainedIn(QuantumComplexityClass.Qma, QuantumComplexityClass.Pspace));
        Assert.False(QuantumComplexity.IsContainedIn(QuantumComplexityClass.Bqp, QuantumComplexityClass.Bpp));
    }

    [Fact]
    public void ColoringInteractiveProof_AcceptsValidAndRejectsInvalidColoring()
    {
        (int First, int Second)[] triangle = [(0, 1), (1, 2), (2, 0)];
        int[] valid = [0, 1, 2];
        int[] invalid = [0, 0, 0];

        Assert.True(ColoringInteractiveProof.Run(valid, triangle, rounds: 12));
        Assert.False(ColoringInteractiveProof.Run(invalid, triangle, rounds: 12));
        Assert.Equal(1, QuantumQueryComplexity.GroverIterations(4));
        Assert.Equal(3, QuantumQueryComplexity.GroverIterations(16));
        Assert.Equal(7, QuantumQueryComplexity.GroverIterations(100));
    }

    // Four mutually adjacent vertices need four colours. Three colours leave one bad edge in six, so a round passes
    // with chance 5/6 and twenty rounds almost never do.
    [Fact]
    public void GraphWithoutAColoring_PassesARoundOnlyAsOftenAsItsBadEdgeIsMissed()
    {
        (int, int)[] complete = [(0, 1), (0, 2), (0, 3), (1, 2), (1, 3), (2, 3)];
        const int Trials = 6000;

        Assert.InRange(Accepted(rounds: 1), 0.81, 0.857);
        Assert.InRange(Accepted(rounds: 20), 0.015, 0.04);

        double Accepted(int rounds) => Enumerable.Range(0, Trials)
            .Count(seed => ColoringInteractiveProof.Run([0, 1, 2, 0], complete, rounds, (ulong)seed)) / (double)Trials;
    }

    // It colours everything the same, and names a different colour for the second vertex when asked to open it.
    [Fact]
    public void ProverThatChangesAColorAfterCommitting_IsCaught()
    {
        Assert.False(ColoringInteractiveProof.Run(new LyingProver(3), [(0, 1), (1, 2), (0, 2)], rounds: 1));
        Assert.Equal(
            3 * 256,
            (from color in Enumerable.Range(0, 3)
             from nonce in Enumerable.Range(0, 256)
             select Convert.ToHexString(ColoringInteractiveProof.Commitment(color, [(byte)nonce]))).Distinct().Count());
    }

    // What the verifier sees is a uniformly random pair of different colours, for either of two colourings.
    [Fact]
    public void OpenedColors_DoNotDependOnTheColoring()
    {
        foreach (var coloring in new int[][] { [0, 1, 2], [2, 0, 0] })
        {
            var prover = new ColoringProver(coloring, [(0, 1), (1, 2)], seed: 7);
            var seen = new int[3, 3];

            for (var round = 0; round < 6000; round++)
            {
                var (first, second) = prover.Commit().Open((0, 1));
                seen[first.Color, second.Color]++;
            }

            for (var one = 0; one < 3; one++)
            {
                for (var other = 0; other < 3; other++)
                {
                    Assert.InRange(seen[one, other], one == other ? 0 : 850, one == other ? 0 : 1150);
                }
            }
        }
    }

    // A second edge, or two vertices that are not joined, would show something of the colouring itself.
    [Fact]
    public void ProverThatHasCommitted_AnswersForOneEdgeOnly()
    {
        var prover = new ColoringProver([0, 1, 0], [(0, 1), (1, 2)], seed: 7);
        var committed = prover.Commit();

        Assert.Throws<ArgumentException>(() => committed.Open((0, 2)));
        var (second, first) = committed.Open((1, 0));
        Assert.NotEqual(first.Color, second.Color);
        Assert.Throws<InvalidOperationException>(() => committed.Open((1, 2)));
        Assert.Throws<InvalidOperationException>(() => committed.Open((0, 1)));
        prover.Commit().Open((1, 2));
    }

    private sealed class LyingProver(int vertexCount) : IColoringProver, ICommittedColoring
    {
        private static readonly byte[] Nonce = [1, 2, 3];

        public IReadOnlyList<byte[]> Commitments =>
            [.. Enumerable.Range(0, vertexCount).Select(_ => ColoringInteractiveProof.Commitment(0, Nonce))];

        public ICommittedColoring Commit() => this;

        public (ColorOpening First, ColorOpening Second) Open((int First, int Second) edge) =>
            (new ColorOpening(edge.First, Nonce), new ColorOpening(edge.Second, Nonce));
    }
}
