using DSAExperimentation.Relations.Graphs.Categories;

namespace DSAExperimentation.Tests.Relations.Graphs.Categories;

public sealed class BicategoryLawsTests
{
    // Trivial associators satisfy the pentagon, but the triangle asks the left and right unitors to agree.
    [Fact]
    public void SatisfiesLaws_WithUnitorsThatBreakTheTriangle_Fails()
        => Assert.False(BicategoryLaws.SatisfiesLaws<UnevenUnitors, OneObject, int, Z2TwoCell>([0, 1]));

    // The arrow category as a bicategory with identity 2-cells only: 0 and 1 are its objects, and most pairs
    // of its 1-morphisms do not compose.
    [Fact]
    public void SatisfiesLaws_WithTwoObjects_ChecksOnlyComposablePaths()
        => Assert.True(BicategoryLaws.SatisfiesLaws<ArrowBicategory, int, Arrow, Arrow>([new(0, 0), new(1, 1), new(0, 1)]));

    private readonly record struct Arrow(int Source, int Target);

    private readonly struct ArrowBicategory : IBicategory<int, Arrow, Arrow>
    {
        public static int OneSource(Arrow morphism) => morphism.Source;

        public static int OneTarget(Arrow morphism) => morphism.Target;

        public static Arrow OneIdentity(int value) => new(value, value);

        public static Arrow ComposeOne(Arrow after, Arrow before) =>
            before.Target == after.Source ? new(before.Source, after.Target) : throw new ArgumentException("The arrows do not compose.");

        public static Arrow TwoSource(Arrow cell) => cell;

        public static Arrow TwoTarget(Arrow cell) => cell;

        public static Arrow TwoIdentity(Arrow morphism) => morphism;

        public static Arrow VerticalCompose(Arrow after, Arrow before) =>
            after == before ? after : throw new ArgumentException("The cells do not compose.");

        public static Arrow HorizontalCompose(Arrow left, Arrow right) => ComposeOne(left, right);

        public static Arrow Associator(Arrow f, Arrow g, Arrow h) => ComposeOne(h, ComposeOne(g, f));

        public static Arrow LeftUnitor(Arrow f) => f;

        public static Arrow RightUnitor(Arrow f) => f;
    }

    private readonly struct UnevenUnitors : IBicategory<OneObject, int, Z2TwoCell>
    {
        public static OneObject OneSource(int morphism) => default;

        public static OneObject OneTarget(int morphism) => default;

        public static int OneIdentity(OneObject value) => 0;

        public static int ComposeOne(int after, int before) => Z2CocycleBicategory.ComposeOne(after, before);

        public static int TwoSource(Z2TwoCell cell) => cell.Source;

        public static int TwoTarget(Z2TwoCell cell) => cell.Target;

        public static Z2TwoCell TwoIdentity(int morphism) => new(morphism, morphism, 0);

        public static Z2TwoCell VerticalCompose(Z2TwoCell after, Z2TwoCell before) => Z2CocycleBicategory.VerticalCompose(after, before);

        public static Z2TwoCell HorizontalCompose(Z2TwoCell left, Z2TwoCell right) => Z2CocycleBicategory.HorizontalCompose(left, right);

        public static Z2TwoCell Associator(int f, int g, int h) => TwoIdentity((f + g + h) & 1);

        public static Z2TwoCell LeftUnitor(int f) => new(f, f, 1);

        public static Z2TwoCell RightUnitor(int f) => TwoIdentity(f);
    }
}
