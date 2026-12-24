using DSAExperimentation.Domain.Computing.Pseudorandom;

namespace DSAExperimentation.Domain.Mathematics.Category;

/// <summary>One round of the finite graph-isomorphism zero-knowledge protocol.</summary>
/// <param name="ChallengeGraph">The prover's committed permuted graph.</param>
/// <param name="Challenge">The verifier challenge bit (0: isomorphism from first graph, 1: to second).</param>
/// <param name="Response">The revealed permutation.</param>
public sealed record GraphIsomorphismRound(bool[][] ChallengeGraph, int Challenge, int[] Response);

/// <summary>A transcript of graph-isomorphism zero-knowledge rounds.</summary>
/// <param name="Rounds">The protocol rounds.</param>
public sealed record GraphIsomorphismTranscript(IReadOnlyList<GraphIsomorphismRound> Rounds);

/// <summary>Graph-isomorphism zero-knowledge proof and simulator over finite graphs.</summary>
public static class GraphIsomorphismZeroKnowledge
{
    /// <summary>Applies a vertex permutation to a graph adjacency matrix.</summary>
    /// <param name="graph">The square adjacency matrix.</param>
    /// <param name="permutation">The vertex permutation.</param>
    /// <returns>The permuted graph.</returns>
    public static bool[][] Permute(bool[][] graph, int[] permutation)
    {
        ValidateGraph(graph);
        ValidatePermutation(permutation, graph.Length);
        var size = graph.Length;
        var result = new bool[size][];
        for (var row = 0; row < size; row++)
        {
            result[row] = new bool[size];
        }

        for (var first = 0; first < size; first++)
        {
            for (var second = 0; second < size; second++)
            {
                result[permutation[first]][permutation[second]] = graph[first][second];
            }
        }

        return result;
    }

    /// <summary>Checks whether a permutation is a graph isomorphism from first to second.</summary>
    /// <param name="first">The source graph.</param>
    /// <param name="second">The target graph.</param>
    /// <param name="permutation">The candidate permutation.</param>
    /// <returns>True when every adjacency entry is preserved.</returns>
    public static bool IsIsomorphism(bool[][] first, bool[][] second, int[] permutation)
    {
        ValidateGraph(first);
        ValidateGraph(second);
        ValidatePermutation(permutation, first.Length);
        if (first.Length != second.Length)
        {
            return false;
        }

        for (var row = 0; row < first.Length; row++)
        {
            for (var column = 0; column < second.Length; column++)
            {
                if (first[row][column] != second[permutation[row]][permutation[column]])
                {
                    return false;
                }
            }
        }

        return true;
    }

    /// <summary>Runs the interactive protocol with the witness isomorphism.</summary>
    /// <param name="first">The first graph.</param>
    /// <param name="second">The second graph.</param>
    /// <param name="isomorphism">The witness permutation first → second.</param>
    /// <param name="rounds">The number of rounds, positive.</param>
    /// <param name="seed">The deterministic generator seed.</param>
    /// <returns>The transcript.</returns>
    public static GraphIsomorphismTranscript Prove(
        bool[][] first,
        bool[][] second,
        int[] isomorphism,
        int rounds,
        ulong seed = 1)
    {
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(rounds);
        if (!IsIsomorphism(first, second, isomorphism))
        {
            throw new ArgumentException("The supplied permutation is not an isomorphism.", nameof(isomorphism));
        }

        var generator = new SplitMix64(seed);
        var transcript = new List<GraphIsomorphismRound>();
        for (var round = 0; round < rounds; round++)
        {
            var sigma = RandomPermutation(first.Length, ref generator);
            var challengeGraph = Permute(first, sigma);
            var challenge = (int)(generator.Next() % 2);
            int[] response;
            if (challenge == 0)
            {
                response = sigma;
            }
            else
            {
                var inverse = Inverse(sigma);
                response = new int[first.Length];
                for (var vertex = 0; vertex < first.Length; vertex++)
                {
                    response[vertex] = isomorphism[inverse[vertex]];
                }
            }

            transcript.Add(new GraphIsomorphismRound(challengeGraph, challenge, response));
        }

        return new GraphIsomorphismTranscript(transcript);
    }

