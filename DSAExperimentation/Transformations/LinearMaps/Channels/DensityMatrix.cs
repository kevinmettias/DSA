using DSAExperimentation.Transformations.LinearMaps.Spectra;
using DSAExperimentation.Values.Numbers.ComplexNumbers;

namespace DSAExperimentation.Transformations.LinearMaps.Channels;

/// <summary>States of finite quantum systems as density matrices, their parts, and how far two of them are apart.</summary>
public static class DensityMatrix
{
    /// <summary>Builds the rank-one density matrix |ψ⟩⟨ψ|.</summary>
    /// <param name="pureState">The state vector.</param>
    /// <returns>The density matrix.</returns>
    public static Complex[][] FromPure(IReadOnlyList<Complex> pureState)
    {
        ArgumentNullException.ThrowIfNull(pureState);

        return pureState.Count == 0
            ? throw new ArgumentException("A state vector must be nonempty.", nameof(pureState))
            : [.. pureState.Select(row => pureState.Select(column => row * Complex.Conjugate(column)).ToArray())];
    }

    // An index of the whole is one index into each part, written like a number with a digit for each part. Two entries belong to the
    // same entry of what is kept when they differ in no digit of the traced.
    /// <summary>Forgets some parts of a composite system.</summary>
    /// <param name="density">The density matrix of the whole.</param>
    /// <param name="sizes">The number of levels of each part, the part whose index changes slowest first.</param>
    /// <param name="kept">Which parts to keep, in ascending order.</param>
    /// <returns>The density matrix of the kept parts, in the same order.</returns>
    /// <exception cref="ArgumentException">The sizes do not multiply to the size of the matrix, or a kept part is not there or out of order.</exception>
    public static Complex[][] PartialTrace(Complex[][] density, IReadOnlyList<int> sizes, IReadOnlyList<int> kept)
    {
        RequireSquare(density);
        ArgumentNullException.ThrowIfNull(sizes);
        ArgumentNullException.ThrowIfNull(kept);

        if (sizes.Any(size => size < 1) || sizes.Aggregate(1L, (product, size) => product * size) != density.Length)
        {
            throw new ArgumentException("The sizes of the parts must multiply to the size of the whole.", nameof(sizes));
        }

        if (kept.Where((part, index) => part < 0 || part >= sizes.Count || (index > 0 && part <= kept[index - 1])).Any())
        {
            throw new ArgumentException("The kept parts must be parts of the whole, in ascending order.", nameof(kept));
        }

        var places = Enumerable.Range(0, density.Length).Select(PlaceOf).ToArray();
        var size = kept.Aggregate(1, (product, part) => product * sizes[part]);
        Complex[][] reduced = [.. Enumerable.Range(0, size).Select(_ => new Complex[size])];

        for (var row = 0; row < density.Length; row++)
        {
            for (var column = 0; column < density.Length; column++)
            {
                if (places[row].Traced == places[column].Traced)
                {
                    reduced[places[row].Kept][places[column].Kept] += density[row][column];
                }
            }
        }

        return reduced;

        (int Kept, int Traced) PlaceOf(int index)
        {
            var (inKept, inRest, keptScale, restScale) = (0, 0, 1, 1);

            for (var part = sizes.Count - 1; part >= 0; part--)
            {
                var digit = index % sizes[part];
                index /= sizes[part];

                if (kept.Contains(part))
                {
                    inKept += digit * keptScale;
                    keptScale *= sizes[part];
                }
                else
                {
                    inRest += digit * restScale;
                    restScale *= sizes[part];
                }
            }

            return (inKept, inRest);
        }
    }

    /// <summary>The purity Tr(ρ²) of a density matrix.</summary>
    /// <param name="density">The density matrix.</param>
    /// <returns>The purity, one for pure states and less than one for mixed states.</returns>
    public static double Purity(Complex[][] density)
    {
        RequireSquare(density);

        return density.Select((row, first) => row.Select((entry, second) => (entry * density[second][first]).Real).Sum()).Sum();
    }

    /// <summary>
    /// The trace distance ½‖ρ − σ‖₁ of two states of the same system: the most by which any measurement can tell them apart.
    /// </summary>
    /// <param name="first">The first density matrix.</param>
    /// <param name="second">The second density matrix.</param>
    /// <returns>The trace distance in [0, 1].</returns>
    /// <exception cref="ArgumentException">The sizes differ, or a matrix is not Hermitian.</exception>
    public static double TraceDistance(Complex[][] first, Complex[][] second)
    {
        RequireSquare(first);
        RequireSquare(second);

        if (first.Length != second.Length)
        {
            throw new ArgumentException("The states must be of the same system.", nameof(second));
        }

        return HermitianSpectrum.Of([.. first.Zip(second, (left, right) => left.Zip(right, (one, other) => one - other).ToArray())])
            .Sum(Math.Abs) / 2;
    }

    /// <summary>The squared overlap |⟨a|b⟩|² of two normalized pure states.</summary>
    /// <param name="first">The first pure state.</param>
    /// <param name="second">The second pure state.</param>
    /// <returns>The pure-state fidelity.</returns>
    public static double PureFidelity(IReadOnlyList<Complex> first, IReadOnlyList<Complex> second)
    {
        ArgumentNullException.ThrowIfNull(first);
        ArgumentNullException.ThrowIfNull(second);

        return first.Count == 0 || first.Count != second.Count
            ? throw new ArgumentException("Pure states must be nonempty and equally sized.")
            : first.Zip(second, (left, right) => Complex.Conjugate(left) * right).Aggregate(Complex.Zero, (sum, part) => sum + part).SquaredMagnitude;
    }

    internal static void RequireSquare(Complex[][] matrix)
    {
        ArgumentNullException.ThrowIfNull(matrix);

        if (matrix.Length == 0 || matrix.Any(row => row.Length != matrix.Length))
        {
            throw new ArgumentException("The matrix must be nonempty and square.", nameof(matrix));
        }
    }
}
