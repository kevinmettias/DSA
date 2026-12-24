using System.Buffers.Binary;
using DSAExperimentation.Domain.Computing.Pseudorandom;

namespace DSAExperimentation.Domain.Mathematics.Category;

// Renaming the colours at random in each round is what hides the colouring: the two colours that the verifier sees
// are a random pair of different ones, whichever colouring the prover holds. The nonces come from a seeded
// generator so that runs repeat, which a real prover could not afford.
/// <summary>The honest prover: it commits to its colouring under fresh names and opens what it committed to.</summary>
public sealed class ColoringProver : IColoringProver
{
    private const int NonceWords = 2;

    private readonly int[] _coloring;
    private readonly int[] _shown;
    private readonly byte[][] _nonces;
    private SplitMix64 _random;

    /// <summary>Creates a prover from a colouring, which is not checked against any graph.</summary>
    /// <param name="coloring">One of the colours 0, 1 and 2 per vertex.</param>
    /// <param name="seed">The seed of the prover's own random choices.</param>
    public ColoringProver(IReadOnlyList<int> coloring, ulong seed)
    {
        ArgumentNullException.ThrowIfNull(coloring);

        if (coloring.Any(color => color is < 0 or >= ColoringInteractiveProof.ColorCount))
        {
            throw new ArgumentException("Colours must be 0, 1 or 2.", nameof(coloring));
        }

        _coloring = [.. coloring];
        _shown = new int[_coloring.Length];
        _nonces = new byte[_coloring.Length][];
        _random = new SplitMix64(seed);
    }

    /// <inheritdoc/>
    public IReadOnlyList<byte[]> Commit()
    {
        int[] names = [0, 1, 2];

        for (var index = names.Length - 1; index > 0; index--)
        {
            var swap = (int)(_random.Next() % (ulong)(index + 1));
            (names[index], names[swap]) = (names[swap], names[index]);
        }

        var commitments = new byte[_coloring.Length][];

        for (var vertex = 0; vertex < _coloring.Length; vertex++)
        {
            var nonce = new byte[NonceWords * sizeof(ulong)];

            for (var word = 0; word < NonceWords; word++)
            {
                BinaryPrimitives.WriteUInt64LittleEndian(nonce.AsSpan(word * sizeof(ulong)), _random.Next());
            }

            _nonces[vertex] = nonce;
            _shown[vertex] = names[_coloring[vertex]];
            commitments[vertex] = ColoringInteractiveProof.Commitment(_shown[vertex], nonce);
        }

        return commitments;
    }

    /// <inheritdoc/>
    public (int Color, byte[] Nonce) Open(int vertex) => (_shown[vertex], _nonces[vertex]);
}