    /// <summary>Verifies every round of a graph-isomorphism transcript.</summary>
    /// <param name="first">The first graph.</param>
    /// <param name="second">The second graph.</param>
    /// <param name="transcript">The transcript, as the prover sent it.</param>
    /// <returns>True when all rounds verify; an answer of the wrong shape fails its round.</returns>
    public static bool Verify(bool[][] first, bool[][] second, GraphIsomorphismTranscript transcript)
    {
        ArgumentNullException.ThrowIfNull(transcript);
        if (transcript.Rounds.Count == 0)
        {
            return false;
        }

        foreach (var round in transcript.Rounds)
        {
            if (round.Challenge is not (0 or 1)
                || !IsGraph(round.ChallengeGraph)
                || !IsPermutation(round.Response, round.ChallengeGraph.Length)
                || round.ChallengeGraph.Length != first.Length)
            {
                return false;
            }

            if (round.Challenge == 0)
            {
                if (!IsIsomorphism(first, round.ChallengeGraph, round.Response))
                {
                    return false;
                }
            }
            else if (!IsIsomorphism(round.ChallengeGraph, second, round.Response))
            {
                return false;
            }
        }

        return true;
    }

    /// <summary>Simulates accepting transcripts using only the public graphs.</summary>
    /// <param name="first">The first graph.</param>
    /// <param name="second">The second graph.</param>
    /// <param name="challenges">Optional forced challenge bits; otherwise chosen randomly.</param>
    /// <param name="rounds">The number of rounds, positive.</param>
    /// <param name="seed">The deterministic generator seed.</param>
    /// <returns>A transcript that verifies without a witness.</returns>
    public static GraphIsomorphismTranscript Simulate(
        bool[][] first,
        bool[][] second,
        IReadOnlyList<int>? challenges,
        int rounds,
        ulong seed = 1)
    {
        ValidateGraph(first);
        ValidateGraph(second);
        if (first.Length != second.Length)
        {
            throw new ArgumentException("Simulation needs graphs of equal size.");
        }

        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(rounds);
        if (challenges is not null && challenges.Count != rounds)
        {
            throw new ArgumentException("Forced challenge count must match rounds.", nameof(challenges));
        }

        var generator = new SplitMix64(seed);
        var transcript = new List<GraphIsomorphismRound>();
        for (var round = 0; round < rounds; round++)
        {
            var challenge = challenges?[round] ?? (int)(generator.Next() % 2);
            if (challenge is not (0 or 1))
            {
                throw new ArgumentOutOfRangeException(nameof(challenges));
            }

            if (challenge == 0)
            {
                var sigma = RandomPermutation(first.Length, ref generator);
                transcript.Add(new GraphIsomorphismRound(Permute(first, sigma), 0, sigma));
            }
            else
            {
                var tau = RandomPermutation(second.Length, ref generator);
                var challengeGraph = Permute(second, tau);
                transcript.Add(new GraphIsomorphismRound(challengeGraph, 1, Inverse(tau)));
            }
        }

        return new GraphIsomorphismTranscript(transcript);
    }

    private static int[] RandomPermutation(int size, ref SplitMix64 generator)
    {
        var permutation = Enumerable.Range(0, size).ToArray();
        for (var index = size - 1; index > 0; index--)
        {
            var swap = (int)(generator.Next() % (ulong)(index + 1));
            (permutation[index], permutation[swap]) = (permutation[swap], permutation[index]);
        }

        return permutation;
    }

    private static int[] Inverse(int[] permutation)
    {
        var inverse = new int[permutation.Length];
        for (var index = 0; index < permutation.Length; index++)
        {
            inverse[permutation[index]] = index;
        }

        return inverse;
    }

    private static void ValidateGraph(bool[][] graph)
    {
        ArgumentNullException.ThrowIfNull(graph);
        if (!IsGraph(graph))
        {
            throw new ArgumentException("Graph must be a nonempty square adjacency matrix.", nameof(graph));
        }
    }

    private static void ValidatePermutation(int[] permutation, int size)
    {
        ArgumentNullException.ThrowIfNull(permutation);
        if (!IsPermutation(permutation, size))
        {
            throw new ArgumentException("Permutation has the wrong shape.", nameof(permutation));
        }
    }

    private static bool IsGraph(bool[][]? graph) =>
        graph is { Length: > 0 } && graph.All(row => row is not null && row.Length == graph.Length);

    private static bool IsPermutation(int[]? permutation, int size) =>
        permutation is not null
        && permutation.Length == size
        && permutation.Distinct().Count() == size
        && permutation.All(value => value >= 0 && value < size);
}
