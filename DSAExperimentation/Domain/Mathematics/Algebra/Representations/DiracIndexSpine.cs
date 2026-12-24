using DSAExperimentation.Domain.Mathematics.Algebra.Homology;

namespace DSAExperimentation.Domain.Mathematics.Algebra.Representations;

// The Hodge-Dirac operator D = d + d* on the functions of the faces of a complex. Its square is the Laplacian, which
// keeps the degree of a form, and the forms that it sends to zero are the harmonic ones. There is one independent
// harmonic form per hole of each dimension, so the index, even harmonic forms less odd ones, is a topological number.
/// <summary>The Hodge-Dirac operator of a finite simplicial complex, its harmonic forms and its index.</summary>
public static class DiracIndexSpine
{
    /// <summary>Builds the matrix of D = d + d*, with a row and a column per face.</summary>
    /// <param name="complex">The simplicial complex.</param>
    /// <returns>The symmetric matrix, in the order of the complex's faces.</returns>
    public static double[][] DiracMatrix(ISimplicialComplex complex)
    {
        ArgumentNullException.ThrowIfNull(complex);
        var faces = complex.Faces;
        var indices = faces.Select((face, index) => (Key: Key(face), Index: index))
            .ToDictionary(entry => entry.Key, entry => entry.Index, StringComparer.Ordinal);
        double[][] matrix = [.. faces.Select(_ => new double[faces.Count])];

        for (var column = 0; column < faces.Count; column++)
        {
            for (var omitted = 0; omitted < faces[column].Length && faces[column].Length > 1; omitted++)
            {
                var row = indices[Key(faces[column].Where((_, position) => position != omitted))];
                matrix[row][column] = matrix[column][row] = omitted % 2 == 0 ? 1.0 : -1.0;
            }
        }

        return matrix;
    }

    /// <summary>Counts the independent harmonic forms of each degree: the kernel of D² on that degree.</summary>
    /// <param name="complex">The simplicial complex.</param>
    /// <returns>One dimension per degree, starting with the functions on vertices.</returns>
    public static int[] HarmonicDimensions(ISimplicialComplex complex)
    {
        var dirac = DiracMatrix(complex);
        return
        [
            .. complex.Faces.Select((face, index) => (Degree: face.Length - 1, Index: index))
                .GroupBy(entry => entry.Degree, entry => entry.Index)
                .OrderBy(degree => degree.Key)
                .Select(degree => degree.Count() - MatrixRank.Of(Laplacian(dirac, [.. degree]))),
        ];
    }

    /// <summary>The index of D from the even forms to the odd ones: harmonic forms of even degree less those of odd.</summary>
    /// <param name="complex">The simplicial complex.</param>
    /// <returns>The index.</returns>
    public static int Index(ISimplicialComplex complex) =>
        HarmonicDimensions(complex).Select((dimension, degree) => degree % 2 == 0 ? dimension : -dimension).Sum();

    // D is symmetric, so an entry of its square is the product of two of its rows.
    private static double[][] Laplacian(double[][] dirac, int[] faces) =>
    [
        .. faces.Select(row => faces.Select(column =>
            dirac[row].Zip(dirac[column], (left, right) => left * right).Sum()).ToArray()),
    ];

    private static string Key(IEnumerable<int> face) => string.Join(",", face);
}
