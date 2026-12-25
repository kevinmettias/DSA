using DSAExperimentation.Transformations.LinearMaps;
using DSAExperimentation.Transformations.LinearMaps.Elimination;
using DSAExperimentation.Values.Numbers.ComplexNumbers;

namespace DSAExperimentation.Domain.Computing.Circuits;

// Nodal analysis has one equation for each node: the currents that leave it add up to 0. An ideal operational amplifier
// gives out whatever current keeps its two inputs at the same voltage and draws none through them. So the equation of its
// output node, whose current is unknown, is replaced by the equality of the inputs. The matrix stops being a Laplacian,
// and it is singular when no output can act on the inputs, which is an amplifier without feedback.
/// <summary>The voltages of a network of admittances and ideal operational amplifiers at one frequency.</summary>
public static class AmplifierNetwork
{
    /// <summary>Finds the voltage of every node.</summary>
    /// <param name="nodeCount">The number of nodes.</param>
    /// <param name="branches">The passive parts: 1/R, iωC or 1/(iωL) between two nodes.</param>
    /// <param name="held">The nodes held at a voltage from outside, the ground among them.</param>
    /// <param name="amplifiers">The input nodes and the output node of each amplifier.</param>
    /// <returns>The voltages.</returns>
    /// <exception cref="InvalidOperationException">The voltages are not determined.</exception>
    public static Complex[] Voltages(
        int nodeCount, IReadOnlyList<(int From, int To, Complex Admittance)> branches,
        IReadOnlyDictionary<int, Complex> held, IReadOnlyList<(int Plus, int Minus, int Output)> amplifiers)
    {
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(nodeCount);
        ArgumentNullException.ThrowIfNull(branches);
        ArgumentNullException.ThrowIfNull(held);
        ArgumentNullException.ThrowIfNull(amplifiers);
        var outputs = amplifiers.Select(amplifier => amplifier.Output).ToHashSet();
        if (outputs.Count != amplifiers.Count || outputs.Any(held.ContainsKey))
        {
            throw new ArgumentException("A node can be the output of one amplifier only, and is then not held.", nameof(amplifiers));
        }

        var matrix = new Complex[nodeCount, nodeCount];
        foreach (var (from, to, admittance) in branches)
        {
            AddCurrent(from, to, admittance);
            AddCurrent(to, from, admittance);
        }

        foreach (var node in held.Keys)
        {
            matrix[node, node] = Complex.One;
        }

        foreach (var (plus, minus, output) in amplifiers)
        {
            matrix[output, plus] += Complex.One;
            matrix[output, minus] -= Complex.One;
        }

        return Solve(matrix, [.. Enumerable.Range(0, nodeCount).Select(node => held.GetValueOrDefault(node, Complex.Zero))])
            ?? throw new InvalidOperationException("The voltages are not determined: a node or an amplifier hangs loose.");

        void AddCurrent(int node, int other, Complex admittance)
        {
            if (!held.ContainsKey(node) && !outputs.Contains(node))
            {
                matrix[node, node] += admittance;
                matrix[node, other] -= admittance;
            }
        }
    }

    // A complex number a + bi acts on pairs of reals as the matrix (a −b; b a), so n complex equations are 2n real ones.
    private static Complex[]? Solve(Complex[,] matrix, Complex[] right)
    {
        var size = right.Length;
        var solution = LinearSystem.Solve(
            RealMatrix.Tabulate(2 * size, 2 * size, (row, column) => (row < size, column < size) switch
            {
                (true, false) => -matrix[row, column - size].Imaginary,
                (false, true) => matrix[row - size, column].Imaginary,
                _ => matrix[row % size, column % size].Real,
            }),
            [.. right.Select(value => value.Real), .. right.Select(value => value.Imaginary)]);

        return solution is null
            ? null
            : [.. Enumerable.Range(0, size).Select(node => new Complex(solution[node], solution[node + size]))];
    }
}
