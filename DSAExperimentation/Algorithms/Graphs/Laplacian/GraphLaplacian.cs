using DSAExperimentation.DataStructures.Graphs;
using DSAExperimentation.Domain.Mathematics.Algebra.Representations;

namespace DSAExperimentation.Algorithms.Graphs.Laplacian;

// The graph Laplacian over any finite ISuccessors graph: degree minus adjacency, with each undirected
// edge counted once, its symmetric spectrum, and the
// explicit discrete heat step T' = T - dt L T whose repeated iteration drives T to the constant
// equilibrium with the same mean. These are the discrete shadows of harmonic analysis and the heat
// semigroup; continuous PDEs and general finite-element methods are outside this engine.
/// <summary>Graph Laplacian matrix, symmetric eigenvalue spectrum and discrete heat evolution.</summary>
public static class GraphLaplacian
{
    /// <summary>Builds the undirected Laplacian matrix of a finite successor graph.</summary>
    /// <typeparam name="TVertex">The vertex type.</typeparam>
    /// <typeparam name="TChildren">The children view.</typeparam>
    /// <typeparam name="TSuccessors">The successor witness.</typeparam>
    /// <param name="successors">The graph's successor witness.</param>
    /// <param name="vertices">The finite vertex set, fixing matrix indices.</param>
    /// <returns>The symmetric Laplacian matrix.</returns>
    public static double[][] Build<TVertex, TChildren, TSuccessors>(
        TSuccessors successors, IReadOnlyList<TVertex> vertices)
        where TVertex : notnull
        where TChildren : struct, IChildren<TVertex>
        where TSuccessors : struct, ISuccessors<TVertex, TChildren>
    {
        ArgumentNullException.ThrowIfNull(vertices);
        var index = new Dictionary<TVertex, int>(vertices.Count);
        var matrix = new double[vertices.Count][];

        for (var position = 0; position < vertices.Count; position++)
        {
            index[vertices[position]] = position;
            matrix[position] = new double[vertices.Count];
        }

        for (var from = 0; from < vertices.Count; from++)
        {
            var children = successors.Successors(vertices[from]);

            for (var slot = 0; slot < children.Count; slot++)
            {
                var to = index[children.Get(slot)];

                if (to <= from)
                {
                    continue;
                }

                matrix[from][from]++;
                matrix[to][to]++;
                matrix[from][to]--;
                matrix[to][from]--;
            }
        }

        return matrix;
    }

    /// <summary>Computes the real eigenvalues of a symmetric matrix, sorted ascending.</summary>
    /// <param name="matrix">The symmetric matrix with equal row and column counts.</param>
    /// <returns>The eigenvalues ascending.</returns>
    public static double[] Spectrum(double[][] matrix) => SymmetricSpectrum.Of(matrix);

    /// <summary>Advances temperatures by one explicit heat step T' = T - dt L T.</summary>
    /// <param name="laplacian">The graph Laplacian.</param>
    /// <param name="temperatures">The current temperature vector.</param>
    /// <param name="deltaTime">The positive time step.</param>
    /// <returns>The next temperature vector.</returns>
    public static double[] HeatStep(double[][] laplacian, double[] temperatures, double deltaTime)
    {
        ArgumentNullException.ThrowIfNull(laplacian);
        ArgumentNullException.ThrowIfNull(temperatures);
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(deltaTime);
        var next = new double[temperatures.Length];

        for (var row = 0; row < temperatures.Length; row++)
        {
            var flux = 0.0;

            for (var column = 0; column < temperatures.Length; column++)
            {
                flux += laplacian[row][column] * temperatures[column];
            }

            next[row] = temperatures[row] - deltaTime * flux;
        }

        return next;
    }
}
