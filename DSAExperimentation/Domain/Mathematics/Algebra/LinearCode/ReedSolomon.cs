namespace DSAExperimentation.Domain.Mathematics.Algebra.LinearCode;

/// <summary>A small Reed-Solomon code over the prime field F_7, correcting one error.</summary>
public static class ReedSolomon
{
    private const int Modulus = 7;
    private const int DataLength = 4;
    private const int CodewordLength = 6;

    /// <summary>Encodes four message symbols as a six-symbol polynomial evaluation codeword.</summary>
    /// <param name="message">The four message symbols in 0..6.</param>
    /// <returns>The six-symbol codeword.</returns>
    public static int[] Encode(IReadOnlyList<int> message)
    {
        ArgumentNullException.ThrowIfNull(message);
        if (message.Count != DataLength)
        {
            throw new ArgumentException("The message needs four symbols.", nameof(message));
        }

        if (message.Any(symbol => symbol is < 0 or >= Modulus))
        {
            throw new ArgumentException("Symbols must be residues modulo 7.", nameof(message));
        }

        var codeword = new int[CodewordLength];
        for (var point = 0; point < CodewordLength; point++)
        {
            long value = 0;
            long power = 1;
            for (var index = 0; index < DataLength; index++)
            {
                value = (value + (message[index] * power)) % Modulus;
                power = (power * point) % Modulus;
            }

            codeword[point] = (int)((value + Modulus) % Modulus);
        }

        return codeword;
    }

    /// <summary>Decodes a six-symbol word to the unique message within Hamming distance one.</summary>
    /// <param name="received">The received symbols in 0..6.</param>
    /// <returns>The corrected message, or null when no codeword lies within distance one.</returns>
    public static int[]? Decode(IReadOnlyList<int> received)
    {
        ArgumentNullException.ThrowIfNull(received);
        if (received.Count != CodewordLength || received.Any(symbol => symbol is < 0 or >= Modulus))
        {
            throw new ArgumentException("Received symbols must be six residues modulo 7.", nameof(received));
        }

        int[]? best = null;
        var bestDistance = int.MaxValue;
        var candidate = new int[DataLength];

        for (var encoded = 0; encoded < 2401; encoded++)
        {
            var value = encoded;
            for (var index = 0; index < DataLength; index++)
            {
                candidate[index] = value % Modulus;
                value /= Modulus;
            }

            var codeword = Encode(candidate);
            var distance = 0;
            for (var index = 0; index < CodewordLength; index++)
            {
                if (codeword[index] != received[index])
                {
                    distance++;
                }
            }

            if (distance < bestDistance)
            {
                bestDistance = distance;
                best = (int[])candidate.Clone();
            }
        }

        return bestDistance <= 1 ? best : null;
    }
}
