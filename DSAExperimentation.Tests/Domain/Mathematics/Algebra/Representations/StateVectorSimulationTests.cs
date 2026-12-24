using DSAExperimentation.Domain.Mathematics.Algebra.Representations;
using DSAExperimentation.Domain.Mathematics.Algebra.Rings;

namespace DSAExperimentation.Tests.Domain.Mathematics.Algebra.Representations;

public sealed class StateVectorSimulationTests
{
[Fact]
    public void BellState_GroverAndDeutschJozsa_BehaveOverTheStateVector()
    {
        var bell = StateVectorSimulation.BellState();
        Assert.Equal(0.5, StateVectorSimulation.Probability(bell, 0), 12);
        Assert.Equal(0.5, StateVectorSimulation.Probability(bell, 3), 12);
        Assert.Equal(Complex.Zero, bell[1]);

        var grover = StateVectorSimulation.Grover(2, 2);
        Assert.True(StateVectorSimulation.Probability(grover, 2) > 0.9);

        Assert.True(StateVectorSimulation.DeutschJozsaIsConstant(_ => true));
        Assert.True(StateVectorSimulation.DeutschJozsaIsConstant(_ => false));
        Assert.False(StateVectorSimulation.DeutschJozsaIsConstant(x => x == 1));
    }

    [Fact]
    public void AGate_OnAQubitThatIsNotThere_IsRefused()
    {
        var bell = StateVectorSimulation.BellState();

        Assert.Throws<ArgumentException>(() => StateVectorSimulation.Cnot(bell, 1, 1));
        Assert.Throws<ArgumentOutOfRangeException>(() => StateVectorSimulation.Cnot(bell, 0, 2));
        Assert.Throws<ArgumentOutOfRangeException>(() => StateVectorSimulation.Cnot(bell, 2, 0));
        Assert.Throws<ArgumentOutOfRangeException>(() => StateVectorSimulation.Hadamard(bell, 2));
        Assert.Throws<ArgumentOutOfRangeException>(() => StateVectorSimulation.PauliX(bell, -1));
        Assert.Throws<ArgumentException>(() => StateVectorSimulation.Hadamard([Complex.One, Complex.Zero, Complex.Zero], 0));
    }
}
