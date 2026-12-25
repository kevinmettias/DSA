using System.Buffers.Binary;
using DSAExperimentation.Domain.Computing.Pseudorandom;

namespace DSAExperimentation.Transitions.Protocols;

// Renaming the colours at random in each round is what hides the colouring: the two colours that the verifier sees
// are a random pair of different ones, whichever colouring the prover holds. That is true of the ends of an edge and of
// one edge a round. Whether two vertices that are not joined have the same colour is a secret, so the prover knows the
// graph and refuses any other question. The nonces come from a seeded generator so that runs repeat, which a real prover
// could not afford.
/// <summary>The honest prover: it commits to its colouring under fresh names and opens one edge of what it committed to.</summary>
public sealed class ColoringProver : IColoringProver
{
    private const int NonceWords = 2;

    private readonly int[] _coloring;
    private readonly HashSet<(int First, int Second)> _edges;
    private SplitMix64 _random;

    /// <summary>Creates a prover from a colouring, which may colour the two ends of an edge alike.</summary>
    /// <param name="coloring">One of the colours 0, 1 and 2 per vertex.</param>
    /// <param name="edges">The edges of the graph, which are all it answers for.</param>
    /// <param name="seed">The seed of the prover's own random choices.</param>
    public ColoringProver(IReadOnlyList<int> coloring, IReadOnlyList<(int First, int Second)> edges, ulong seed)
    {
        ArgumentNullException.ThrowIfNull(coloring);
        ArgumentNullException.ThrowIfNull(edges);

        if (coloring.Any(color => color is < 0 or >= ColoringInteractiveProof.ColorCount))
        {
            throw new ArgumentException("Colours must be 0, 1 or 2.", nameof(coloring));
        }

        _coloring = [.. coloring];
        _edges = [.. edges, .. edges.Select(edge => (edge.Second, edge.First))];
        _random = new SplitMix64(seed);
    }

    /// <inheritdoc/>
    public ICommittedColoring Commit()
    {
        int[] names = [0, 1, 2];

        for (var index = names.Length - 1; index > 0; index--)
        {
            var swap = (int)(_random.Next() % (ulong)(index + 1));
            (names[index], names[swap]) = (names[swap], names[index]);
        }

        var openings = new ColorOpening[_coloring.Length];

        for (var vertex = 0; vertex < _coloring.Length; vertex++)
        {
            var nonce = new byte[NonceWords * sizeof(ulong)];

            for (var word = 0; word < NonceWords; word++)
            {
                BinaryPrimitives.WriteUInt64LittleEndian(nonce.AsSpan(word * sizeof(ulong)), _random.Next());
            }

            openings[vertex] = new ColorOpening(names[_coloring[vertex]], nonce);
        }

        return new Committed(openings, _edges);
    }

    private sealed class Committed(ColorOpening[] openings, HashSet<(int First, int Second)> edges) : ICommittedColoring
    {
        private const string OpenedMessage = "A round shows one edge: commit again to answer for another.";
        private const string NoEdgeMessage = "The prover answers for the edges of its graph only.";

        private bool _isOpened;

        public IReadOnlyList<byte[]> Commitments { get; } =
            [.. openings.Select(opening => ColoringInteractiveProof.Commitment(opening.Color, opening.Nonce))];

        public (ColorOpening First, ColorOpening Second) Open((int First, int Second) edge)
        {
            if (!edges.Contains(edge))
            {
                throw new ArgumentException(NoEdgeMessage, nameof(edge));
            }

            if (_isOpened)
            {
                throw new InvalidOperationException(OpenedMessage);
            }

            _isOpened = true;
            return (openings[edge.First], openings[edge.Second]);
        }
    }
}
