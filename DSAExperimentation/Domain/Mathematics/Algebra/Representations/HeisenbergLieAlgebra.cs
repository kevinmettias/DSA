namespace DSAExperimentation.Domain.Mathematics.Algebra.Representations;

/// <summary>Finite Heisenberg Lie-algebra commutator and uncertainty-bound witnesses.</summary>
public static class HeisenbergLieAlgebra
{
    /// <summary>Commutators of the basis X=0, P=1, I=2 with [X,P] = iħ I.</summary>
    /// <param name="first">First basis index.</param>
    /// <param name="second">Second basis index.</param>
    /// <param name="hbar">The reduced Planck constant ħ.</param>
    /// <returns>The complex coefficient of the identity in [first, second].</returns>
    public static (double Real, double Imaginary) Commutator(int first, int second, double hbar = 1.0)
    {
        if (first is < 0 or > 2 || second is < 0 or > 2)
        {
            throw new ArgumentOutOfRangeException(nameof(first));
        }

        if (first == 0 && second == 1)
        {
            return (0, hbar);
        }

        if (first == 1 && second == 0)
        {
            return (0, -hbar);
        }

        return (0, 0);
    }

    /// <summary>Checks antisymmetry and the Jacobi identity on the basis.</summary>
    /// <param name="hbar">The reduced Planck constant ħ.</param>
    /// <returns>True when the bracket is anti-symmetric and satisfies Jacobi.</returns>
    public static bool SatisfiesLieAxioms(double hbar = 1.0)
    {
        for (var first = 0; first < 3; first++)
        {
            for (var second = 0; second < 3; second++)
            {
                var forward = Commutator(first, second, hbar);
                var backward = Commutator(second, first, hbar);
                if (Math.Abs(forward.Real + backward.Real) > 1e-12
                    || Math.Abs(forward.Imaginary + backward.Imaginary) > 1e-12)
                {
                    return false;
                }
            }
        }

        for (var first = 0; first < 3; first++)
        {
            for (var second = 0; second < 3; second++)
            {
                for (var third = 0; third < 3; third++)
                {
                    // The commutator lies in the central span{I}; nested brackets therefore
                    // vanish and the Jacobi sum is zero, but check the centrality explicitly.
                    var firstTerm = Multiply(Commutator(second, third, hbar), Commutator(first, 2, hbar));
                    var secondTerm = Multiply(Commutator(third, first, hbar), Commutator(second, 2, hbar));
                    var thirdTerm = Multiply(Commutator(first, second, hbar), Commutator(third, 2, hbar));
                    if (Math.Abs(firstTerm.Real + secondTerm.Real + thirdTerm.Real) > 1e-12
                        || Math.Abs(firstTerm.Imaginary + secondTerm.Imaginary + thirdTerm.Imaginary) > 1e-12)
                    {
                        return false;
                    }
                }
            }
        }

        return true;
    }

    private static (double Real, double Imaginary) Multiply(
        (double Real, double Imaginary) left, (double Real, double Imaginary) right) =>
        ((left.Real * right.Real) - (left.Imaginary * right.Imaginary),
            (left.Real * right.Imaginary) + (left.Imaginary * right.Real));
}
