using DSAExperimentation.Transitions.Machines.Reductions;

namespace DSAExperimentation.Tests.Transitions.Machines.Reductions;

public sealed class CctWitnessesTests
{
    [Fact]
    public void KnownInclusions_HoldForTextbookRelationsOnly()
    {
        Assert.True(KnownComplexityInclusions.IsContainedIn(
            StandardComplexityClass.LogSpace, StandardComplexityClass.PolynomialTime));
        Assert.True(KnownComplexityInclusions.IsContainedIn(
            StandardComplexityClass.Nl, StandardComplexityClass.PolynomialTime));
        Assert.True(KnownComplexityInclusions.IsContainedIn(
            StandardComplexityClass.NondeterministicPolynomialTime, StandardComplexityClass.PolynomialSpace));
        Assert.True(KnownComplexityInclusions.IsContainedIn(
            StandardComplexityClass.Bqp, StandardComplexityClass.Pp));
        Assert.True(KnownComplexityInclusions.IsContainedIn(
            StandardComplexityClass.PolynomialHierarchy, StandardComplexityClass.ExponentialTime));
        Assert.False(KnownComplexityInclusions.IsContainedIn(
            StandardComplexityClass.NondeterministicPolynomialTime, StandardComplexityClass.Bpp));
        Assert.False(KnownComplexityInclusions.IsContainedIn(
            StandardComplexityClass.Bpp, StandardComplexityClass.NondeterministicPolynomialTime));
        Assert.False(KnownComplexityInclusions.IsContainedIn(
            StandardComplexityClass.ExponentialTime, StandardComplexityClass.PolynomialTime));
    }

    [Fact]
    public void Certificates_VerifyCnfColouringCoverAndIndependentSet()
    {
        Assert.True(ComplexityCertificates.VerifyCnf([[1, -2], [2, 3]], [true, false, true]));
        Assert.False(ComplexityCertificates.VerifyCnf([[1, -2], [2, 3]], [false, false, false]));

        (int First, int Second)[] triangle = [(0, 1), (1, 2), (2, 0)];
        Assert.True(ComplexityCertificates.VerifyGraphColouring(triangle, [0, 1, 2]));
        Assert.False(ComplexityCertificates.VerifyGraphColouring(triangle, [0, 0, 0]));

        Assert.True(ComplexityCertificates.VerifyVertexCover(triangle, new HashSet<int> { 0, 1 }, 2));
        Assert.False(ComplexityCertificates.VerifyVertexCover(triangle, new HashSet<int> { 0 }, 1));
        Assert.True(ComplexityCertificates.VerifyIndependentSet(3, triangle, new HashSet<int> { 0 }, 1));
        Assert.False(ComplexityCertificates.VerifyIndependentSet(3, triangle, new HashSet<int> { 0, 1 }, 2));
    }

    [Fact]
    public void ReductionWitness_MapsCoverBudgetToIndependentSetSize()
    {
        var (vertexCount, independentSize) = ReductionWitnesses.VertexCoverToIndependentSet(4, 2);

        Assert.Equal(4, vertexCount);
        Assert.Equal(2, independentSize);
        (int, int)[] cycle =
        [
            (0, 1), (1, 2), (2, 3), (3, 0),
        ];
        Assert.True(ComplexityCertificates.VerifyVertexCover(cycle, new HashSet<int> { 0, 2 }, 2));
        Assert.True(ComplexityCertificates.VerifyIndependentSet(4, cycle, new HashSet<int> { 0, 2 }, independentSize));
    }

    [Fact]
    public void SavitchReachability_FindsDirectedPathsAndRejectsDisconnectedTargets()
    {
        bool[][] chain =
        [
            [false, true, false, false],
            [false, false, true, false],
            [false, false, false, true],
            [false, false, false, false],
        ];

        Assert.True(SavitchReachability.Reachable(chain, 0, 3));
        Assert.True(SavitchReachability.Reachable(chain, 2, 2));
        Assert.False(SavitchReachability.Reachable(chain, 3, 0));
        Assert.False(SavitchReachability.Reachable(chain, 0, 0) && !SavitchReachability.Reachable(chain, 0, 1));
    }

    // Sipser-Gacs-Lautemann puts BPP in the second level of the polynomial hierarchy; Gill put NP in PP, and
    // coNP follows because PP is closed under complement.
    [Fact]
    public void KnownInclusions_HoldForSipserGacsLautemannAndGill()
    {
        Assert.True(KnownComplexityInclusions.IsContainedIn(StandardComplexityClass.Bpp, StandardComplexityClass.PolynomialHierarchy));
        Assert.True(KnownComplexityInclusions.IsContainedIn(StandardComplexityClass.NondeterministicPolynomialTime, StandardComplexityClass.Pp));
        Assert.True(KnownComplexityInclusions.IsContainedIn(StandardComplexityClass.CoNondeterministicPolynomialTime, StandardComplexityClass.Pp));
        Assert.False(KnownComplexityInclusions.IsContainedIn(StandardComplexityClass.Bqp, StandardComplexityClass.PolynomialHierarchy));
    }
}
