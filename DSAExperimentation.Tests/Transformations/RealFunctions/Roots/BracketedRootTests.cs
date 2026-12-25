using DSAExperimentation.Transformations.RealFunctions.Roots;

namespace DSAExperimentation.Tests.Transformations.RealFunctions.Roots;

public sealed class BracketedRootTests
{
    // Functions, a bracket, and the root: Wallis's equation of 1685, the number that is its own cosine, a root where the
    // function is flat, one next to a pole, a jump, and a function that is all but 0 on one side.
    public static TheoryData<string, double, double, double> Problems => new()
    {
        { "wallis", 2, 3, 2.0945514815423265 },
        { "cosine", 0, 1, 0.7390851332151607 },
        { "flat", -1, 4, 1 },
        { "pole", 0.01, 10, 0.1 },
        { "jump", -1, 2, 0.3 },
        { "lopsided", -10, 10, -4.605170185988091 },
    };

    [Theory]
    [MemberData(nameof(Problems))]
    public void Find_ReachesTheRootByEveryStep(string name, double low, double high, double root)
    {
        var function = FunctionOf(name);

        AssertFound(BracketedRoot.Find(function, low, high), root, name);
        AssertFound(BracketedRoot.Find(function, low, high, default(MiddleStep)), root, name);
        AssertFound(BracketedRoot.Find(function, low, high, default(InterpolateTruncateProjectStep)), root, name);
        AssertFound(BracketedRoot.Find(function, high, low, default(InverseQuadraticStep)), root, name);
    }

    // The promise of the method, for every one of the problems: bisection's steps and one more.
    [Theory]
    [MemberData(nameof(Problems))]
    public void Find_ByInterpolateTruncateProjectNeedsOneStepMoreThanBisectionAtMost(string name, double low, double high, double root)
    {
        Assert.InRange(root, low, high);
        const double Tolerance = 1e-10;
        var halvings = (int)Math.Ceiling(Math.Log2((high - low) / Tolerance));
        var estimate = BracketedRoot.Find(FunctionOf(name), low, high, default(InterpolateTruncateProjectStep), Tolerance);

        Assert.True(estimate.HasConverged);
        Assert.InRange(estimate.Evaluations, 3, 2 + halvings + 1);
    }

    [Fact]
    public void Find_OnASmoothFunctionTakesAFractionOfBisectionsSteps()
    {
        var function = FunctionOf("wallis");
        var halving = BracketedRoot.Find(function, 2, 3, default(MiddleStep)).Evaluations;

        Assert.InRange(halving, 45, 60);
        Assert.InRange(BracketedRoot.Find(function, 2, 3).Evaluations, 3, 12);
        Assert.InRange(BracketedRoot.Find(function, 2, 3, default(InterpolateTruncateProjectStep)).Evaluations, 3, 12);
        Assert.InRange(BracketedRoot.Find(function, 2, 3, new TangentStep(at => (3 * at * at) - 2)).Evaluations, 3, 12);
    }

    // From most starting points Newton's method alone runs away on the arctangent, whose tangents get flat.
    [Fact]
    public void Find_ByTangentsStaysInTheBracket()
    {
        var estimate = BracketedRoot.Find(at => Math.Atan(at - 1), -50, 80, new TangentStep(at => 1 / (1 + ((at - 1) * (at - 1)))));

        AssertFound(estimate, 1, "arctangent");
        Assert.InRange(estimate.Evaluations, 3, 25);
    }

    [Fact]
    public void Find_StopsAtARootItHits()
    {
        var atAnEnd = BracketedRoot.Find(at => at, 0, 1);
        var inTheMiddle = BracketedRoot.Find(at => at, -1, 1, default(MiddleStep));

        Assert.Equal(new RootEstimate(0, 0, 2, HasConverged: true), atAnEnd);
        Assert.Equal(new RootEstimate(0, 0, 3, HasConverged: true), inTheMiddle);
    }

    [Fact]
    public void Find_SaysWhenItWasStoppedTooSoon()
    {
        var estimate = BracketedRoot.Find(FunctionOf("cosine"), 0, 1, default(MiddleStep), mostEvaluations: 6);

        Assert.False(estimate.HasConverged);
        Assert.Equal(6, estimate.Evaluations);
        Assert.Equal(1.0 / 16, estimate.Width);
    }

