using DSAExperimentation.Domain.Mathematics.Algebra.RelationAlgebra;

namespace DSAExperimentation.Tests.Domain.Mathematics.Algebra.RelationAlgebra;

// The two-variable cylindric algebra satisfies the quantifier axioms for every pair of masks.
public sealed class CylindricAlgebraLawTests
{
    [Fact]
    public void CylindricAlgebra_QuantifierAxiomsHold()
    {
        for (var variable = 0; variable < 2; variable++)
        {
            for (var element = 0; element < 16; element++)
            {
                var quantified = CylindricAlgebra2.Exists(variable, element);
                Assert.Equal(quantified, CylindricAlgebra2.Exists(variable, quantified));
                Assert.Equal(element, CylindricAlgebra2.Meet(element, quantified));
            }

            for (var first = 0; first < 16; first++)
            {
                for (var second = 0; second < 16; second++)
                {
                    var left = CylindricAlgebra2.Exists(
                        variable,
                        CylindricAlgebra2.Meet(first, CylindricAlgebra2.Exists(variable, second)));
                    var right = CylindricAlgebra2.Meet(
                        CylindricAlgebra2.Exists(variable, first),
                        CylindricAlgebra2.Exists(variable, second));
                    Assert.Equal(left, right);
                }
            }
        }

        Assert.Equal(
            CylindricAlgebra2.Exists(0, CylindricAlgebra2.Exists(1, 0b0001)),
            CylindricAlgebra2.Exists(1, CylindricAlgebra2.Exists(0, 0b0001)));
    }
}
