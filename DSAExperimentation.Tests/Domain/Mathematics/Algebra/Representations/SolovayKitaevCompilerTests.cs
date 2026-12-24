using DSAExperimentation.Domain.Mathematics.Algebra.Representations;

namespace DSAExperimentation.Tests.Domain.Mathematics.Algebra.Representations;

public sealed class SolovayKitaevCompilerTests
{
    private const int MostGatesT = 8;

    private static readonly SolovayKitaevCompiler Compiler = new(MostGatesT);

    // The error of every level is of the order of the last one to its power 3/2. Dawson and Nielsen estimate the factor as 4√2 when the
    // errors are measured in the operator norm, which for small angles is half the angle.
    [Fact]
    public void Compile_EveryLevelTakesTheErrorToItsPowerThreeHalves()
    {
        var random = new Random(20261224);
        QubitRotation[] targets =
        [
            QubitRotation.About(0, 0, 1, 0.3),
            .. Enumerable.Range(0, 20).Select(_ => QubitRotation.About(random.NextDouble() - 0.5, random.NextDouble() - 0.5, random.NextDouble() - 0.5, random.NextDouble() * 3)),
        ];
        double[] worst = [.. Enumerable.Range(0, 6).Select(depth => targets.Max(target => Compiler.Compile(target, depth).Angle / 2))];

        Assert.All(Enumerable.Range(1, worst.Length - 1), depth => Assert.InRange(worst[depth], 0, 4 * Math.Sqrt(2) * Math.Pow(worst[depth - 1], 1.5)));
        Assert.InRange(worst[^1], 1e-9, 1e-5);
    }

    [Fact]
    public void Compile_GivesAWordThatMissesTheTargetByTheAngleItStates()
    {
        var target = QubitRotation.About(1, 2, 3, 1);
        var longest = CliffordTWords.NormalForms(MostGatesT).Max(form => form.Word.Length);

        for (var depth = 0; depth <= 4; depth++)
        {
            var (word, angle) = Compiler.Compile(target, depth);

            Assert.Equal(angle, (CliffordTWords.Apply(word).Inverse * target).Angle, 1e-12);
            Assert.InRange(word.Length, 1, longest * (int)Math.Pow(5, depth));
        }
    }

    [Fact]
    public void Compile_AProductOfFewGates_IsExactAtEveryDepth()
    {
        Assert.Equal(0, Compiler.Compile(CliffordTWords.Apply("HTHTSHTH"), 0).Angle, 1e-14);
        Assert.Equal(0, Compiler.Compile(CliffordTWords.Apply("HTHTSHTH"), 2).Angle, 1e-7);
        Assert.Equal(0, new SolovayKitaevCompiler(0).Compile(QubitRotation.Identity, 3).Angle);
    }
}
