using DSAExperimentation.Domain.Mathematics.Algebra.Homology;

namespace DSAExperimentation.Domain.Mathematics.Algebra.Representations;

// The index theorem for the Hodge-Dirac operator, the one that Chern, Gauss and Bonnet also describe. One side solves
// equations: it counts the forms that the operator from the even forms to the odd ones sends to zero, and those that its
// adjoint does. The other side solves none: it only counts the faces of the space. The kernels change with the space in
// ways the count of faces does not show, but their difference does not.
/// <summary>The index of the Hodge-Dirac operator, from its kernels and from the shape of the space.</summary>
public static class IndexSpine
{
    /// <summary>The kernels of the operator from the even forms to the odd ones and of its adjoint.</summary>
    /// <param name="complex">The simplicial complex.</param>
    /// <returns>The dimensions of the kernel and of the cokernel.</returns>
    public static (int Kernel, int Cokernel) AnalyticIndex(ISimplicialComplex complex)
    {
        var harmonic = DiracIndexSpine.HarmonicDimensions(complex);

        return (harmonic.Where((_, degree) => degree % 2 == 0).Sum(), harmonic.Where((_, degree) => degree % 2 != 0).Sum());
    }

    /// <summary>The Euler characteristic: the faces of even dimension less those of odd dimension.</summary>
    /// <param name="complex">The simplicial complex.</param>
    /// <returns>The topological index.</returns>
    public static int TopologicalIndex(ISimplicialComplex complex)
    {
        ArgumentNullException.ThrowIfNull(complex);

        return complex.Faces.Sum(face => face.Length % 2 != 0 ? 1 : -1);
    }

    /// <summary>Compares the analytic index with the topological one.</summary>
    /// <param name="complex">The simplicial complex.</param>
    /// <returns>True when they are equal, as the index theorem says they always are.</returns>
    public static bool MatchesTopologicalIndex(ISimplicialComplex complex)
    {
        var (kernel, cokernel) = AnalyticIndex(complex);

        return kernel - cokernel == TopologicalIndex(complex);
    }
}
