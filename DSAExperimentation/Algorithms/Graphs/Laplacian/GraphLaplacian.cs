using DSAExperimentation.Algorithms.Matrices.Spectra;
using DSAExperimentation.DataStructures.Graphs;
using DSAExperimentation.Domain.Mathematics.Algebra.Semirings;
using DSAExperimentation.Relations.Graphs;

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
    public static double[] Spectrum(double[][] matrix) => [.. SymmetricEigenbasis.Of(matrix).Values];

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

        // L T, one weighted step read backwards over the Laplacian as a relation from its rows to its
        // columns (WeightedStep, Program Y proof B). The flux is gathered in the answer's own array and
        // then turned into the next temperature in place, so the step costs no second vector.
        WeightedStep.BackOverEveryPair<PlusTimes<double>, double, JaggedWeights<double>>(
            new(laplacian, temperatures.Length), temperatures, next);

        for (var row = 0; row < next.Length; row++)
        {
            next[row] = temperatures[row] - (deltaTime * next[row]);
        }

        return next;
    }
}
