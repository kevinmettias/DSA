using DSAExperimentation.Operations.Semirings.Rings.Fields;
using DSAExperimentation.Transformations.LinearMaps;
using DSAExperimentation.Transformations.LinearMaps.Elimination;

namespace DSAExperimentation.Operations.Modules.LieAlgebras;

// A bracket is linear in each argument, so the brackets of the basis elements, written in the basis, say all there is to
// say about a Lie algebra of finite dimension. Its structure is then linear algebra: the map ad x takes y to [x, y], the
// Killing form is K(x, y) = trace(ad x · ad y), and over a field of characteristic 0 the algebra is semisimple, a sum of
// simple ones, exactly when no x but 0 has K(x, y) = 0 for all y (Cartan).
/// <summary>A Lie algebra given by its structure constants.</summary>
/// <typeparam name="TElement">The coefficients.</typeparam>
/// <typeparam name="TField">Their field.</typeparam>
/// <param name="constants">Entry [i][j][k] is the coefficient of basis element k in the bracket [i, j].</param>
public sealed class FiniteLieAlgebra<TElement, TField>(TElement[][][] constants)
    where TField : struct, IField<TElement>
{
    private static readonly EqualityComparer<TElement> Same = EqualityComparer<TElement>.Default;

    private readonly TElement[][][] _constants = Validated(constants);

    /// <summary>The number of basis elements.</summary>
    public int Dimension => _constants.Length;

    /// <summary>The algebra that some matrices span under the commutator.</summary>
    /// <param name="basis">Independent square matrices, each held row after row.</param>
    /// <param name="size">The number of rows of each.</param>
    /// <returns>The algebra in that basis.</returns>
    /// <exception cref="ArgumentException">The matrices are dependent, or a commutator of two is outside their span.</exception>
    public static FiniteLieAlgebra<TElement, TField> Spanned(IReadOnlyList<TElement[]> basis, int size)
    {
        ArgumentNullException.ThrowIfNull(basis);
        var count = basis.Count;
        TElement[][] brackets =
        [
            .. from left in basis from right in basis select MatrixLieAlgebra<TElement, TField>.Bracket(left, right, size),
        ];

        // One equation for each entry of a matrix, with all commutators as right sides at once.
        TElement[][] rows =
        [
            .. Enumerable.Range(0, size * size).Select(entry =>
                (TElement[])[.. basis.Select(matrix => matrix[entry]), .. brackets.Select(matrix => matrix[entry])]),
        ];
        var rank = FieldElimination<TElement, TField>.Reduce(rows, count).Length;

        if (rank < count || rows.Skip(rank).Any(row => row.Any(entry => !IsZero(entry))))
        {
            throw new ArgumentException("The matrices are not a basis of a space that is closed under the commutator.", nameof(basis));
        }

        return new([.. Enumerable.Range(0, count).Select(left => Enumerable.Range(0, count).Select(right =>
            Enumerable.Range(0, count).Select(k => rows[k][count + (left * count) + right]).ToArray()).ToArray())]);
    }

    /// <summary>The bracket of two elements.</summary>
    /// <param name="left">The coefficients of the first element.</param>
    /// <param name="right">The coefficients of the second element.</param>
    /// <returns>The coefficients of [left, right].</returns>
    public TElement[] Bracket(IReadOnlyList<TElement> left, IReadOnlyList<TElement> right)
    {
        ArgumentNullException.ThrowIfNull(left);
        ArgumentNullException.ThrowIfNull(right);
        var result = Enumerable.Repeat(TField.Identity, Dimension).ToArray();

        for (var first = 0; first < Dimension; first++)
        {
            for (var second = 0; second < Dimension; second++)
            {
                var factor = TField.Multiply(left[first], right[second]);

                for (var target = 0; target < Dimension && !IsZero(factor); target++)
                {
                    result[target] = TField.Combine(result[target], TField.Multiply(factor, _constants[first][second][target]));
                }
            }
        }

        return result;
    }

    /// <summary>Whether [x,x] = 0 and [x,[y,z]] + [y,[z,x]] + [z,[x,y]] = 0 for all elements.</summary>
    /// <returns>True when the table does define a Lie algebra.</returns>
    public bool SatisfiesLieLaws()
    {
        TElement[][] basis = [.. MatrixLieAlgebra<TElement, TField>.Identity(Dimension).Chunk(Math.Max(1, Dimension))];

        return basis.All(first => Bracket(first, first).All(IsZero)
            && basis.All(second => Sum(Bracket(first, second), Bracket(second, first)).All(IsZero)
                && basis.All(third => Sum(
                    Bracket(first, Bracket(second, third)),
                    Bracket(second, Bracket(third, first)),
                    Bracket(third, Bracket(first, second))).All(IsZero))));
    }

    /// <summary>The matrix of ad x, which takes y to [x, y].</summary>
    /// <param name="element">The coefficients of x.</param>
    /// <returns>The matrix, row after row; column j holds the coefficients of [x, j].</returns>
    public TElement[] Adjoint(IReadOnlyList<TElement> element)
    {
        TElement[][] basis = [.. MatrixLieAlgebra<TElement, TField>.Identity(Dimension).Chunk(Math.Max(1, Dimension))];
        return MatrixLieAlgebra<TElement, TField>.Transpose([.. basis.SelectMany(other => Bracket(element, other))], Dimension);
    }

    /// <summary>The Killing form of the basis elements.</summary>
    /// <returns>The symmetric matrix of trace(ad i · ad j).</returns>
    public TElement[][] KillingForm() =>
    [
        .. _constants.Select(left => _constants.Select(right =>
        {
            var trace = TField.Identity;

            for (var from = 0; from < Dimension; from++)
            {
                for (var to = 0; to < Dimension; to++)
                {
                    if (!IsZero(left[from][to]))
                    {
                        trace = TField.Combine(trace, TField.Multiply(left[from][to], right[to][from]));
                    }
                }
            }

            return trace;
        }).ToArray()),
    ];

    /// <summary>The elements whose bracket with every element is 0.</summary>
    /// <returns>A basis of the center.</returns>
    public IReadOnlyList<TElement[]> Center() => FieldElimination<TElement, TField>.NullSpace(
        [.. from other in Enumerable.Range(0, Dimension) from target in Enumerable.Range(0, Dimension) select _constants.Select(row => row[other][target]).ToArray()],
        Dimension);

    /// <summary>The dimensions of g, [g, g], [[g, g], [g, g]] and so on, until they stay the same.</summary>
    /// <returns>The strictly falling dimensions, which end at 0 exactly when the algebra is solvable.</returns>
    public IReadOnlyList<int> DerivedSeries() => Series((_, current) => current);

    /// <summary>The dimensions of g, [g, g], [g, [g, g]] and so on, until they stay the same.</summary>
    /// <returns>The strictly falling dimensions, which end at 0 exactly when the algebra is nilpotent.</returns>
    public IReadOnlyList<int> LowerCentralSeries() => Series((all, _) => all);

    private List<int> Series(Func<TElement[][], TElement[][], TElement[][]> partner)
    {
        TElement[][] all = [.. MatrixLieAlgebra<TElement, TField>.Identity(Dimension).Chunk(Math.Max(1, Dimension))];
        var current = all;
        var dimensions = new List<int> { Dimension };

        while (true)
        {
            TElement[][] next = [.. from left in partner(all, current) from right in current select Bracket(left, right)];
            var rank = FieldElimination<TElement, TField>.Reduce(next, Dimension).Length;

            if (rank == dimensions[^1])
            {
                return dimensions;
            }

            dimensions.Add(rank);
            current = next[..rank];
        }
    }

    private static TElement[] Sum(params TElement[][] terms) =>
        [.. terms[0].Select((_, index) => terms.Select(term => term[index]).Aggregate(TField.Combine))];

    private static bool IsZero(TElement value) => Same.Equals(value, TField.Identity);

    private static TElement[][][] Validated(TElement[][][] constants)
    {
        ArgumentNullException.ThrowIfNull(constants);
        return constants.All(row => row.Length == constants.Length && row.All(bracket => bracket.Length == constants.Length))
            ? constants
            : throw new ArgumentException("The table needs a coefficient for every three basis elements.", nameof(constants));
    }
}
