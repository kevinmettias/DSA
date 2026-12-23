using DSAExperimentation.Domain.Mathematics.Algebra.Representations;

namespace DSAExperimentation.Tests.Domain.Mathematics.Algebra.Representations;

public sealed class YangMillsTests
{
    [Fact]
    public void YangMills_CurvatureHasANonAbelianTerm()
    {
        Assert.True(YangMills.NonAbelianTermIsNonzero(1.0, 1.0));
        Assert.True(YangMills.AbelianFieldsCommute(2.0, 3.0));
        var curvature = YangMills.Su2Curvature(1.0, 1.0);
        Assert.True(curvature.A.Magnitude + curvature.B.Magnitude
            + curvature.C.Magnitude + curvature.D.Magnitude > 1e-9);

        var derivativeOnly = YangMills.Su2Curvature(0.0, 0.0, 1.0, 0.0);
        Assert.True(derivativeOnly.A.Magnitude + derivativeOnly.B.Magnitude
            + derivativeOnly.C.Magnitude + derivativeOnly.D.Magnitude > 1e-9);
    }
}
