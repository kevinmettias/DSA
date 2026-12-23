using DSAExperimentation.Domain.Mathematics.Algebra.Representations;
using DSAExperimentation.Domain.Mathematics.Algebra.Rings;

namespace DSAExperimentation.Tests.Domain.Mathematics.Algebra.Representations;

public sealed class KrausChannelTests
{
[Fact]
    public void KrausChannel_DephasesAndPreservesTrace()
    {
        Complex[][] plus =
        [
            [new Complex(0.5, 0.0), new Complex(0.5, 0.0)],
            [new Complex(0.5, 0.0), new Complex(0.5, 0.0)],
        ];
        Complex[][] projectZero =
        [
            [Complex.One, Complex.Zero],
            [Complex.Zero, Complex.Zero],
        ];
        Complex[][] projectOne =
        [
            [Complex.Zero, Complex.Zero],
            [Complex.Zero, Complex.One],
        ];

        var dephased = KrausChannel.Apply(plus, [projectZero, projectOne]);
        Assert.Equal(1.0, dephased[0][0].Real + dephased[1][1].Real, 12);
        Assert.Equal(0.0, dephased[0][1].Magnitude, 12);
    }
}
