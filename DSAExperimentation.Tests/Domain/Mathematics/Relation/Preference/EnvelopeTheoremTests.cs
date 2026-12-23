using DSAExperimentation.Domain.Mathematics.Relation.Preference;

namespace DSAExperimentation.Tests.Domain.Mathematics.Relation.Preference;

public sealed class EnvelopeTheoremTests
{
    [Fact]
    public void EnvelopeTheorem_MatchesOptimizerPartialDerivative()
    {
        Assert.Equal(EnvelopeTheorem.PartialDerivativeAtOptimizer(2.0), EnvelopeTheorem.ValueDerivative(2.0), 6);
        Assert.Equal(1.5, EnvelopeTheorem.PartialDerivativeAtOptimizer(3.0), 12);
    }
}
