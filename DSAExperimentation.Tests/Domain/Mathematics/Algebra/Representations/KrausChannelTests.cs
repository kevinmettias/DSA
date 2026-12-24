using DSAExperimentation.Domain.Mathematics.Algebra.Representations;
using DSAExperimentation.Domain.Mathematics.Algebra.Rings;

namespace DSAExperimentation.Tests.Domain.Mathematics.Algebra.Representations;

public sealed class KrausChannelTests
{
    private static readonly Complex[][] ProjectZero = [[Complex.One, Complex.Zero], [Complex.Zero, Complex.Zero]];
    private static readonly Complex[][] ProjectOne = [[Complex.Zero, Complex.Zero], [Complex.Zero, Complex.One]];

    [Fact]
    public void KrausChannel_DephasesAndPreservesTrace()
    {
        Complex[][] plus =
        [
            [new Complex(0.5, 0.0), new Complex(0.5, 0.0)],
            [new Complex(0.5, 0.0), new Complex(0.5, 0.0)],
        ];

        var dephased = KrausChannel.Apply(plus, [ProjectZero, ProjectOne]);
        Assert.Equal(1.0, dephased[0][0].Real + dephased[1][1].Real, 12);
        Assert.Equal(0.0, dephased[0][1].Magnitude, 12);
    }

    // Forgetting the second of two qubits is a channel from four levels to two: one operator for each value the qubit may have had.
    [Fact]
    public void OperatorsThatAreNotSquare_ForgetAPart()
    {
        Complex[] state = [new(0.5, 0.1), new(0.3, -0.2), new(-0.4, 0), new(0, 0.6)];
        var length = Math.Sqrt(state.Sum(entry => entry.SquaredMagnitude));
        var density = DensityMatrix.FromPure([.. state.Select(entry => entry / length)]);
        Complex[][] secondIsZero = [[1, 0, 0, 0], [0, 0, 1, 0]];
        Complex[][] secondIsOne = [[0, 1, 0, 0], [0, 0, 0, 1]];

        var forgotten = KrausChannel.Apply(density, [secondIsZero, secondIsOne]);
        var expected = DensityMatrix.PartialTrace(density, [2, 2], [0]);

        Assert.Equal(0, DensityMatrix.TraceDistance(expected, forgotten), 12);
        Assert.Equal(2, forgotten.Length);
    }

    [Fact]
    public void OperatorsThatLoseTraceOrDoNotFit_AreRefused()
    {
        Assert.Throws<ArgumentException>(() => KrausChannel.Apply(ProjectZero, [ProjectZero]));
        Assert.Throws<ArgumentException>(() => KrausChannel.Apply(ProjectZero, [[[1, 0, 0]]]));
        Assert.Throws<ArgumentException>(() => KrausChannel.Apply(ProjectZero, []));
    }
}