    [Fact]
    public void Find_RefusesWhatIsNoBracket()
    {
        Assert.Throws<ArgumentException>(() => BracketedRoot.Find(at => (at * at) + 1, -1, 1));
        Assert.Throws<ArgumentException>(() => BracketedRoot.Find(Math.Sqrt, -1, 1));
        Assert.Throws<ArgumentException>(() => BracketedRoot.Find(at => at, double.NegativeInfinity, 1));
        Assert.Throws<InvalidOperationException>(() => BracketedRoot.Find(at => Math.Abs(at) == 1 ? at : double.NaN, -1, 1));
    }

    private static void AssertFound(RootEstimate estimate, double root, string name)
    {
        Assert.True(estimate.HasConverged, name);
        Assert.InRange(estimate.Value, root - estimate.Width - 1e-14, root + estimate.Width + 1e-14);
        Assert.True(estimate.Width <= 1e-14, $"{name}: {estimate.Width}");
    }

    private static Func<double, double> FunctionOf(string name) => name switch
    {
        "wallis" => at => (at * at * at) - (2 * at) - 5,
        "cosine" => at => Math.Cos(at) - at,
        "flat" => at => Math.Pow(at - 1, 3),
        "pole" => at => 10 - (1 / at),
        "jump" => at => at < 0.3 ? -1 : 2,
        "lopsided" => at => Math.Exp(at) - 0.01,
        _ => throw new ArgumentOutOfRangeException(nameof(name)),
    };

    // The width of this range is beyond the largest number.
    [Fact]
    public void Find_BetweenTheNumbersFarthestApart_FindsTheRoot()
    {
        Assert.Equal(new RootEstimate(0, 0, 3, HasConverged: true), BracketedRoot.Find(at => at, double.MinValue, double.MaxValue));

        AssertFar(BracketedRoot.Find(at => at - 1e300, double.MinValue, double.MaxValue));
        AssertFar(BracketedRoot.Find(at => at - 1e300, double.MaxValue, double.MinValue));
        AssertFar(BracketedRoot.Find(at => at - 1e300, double.MinValue, double.MaxValue, default(MiddleStep)));
        AssertFar(BracketedRoot.Find(at => at - 1e300, double.MinValue, double.MaxValue, default(InterpolateTruncateProjectStep)));
        AssertFar(BracketedRoot.Find(at => at - 1e300, double.MinValue, double.MaxValue, new TangentStep(_ => 1)));

        // As near as four roundings of the ends allow.
        static void AssertFar(RootEstimate estimate)
        {
            Assert.True(estimate.HasConverged);
            Assert.True(estimate.Width <= 4 * Math.ScaleB(double.MaxValue, -52), $"{estimate.Width}");
            Assert.InRange(estimate.Value, 1e300 - estimate.Width, 1e300 + estimate.Width);
        }
    }

    // No number lies between these two, so the sign changes from one to the other and there is nothing left to look at.
    [Fact]
    public void Find_BetweenTheTwoSmallestNumbers_IsDoneAtOnce()
    {
        var estimate = BracketedRoot.Find(at => at > double.Epsilon ? 1 : -1, double.Epsilon, 2 * double.Epsilon);

        Assert.True(estimate.HasConverged);
        Assert.Equal((2, double.Epsilon), (estimate.Evaluations, estimate.Width));
    }

    // What the rounding of a point allows has to follow the bracket, not the ends it began with. Between the farthest
    // numbers a bracket millions of times wider than the root itself would else count as narrow enough.
    [Fact]
    public void Find_BetweenEndsFarApart_FindsTheSameRootAsBetweenNearOnes()
    {
        var near = BracketedRoot.Find(at => (at * at * at) - 3, -10, 10);
        var far = BracketedRoot.Find(at => (at * at * at) - 3, -1e10, 1e10);

        Assert.Equal(Math.Cbrt(3), near.Value, 1e-15);
        Assert.Equal(near.Value, far.Value, 1e-15);
        Assert.True(far.HasConverged);
    }

    // The root of a straight line between the two numbers farthest apart, where the width of the bracket is no number.
    [Fact]
    public void Find_BetweenTheFarthestNumbers_FindsTheRootAndNotTheMiddle()
    {
        var estimate = BracketedRoot.Find(at => at - 3, -1e100, 1e100);

        Assert.Equal(3, estimate.Value, 1e-12);
        Assert.True(estimate.HasConverged);
        Assert.True(estimate.Width <= 1e-9, $"the bracket is still {estimate.Width} wide");
    }
}
