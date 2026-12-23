using DSAExperimentation.Domain.Mathematics.Topology;

namespace DSAExperimentation.Tests.Domain.Mathematics.Topology;

// One conservation law over electrical, hydraulic, chemical and structural networks, plus its
// cycle-potential companion.
public sealed class ConservativeNetworkTests
{
    [Fact]
    public void BalancedFlows_HoldAcrossElectricalHydraulicChemicalAndStructuralNetworks()
    {
        (int From, int To, double Flow)[] electrical = [(0, 1, 2.0), (1, 2, 2.0), (2, 0, 2.0)];
        (int From, int To, double Flow)[] hydraulic = [(0, 1, 5.0), (1, 2, 3.0), (1, 2, 2.0), (2, 0, 5.0)];

        Assert.True(ConservativeNetwork.IsBalanced(3, electrical));
        Assert.True(ConservativeNetwork.IsBalanced(3, hydraulic));
        Assert.False(ConservativeNetwork.IsBalanced(3, [(0, 1, 1.0)]));
        Assert.Equal([-1.0, 1.0, 0.0], ConservativeNetwork.Imbalances(3, [(0, 1, 1.0)]));
    }

    [Fact]
    public void NodePotential_ExistsExactlyWhenCycleSumsVanish()
    {
        Assert.True(ConservativeNetwork.HasNodePotential(3, [(0, 1, 1.0), (1, 2, 1.0), (2, 0, -2.0)]));
        Assert.False(ConservativeNetwork.HasNodePotential(3, [(0, 1, 1.0), (1, 2, 1.0), (2, 0, 1.0)]));
    }
}
