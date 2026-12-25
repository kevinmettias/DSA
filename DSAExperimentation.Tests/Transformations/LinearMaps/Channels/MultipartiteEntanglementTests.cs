using DSAExperimentation.Transformations.LinearMaps.Channels;
using DSAExperimentation.Transformations.LinearMaps.Unitary;
using DSAExperimentation.Values.Numbers.ComplexNumbers;

namespace DSAExperimentation.Tests.Transformations.LinearMaps.Channels;

public sealed class MultipartiteEntanglementTests
{
    [Fact]
    public void GhzAndWStates_HaveExpectedReducedEntropies()
    {
        Assert.Equal(1, MultipartiteEntanglement.EntanglementEntropy(GhzNonlocality.GhzState(), 0), 9);
        Assert.Equal(0.918295834, MultipartiteEntanglement.EntanglementEntropy(MultipartiteEntanglement.WState(), 0), 8);
        Assert.Equal(0, MultipartiteEntanglement.EntanglementEntropy(
            [Complex.One, Complex.Zero, Complex.Zero, Complex.Zero, Complex.Zero, Complex.Zero, Complex.Zero, Complex.Zero], 0), 12);
    }

    // Among m of the n qubits of a W state is the one that is 1 with probability m/n, and that is all there is to know.
    [Fact]
    public void AnyQubitsOfAWState_HaveTheEntropyOfWhetherTheOneIsAmongThem()
    {
        var state = MultipartiteEntanglement.WState(5);

        Assert.Equal(BinaryEntropy(1.0 / 5), MultipartiteEntanglement.EntanglementEntropy(state, 3), 12);
        Assert.Equal(BinaryEntropy(2.0 / 5), MultipartiteEntanglement.EntanglementEntropy(state, 4, 1), 12);
        Assert.Equal(BinaryEntropy(3.0 / 5), MultipartiteEntanglement.EntanglementEntropy(state, 0, 2, 3), 12);
        Assert.Throws<ArgumentException>(() => MultipartiteEntanglement.EntanglementEntropy(state, 5));
        Assert.Throws<ArgumentException>(() => MultipartiteEntanglement.EntanglementEntropy(state, 2, 2));

        static double BinaryEntropy(double share) => -(share * Math.Log2(share)) - ((1 - share) * Math.Log2(1 - share));
    }

    // Qubits 0 and 2 form one pair and 1 and 3 another. A cut through both pairs has two bits, a cut between them none.
    [Fact]
    public void EntanglementEntropy_CountsThePairsThatACutSeparates()
    {
        var state = new Complex[16];

        foreach (var (first, second) in new[] { (0, 0), (0, 1), (1, 0), (1, 1) })
        {
            state[(first * 0b0101) | (second * 0b1010)] = new Complex(0.5, 0);
        }

        Assert.Equal(2, MultipartiteEntanglement.EntanglementEntropy(state, 0, 1), 12);
        Assert.Equal(0, MultipartiteEntanglement.EntanglementEntropy(state, 0, 2), 12);
        Assert.Equal(1, MultipartiteEntanglement.EntanglementEntropy(state, 3), 12);
        Assert.Equal(1, MultipartiteEntanglement.EntanglementEntropy(state, 0, 1, 2), 12);
    }

    [Fact]
    public void Bb84Sifting_KeepsMatchingBasesAndMeasuresErrorRate()
    {
        var (key, positions) = Bb84Qkd.Sift([0, 1, 1, 0], [0, 1, 0, 1], [0, 0, 0, 1]);

        Assert.Equal([0, 1, 0], key);
        Assert.Equal([0, 2, 3], positions);
        Assert.Equal(0, Bb84Qkd.ErrorRate([0, 1], [0, 1]), 12);
        Assert.Equal(0.5, Bb84Qkd.ErrorRate([0, 1], [0, 0]), 12);
    }
}
