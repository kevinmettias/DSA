using DSAExperimentation.Domain.Mathematics.Algebra.Rings;

namespace DSAExperimentation.Domain.Computing.Circuits;

/// <summary>Nodal analysis of a resistive network as solving its grounded weighted graph Laplacian.</summary>
public static class NodalAnalysis
{
    /// <summary>Builds the reduced weighted Laplacian with the ground node eliminated.</summary>
    /// <param name="vertexCount">The number of circuit nodes.</param>
    /// <param name="edges">The conductance edges (from, to, conductance).</param>
    /// <param name="ground">The ground node index.</param>
    /// <returns>The reduced Laplacian over the non-ground nodes.</returns>
    public static double[][] ReducedLaplacian(
        int vertexCount, IReadOnlyList<(int From, int To, double Conductance)> edges, int ground)
    {
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(vertexCount);
        ArgumentNullException.ThrowIfNull(edges);
        ArgumentOutOfRangeException.ThrowIfNegative(ground);
        ArgumentOutOfRangeException.ThrowIfGreaterThanOrEqual(ground, vertexCount);
        var size = vertexCount - 1;
        var matrix = new double[size][];

        for (var row = 0; row < size; row++)
        {
            matrix[row] = new double[size];
        }

        foreach (var (from, to, conductance) in edges)
        {
            if (from == ground && to == ground)
            {
                continue;
            }

            if (from != ground)
            {
                matrix[ToReduced(from, ground)][ToReduced(from, ground)] += conductance;
            }

            if (to != ground)
            {
                matrix[ToReduced(to, ground)][ToReduced(to, ground)] += conductance;
            }

            if (from != ground && to != ground)
            {
                matrix[ToReduced(from, ground)][ToReduced(to, ground)] -= conductance;
                matrix[ToReduced(to, ground)][ToReduced(from, ground)] -= conductance;
            }
        }

        return matrix;
    }

    /// <summary>Solves node voltages from current injections and a grounded network.</summary>
    /// <param name="vertexCount">The number of circuit nodes.</param>
    /// <param name="edges">The conductance edges.</param>
    /// <param name="injections">Injected current at each node.</param>
    /// <param name="ground">The ground node index.</param>
    /// <returns>All node voltages, ground at zero.</returns>
    public static double[] SolveVoltages(
        int vertexCount,
        IReadOnlyList<(int From, int To, double Conductance)> edges,
        double[] injections,
        int ground)
    {
        ArgumentNullException.ThrowIfNull(injections);
        var laplacian = ReducedLaplacian(vertexCount, edges, ground);
        var currents = new double[vertexCount - 1];

        for (var node = 0; node < vertexCount; node++)
        {
            if (node != ground)
            {
                currents[ToReduced(node, ground)] = injections[node];
            }
        }

        var reducedVoltages = SolveLinear(laplacian, currents);
        var voltages = new double[vertexCount];

        for (var node = 0; node < vertexCount; node++)
        {
            voltages[node] = node == ground ? 0.0 : reducedVoltages[ToReduced(node, ground)];
        }

        return voltages;
    }

    private static int ToReduced(int node, int ground) => node < ground ? node : node - 1;

    private static double[] SolveLinear(double[][] matrix, double[] rhs)
    {
        var size = rhs.Length;
        var work = new double[size][];

        for (var row = 0; row < size; row++)
        {
            work[row] = new double[size + 1];
            Array.Copy(matrix[row], work[row], size);
            work[row][size] = rhs[row];
        }

        for (var column = 0; column < size; column++)
        {
            var pivot = column;
            for (var row = column + 1; row < size; row++)
            {
                if (Math.Abs(work[row][column]) > Math.Abs(work[pivot][column]))
                {
                    pivot = row;
                }
            }

            if (Math.Abs(work[pivot][column]) < 1e-12)
            {
                throw new InvalidOperationException("The nodal Laplacian is singular.");
            }

            (work[column], work[pivot]) = (work[pivot], work[column]);
            var divisor = work[column][column];

            for (var value = column; value <= size; value++)
            {
                work[column][value] /= divisor;
            }

            for (var row = 0; row < size; row++)
            {
                if (row == column)
                {
                    continue;
                }

                var factor = work[row][column];
                for (var value = column; value <= size; value++)
                {
                    work[row][value] -= factor * work[column][value];
                }
            }
        }

        return [.. Enumerable.Range(0, size).Select(row => work[row][size])];
    }
}

/// <summary>The Möbius transformation action of PSL(2, C) on the complex plane.</summary>
public static class MobiusTransform
{
    /// <summary>Applies z ↦ (a z + b) / (c z + d).</summary>
    /// <param name="z">The point.</param>
    /// <param name="a">The top-left coefficient.</param>
    /// <param name="b">The top-right coefficient.</param>
    /// <param name="c">The bottom-left coefficient.</param>
    /// <param name="d">The bottom-right coefficient.</param>
    /// <returns>The transformed point.</returns>
    public static Complex Apply(Complex z, Complex a, Complex b, Complex c, Complex d) =>
        ((a * z) + b) / ((c * z) + d);
}

/// <summary>Two-port transfer/scattering matrix cascading as complex matrix multiplication.</summary>
public static class TransferMatrixCascade
{
    /// <summary>Multiplies two two-by-two complex matrices, the cascade order left after right.</summary>
    /// <param name="first">The second network matrix.</param>
    /// <param name="second">The first network matrix.</param>
    /// <returns>The cascaded matrix.</returns>
    public static Complex[][] Multiply(Complex[][] first, Complex[][] second)
    {
        ArgumentNullException.ThrowIfNull(first);
        ArgumentNullException.ThrowIfNull(second);
        var result = new Complex[2][];
        for (var row = 0; row < 2; row++)
        {
            result[row] = new Complex[2];
            for (var column = 0; column < 2; column++)
            {
                result[row][column] = (first[row][0] * second[0][column])
                    + (first[row][1] * second[1][column]);
            }
        }

        return result;
    }
}

/// <summary>Fortescue symmetrical components as a three-point transform over C.</summary>
public static class SymmetricalComponents
{
    /// <summary>
    /// Transforms three phase values into zero-, positive- and negative-sequence components.
    /// </summary>
    /// <param name="phase">The three phase values a, b and c.</param>
    /// <returns>The components [zero, positive, negative].</returns>
    public static Complex[] Transform(IReadOnlyList<Complex> phase)
    {
        ArgumentNullException.ThrowIfNull(phase);
        if (phase.Count != 3)
        {
            throw new ArgumentException("Symmetrical components need exactly three phases.", nameof(phase));
        }

        var a = new Complex(-0.5, Math.Sqrt(3.0) / 2.0);
        var aSquared = a * a;
        var zero = (phase[0] + phase[1] + phase[2]) / 3.0;
        var positive = (phase[0] + (a * phase[1]) + (aSquared * phase[2])) / 3.0;
        var negative = (phase[0] + (aSquared * phase[1]) + (a * phase[2])) / 3.0;
        return [zero, positive, negative];
    }
}
