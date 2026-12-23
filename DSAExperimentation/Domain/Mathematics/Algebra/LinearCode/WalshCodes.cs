namespace DSAExperimentation.Domain.Mathematics.Algebra.LinearCode;

/// <summary>Sylvester Hadamard/Walsh codes and CDMA spreading and correlation.</summary>
public static class WalshCodes
{
    /// <summary>Builds a Sylvester Hadamard matrix of a power-of-two order.</summary>
    /// <param name="order">The power-of-two order.</param>
    /// <returns>The order-by-order matrix with rows as Walsh codes.</returns>
    public static int[][] Hadamard(int order)
    {
        if (order <= 0 || (order & (order - 1)) != 0)
        {
            throw new ArgumentException("The Hadamard order must be a positive power of two.", nameof(order));
        }

        var matrix = new int[][] { [1] };
        while (matrix.Length < order)
        {
            var size = matrix.Length;
            var next = new int[size * 2][];
            for (var row = 0; row < size; row++)
            {
                next[row] = [.. matrix[row], .. matrix[row]];
                next[row + size] = [.. matrix[row], .. matrix[row].Select(value => -value)];
            }

            matrix = next;
        }

        return matrix;
    }

    /// <summary>Tests pairwise orthogonality of Walsh rows.</summary>
    /// <param name="matrix">The Hadamard matrix.</param>
    /// <returns>True when distinct rows have zero inner product.</returns>
    public static bool IsOrthogonal(int[][] matrix)
    {
        ArgumentNullException.ThrowIfNull(matrix);
        if (matrix.Length == 0)
        {
            return false;
        }

        var width = matrix[0].Length;
        for (var first = 0; first < matrix.Length; first++)
        {
            if (matrix[first].Length != width)
            {
                return false;
            }

            for (var second = first + 1; second < matrix.Length; second++)
            {
                var dot = 0;
                for (var column = 0; column < width; column++)
                {
                    dot += matrix[first][column] * matrix[second][column];
                }

                if (dot != 0)
                {
                    return false;
                }
            }
        }

        return true;
    }

    /// <summary>Spreads a bit sequence for one user using a Walsh code.</summary>
    /// <param name="code">The user's Walsh row of chips.</param>
    /// <param name="bits">Bits in 0 or 1; bit 0 maps to positive chips.</param>
    /// <returns>The concatenated chip sequence.</returns>
    public static int[] Spread(IReadOnlyList<int> code, IReadOnlyList<int> bits)
    {
        ArgumentNullException.ThrowIfNull(code);
        ArgumentNullException.ThrowIfNull(bits);
        if (code.Count == 0 || bits.Count == 0)
        {
            throw new ArgumentException("Code and bits must be nonempty.");
        }

        if (bits.Any(bit => bit is not (0 or 1)))
        {
            throw new ArgumentException("Bits must be 0 or 1.", nameof(bits));
        }

        var chips = new int[code.Count * bits.Count];
        for (var bitIndex = 0; bitIndex < bits.Count; bitIndex++)
        {
            var sign = bits[bitIndex] == 0 ? 1 : -1;
            for (var chip = 0; chip < code.Count; chip++)
            {
                chips[(bitIndex * code.Count) + chip] = sign * code[chip];
            }
        }

        return chips;
    }

    /// <summary>Despreads one user's chip stream by block correlation.</summary>
    /// <param name="code">The user's Walsh code.</param>
    /// <param name="chips">The received chip stream.</param>
    /// <returns>The decoded bits.</returns>
    public static int[] Despread(IReadOnlyList<int> code, IReadOnlyList<int> chips)
    {
        ArgumentNullException.ThrowIfNull(code);
        ArgumentNullException.ThrowIfNull(chips);
        if (code.Count == 0 || chips.Count == 0 || chips.Count % code.Count != 0)
        {
            throw new ArgumentException("Chip count must be a positive multiple of the code length.");
        }

        var bitCount = chips.Count / code.Count;
        var bits = new int[bitCount];
        for (var bitIndex = 0; bitIndex < bitCount; bitIndex++)
        {
            var correlation = 0;
            for (var chip = 0; chip < code.Count; chip++)
            {
                correlation += code[chip] * chips[(bitIndex * code.Count) + chip];
            }

            bits[bitIndex] = correlation >= 0 ? 0 : 1;
        }

        return bits;
    }
}
