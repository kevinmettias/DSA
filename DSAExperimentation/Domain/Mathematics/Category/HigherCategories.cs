namespace DSAExperimentation.Domain.Mathematics.Category;

// Higher-dimensional algebra in the dimension-up direction: a bicategory weakens U3's strict
// composition only up to coherent associator and unitor 2-cells (the pentagon and the triangle are
// checked by BicategoryLaws); a double category has horizontal and vertical 1-morphisms plus
// 2-cells commuting squares. MonoidalCategoryAsBicategory composes U42: a monoidal category is a
// one-object bicategory with 1-morphisms its objects and 2-cells its morphisms. The non-strict
// Z2CocycleBicategory witness has associator parity f·g·h and satisfies the pentagon in F_2.
/// <summary>A bicategory: objects, 1-morphisms with weak composition, 2-cells and coherence cells.</summary>
/// <typeparam name="TObject">The object type.</typeparam>
/// <typeparam name="TOneMorphism">The 1-morphism type.</typeparam>
/// <typeparam name="TTwoCell">The 2-cell type.</typeparam>
public interface IBicategory<TObject, TOneMorphism, TTwoCell>
{
    /// <summary>The source object of a 1-morphism.</summary>
    /// <param name="morphism">The 1-morphism.</param>
    /// <returns>Its source object.</returns>
    static abstract TObject OneSource(TOneMorphism morphism);

    /// <summary>The target object of a 1-morphism.</summary>
    /// <param name="morphism">The 1-morphism.</param>
    /// <returns>Its target object.</returns>
    static abstract TObject OneTarget(TOneMorphism morphism);

    /// <summary>The identity 1-morphism at an object.</summary>
    /// <param name="value">The object.</param>
    /// <returns>The identity 1-morphism.</returns>
    static abstract TOneMorphism OneIdentity(TObject value);

    /// <summary>Composes two 1-morphisms: after ∘ before.</summary>
    /// <param name="after">The second 1-morphism.</param>
    /// <param name="before">The first 1-morphism.</param>
    /// <returns>The weak composite.</returns>
    static abstract TOneMorphism ComposeOne(TOneMorphism after, TOneMorphism before);

    /// <summary>The source 1-morphism of a 2-cell.</summary>
    /// <param name="cell">The 2-cell.</param>
    /// <returns>The source 1-morphism.</returns>
    static abstract TOneMorphism TwoSource(TTwoCell cell);

    /// <summary>The target 1-morphism of a 2-cell.</summary>
    /// <param name="cell">The 2-cell.</param>
    /// <returns>The target 1-morphism.</returns>
    static abstract TOneMorphism TwoTarget(TTwoCell cell);

    /// <summary>The identity 2-cell on a 1-morphism.</summary>
    /// <param name="morphism">The 1-morphism.</param>
    /// <returns>The identity 2-cell.</returns>
    static abstract TTwoCell TwoIdentity(TOneMorphism morphism);

    /// <summary>Vertical composition of 2-cells: after ∘ before.</summary>
    /// <param name="after">The upper 2-cell.</param>
    /// <param name="before">The lower 2-cell.</param>
    /// <returns>The vertical composite.</returns>
    static abstract TTwoCell VerticalCompose(TTwoCell after, TTwoCell before);

    /// <summary>Horizontal composition of two 2-cells.</summary>
    /// <param name="left">The left 2-cell.</param>
    /// <param name="right">The right 2-cell.</param>
    /// <returns>The horizontal composite.</returns>
    static abstract TTwoCell HorizontalCompose(TTwoCell left, TTwoCell right);

    /// <summary>The associator 2-cell from (h∘g)∘f to h∘(g∘f).</summary>
    /// <param name="f">The first 1-morphism.</param>
    /// <param name="g">The second 1-morphism.</param>
    /// <param name="h">The third 1-morphism.</param>
    /// <returns>The associator 2-cell.</returns>
    static abstract TTwoCell Associator(TOneMorphism f, TOneMorphism g, TOneMorphism h);

    /// <summary>The left unitor from I ∘ f to f.</summary>
    /// <param name="f">The 1-morphism.</param>
    /// <returns>The left unitor 2-cell.</returns>
    static abstract TTwoCell LeftUnitor(TOneMorphism f);

    /// <summary>The right unitor from f ∘ I to f.</summary>
    /// <param name="f">The 1-morphism.</param>
    /// <returns>The right unitor 2-cell.</returns>
    static abstract TTwoCell RightUnitor(TOneMorphism f);
}

/// <summary>Coherence law checks for bicategories.</summary>
public static class BicategoryLaws
{
    /// <summary>Checks associator and unitor endpoints, the triangle and the pentagon on every path the samples form.</summary>
    /// <typeparam name="TBicategory">The bicategory witness.</typeparam>
    /// <typeparam name="TObject">The object type.</typeparam>
    /// <typeparam name="TOneMorphism">The 1-morphism type.</typeparam>
    /// <typeparam name="TTwoCell">The 2-cell type.</typeparam>
    /// <param name="oneMorphisms">Sample 1-morphisms; two are composed only where one ends at the object the other starts from.</param>
    /// <param name="comparer">Optional 2-cell equality; default equality when omitted.</param>
    /// <returns>True when the endpoints, the triangle and the pentagon hold.</returns>
    public static bool SatisfiesLaws<TBicategory, TObject, TOneMorphism, TTwoCell>(
        IReadOnlyList<TOneMorphism> oneMorphisms,
        IEqualityComparer<TTwoCell>? comparer = null)
        where TBicategory : struct, IBicategory<TObject, TOneMorphism, TTwoCell>
    {
        ArgumentNullException.ThrowIfNull(oneMorphisms);
        comparer ??= EqualityComparer<TTwoCell>.Default;
        var oneComparer = EqualityComparer<TOneMorphism>.Default;
        var after = oneMorphisms.Select(first => oneMorphisms.Where(second => Follows(second, first)).ToArray()).ToArray();

        foreach (var f in oneMorphisms)
        {
            var left = TBicategory.LeftUnitor(f);

            if (!oneComparer.Equals(TBicategory.TwoSource(left), TBicategory.ComposeOne(TBicategory.OneIdentity(TBicategory.OneTarget(f)), f))
                || !oneComparer.Equals(TBicategory.TwoTarget(left), f))
            {
                return false;
            }

            var right = TBicategory.RightUnitor(f);

            if (!oneComparer.Equals(TBicategory.TwoSource(right), TBicategory.ComposeOne(f, TBicategory.OneIdentity(TBicategory.OneSource(f))))
                || !oneComparer.Equals(TBicategory.TwoTarget(right), f))
            {
                return false;
            }
        }

        for (var index = 0; index < oneMorphisms.Count; index++)
        {
            var f = oneMorphisms[index];

            foreach (var g in after[index])
            {
                if (!SatisfiesTriangle(f, g))
                {
                    return false;
                }

                foreach (var h in oneMorphisms.Where(next => Follows(next, g)))
                {
                    var associator = TBicategory.Associator(f, g, h);

                    if (!oneComparer.Equals(
                            TBicategory.TwoSource(associator),
                            TBicategory.ComposeOne(TBicategory.ComposeOne(h, g), f))
                        || !oneComparer.Equals(
                            TBicategory.TwoTarget(associator),
                            TBicategory.ComposeOne(h, TBicategory.ComposeOne(g, f))))
                    {
                        return false;
                    }
                }
            }
        }

        for (var index = 0; index < oneMorphisms.Count; index++)
        {
            var a = oneMorphisms[index];

            foreach (var b in after[index])
            {
                foreach (var c in oneMorphisms.Where(next => Follows(next, b)))
                {
                    foreach (var d in oneMorphisms.Where(next => Follows(next, c)))
                    {
                        var move1 = TBicategory.HorizontalCompose(
                            TBicategory.Associator(b, c, d),
                            TBicategory.TwoIdentity(a));
                        var move2 = TBicategory.Associator(a, TBicategory.ComposeOne(c, b), d);
                        var move3 = TBicategory.HorizontalCompose(
                            TBicategory.TwoIdentity(d),
                            TBicategory.Associator(a, b, c));
                        var leftPath = TBicategory.VerticalCompose(
                            move3,
                            TBicategory.VerticalCompose(move2, move1));

                        var moveA = TBicategory.Associator(a, b, TBicategory.ComposeOne(d, c));
                        var moveB = TBicategory.Associator(TBicategory.ComposeOne(b, a), c, d);
                        var rightPath = TBicategory.VerticalCompose(moveB, moveA);

                        if (!comparer.Equals(leftPath, rightPath))
                        {
                            return false;
                        }
                    }
                }
            }
        }

        return true;

        static bool Follows(TOneMorphism second, TOneMorphism first) =>
            EqualityComparer<TObject>.Default.Equals(TBicategory.OneSource(second), TBicategory.OneTarget(first));

        // (g ∘ I) ∘ f reaches g ∘ f by the right unitor of g, or by the associator and then the left unitor of f.
        bool SatisfiesTriangle(TOneMorphism f, TOneMorphism g)
        {
            var identity = TBicategory.OneIdentity(TBicategory.OneTarget(f));
            var around = TBicategory.VerticalCompose(
                TBicategory.HorizontalCompose(TBicategory.TwoIdentity(g), TBicategory.LeftUnitor(f)),
                TBicategory.Associator(f, identity, g));
            var direct = TBicategory.HorizontalCompose(TBicategory.RightUnitor(g), TBicategory.TwoIdentity(f));

            return comparer.Equals(around, direct);
        }
    }
}

/// <summary>A 2-cell in the one-object Z2-cocycle bicategory.</summary>
/// <param name="Source">The source 1-morphism bit.</param>
/// <param name="Target">The target 1-morphism bit.</param>
/// <param name="Parity">The Z2 automorphism parity.</param>
public readonly record struct Z2TwoCell(int Source, int Target, int Parity);

/// <summary>The one-object bicategory with 1-morphisms Z2 and nontrivial associator parity f·g·h.</summary>
public readonly struct Z2CocycleBicategory : IBicategory<OneObject, int, Z2TwoCell>
{
    /// <inheritdoc/>
    public static OneObject OneSource(int morphism) => default;

    /// <inheritdoc/>
    public static OneObject OneTarget(int morphism) => default;

    /// <inheritdoc/>
    public static int OneIdentity(OneObject value) => 0;

    /// <inheritdoc/>
    public static int ComposeOne(int after, int before) => (after + before) & 1;

    /// <inheritdoc/>
    public static int TwoSource(Z2TwoCell cell) => cell.Source;

    /// <inheritdoc/>
    public static int TwoTarget(Z2TwoCell cell) => cell.Target;

    /// <inheritdoc/>
    public static Z2TwoCell TwoIdentity(int morphism) => new(morphism, morphism, 0);

    /// <inheritdoc/>
    public static Z2TwoCell VerticalCompose(Z2TwoCell after, Z2TwoCell before)
    {
        if (after.Source != before.Target)
        {
            throw new ArgumentException("The Z2 2-cells are not vertically composable.");
        }

        return new(before.Source, after.Target, (before.Parity + after.Parity) & 1);
    }

    /// <inheritdoc/>
    public static Z2TwoCell HorizontalCompose(Z2TwoCell left, Z2TwoCell right) =>
        new(
            ComposeOne(left.Source, right.Source),
            ComposeOne(left.Target, right.Target),
            (left.Parity + right.Parity) & 1);

    /// <inheritdoc/>
    public static Z2TwoCell Associator(int f, int g, int h) =>
        new(ComposeOne(ComposeOne(h, g), f), ComposeOne(h, ComposeOne(g, f)), (f * g * h) & 1);

    /// <inheritdoc/>
    public static Z2TwoCell LeftUnitor(int f) => TwoIdentity(f);

    /// <inheritdoc/>
    public static Z2TwoCell RightUnitor(int f) => TwoIdentity(f);
}

/// <summary>A U42 monoidal category viewed as a one-object bicategory.</summary>
/// <typeparam name="TMonoidalCategory">The monoidal category witness.</typeparam>
/// <typeparam name="TObject">The monoidal category's object type (the bicategory's 1-morphisms).</typeparam>
/// <typeparam name="TMorphism">The monoidal category's morphism type (the bicategory's 2-cells).</typeparam>
public readonly struct MonoidalCategoryAsBicategory<TMonoidalCategory, TObject, TMorphism>
    : IBicategory<OneObject, TObject, TMorphism>
    where TMonoidalCategory : struct, IMonoidalCategory<TObject, TMorphism>
{
    /// <inheritdoc/>
    public static OneObject OneSource(TObject morphism) => default;

    /// <inheritdoc/>
    public static OneObject OneTarget(TObject morphism) => default;

    /// <inheritdoc/>
    public static TObject OneIdentity(OneObject value) => TMonoidalCategory.Unit;

    /// <inheritdoc/>
    public static TObject ComposeOne(TObject after, TObject before) =>
        TMonoidalCategory.TensorObject(after, before);

    /// <inheritdoc/>
    public static TObject TwoSource(TMorphism cell) => TMonoidalCategory.Source(cell);

    /// <inheritdoc/>
    public static TObject TwoTarget(TMorphism cell) => TMonoidalCategory.Target(cell);

    /// <inheritdoc/>
    public static TMorphism TwoIdentity(TObject morphism) => TMonoidalCategory.Identity(morphism);

    /// <inheritdoc/>
    public static TMorphism VerticalCompose(TMorphism after, TMorphism before) =>
        TMonoidalCategory.Compose(after, before);

    /// <inheritdoc/>
    public static TMorphism HorizontalCompose(TMorphism left, TMorphism right) =>
        TMonoidalCategory.TensorMorphism(left, right);

    /// <inheritdoc/>
    public static TMorphism Associator(TObject f, TObject g, TObject h) =>
        TMonoidalCategory.Identity(ComposeOne(ComposeOne(h, g), f));

    /// <inheritdoc/>
    public static TMorphism LeftUnitor(TObject f) => TMonoidalCategory.Identity(f);

    /// <inheritdoc/>
    public static TMorphism RightUnitor(TObject f) => TMonoidalCategory.Identity(f);
}

/// <summary>A double category with horizontal and vertical 1-morphisms and square 2-cells.</summary>
/// <typeparam name="TObject">The object type.</typeparam>
/// <typeparam name="THorizontal">The horizontal 1-morphism type.</typeparam>
/// <typeparam name="TVertical">The vertical 1-morphism type.</typeparam>
/// <typeparam name="TCell">The square 2-cell type.</typeparam>
public interface IDoubleCategory<TObject, THorizontal, TVertical, TCell>
{
    /// <summary>The source object of a horizontal 1-morphism.</summary>
    /// <param name="morphism">The horizontal 1-morphism.</param>
    /// <returns>Its source.</returns>
    static abstract TObject HorizontalSource(THorizontal morphism);

    /// <summary>The target object of a horizontal 1-morphism.</summary>
    /// <param name="morphism">The horizontal 1-morphism.</param>
    /// <returns>Its target.</returns>
    static abstract TObject HorizontalTarget(THorizontal morphism);

    /// <summary>The identity horizontal 1-morphism at an object.</summary>
    /// <param name="value">The object.</param>
    /// <returns>The identity horizontal 1-morphism.</returns>
    static abstract THorizontal HorizontalIdentity(TObject value);

    /// <summary>Composes horizontal 1-morphisms.</summary>
    /// <param name="after">The second horizontal 1-morphism.</param>
    /// <param name="before">The first horizontal 1-morphism.</param>
    /// <returns>Their horizontal composite.</returns>
    static abstract THorizontal HorizontalCompose(THorizontal after, THorizontal before);

    /// <summary>The source object of a vertical 1-morphism.</summary>
    /// <param name="morphism">The vertical 1-morphism.</param>
    /// <returns>Its source.</returns>
    static abstract TObject VerticalSource(TVertical morphism);

    /// <summary>The target object of a vertical 1-morphism.</summary>
    /// <param name="morphism">The vertical 1-morphism.</param>
    /// <returns>Its target.</returns>
    static abstract TObject VerticalTarget(TVertical morphism);

    /// <summary>The identity vertical 1-morphism at an object.</summary>
    /// <param name="value">The object.</param>
    /// <returns>The identity vertical 1-morphism.</returns>
    static abstract TVertical VerticalIdentity(TObject value);

    /// <summary>Composes vertical 1-morphisms.</summary>
    /// <param name="after">The second vertical 1-morphism.</param>
    /// <param name="before">The first vertical 1-morphism.</param>
    /// <returns>Their vertical composite.</returns>
    static abstract TVertical VerticalCompose(TVertical after, TVertical before);

    /// <summary>The top horizontal boundary of a 2-cell.</summary>
    /// <param name="cell">The 2-cell.</param>
    /// <returns>The top horizontal morphism.</returns>
    static abstract THorizontal CellTop(TCell cell);

    /// <summary>The bottom horizontal boundary of a 2-cell.</summary>
    /// <param name="cell">The 2-cell.</param>
    /// <returns>The bottom horizontal morphism.</returns>
    static abstract THorizontal CellBottom(TCell cell);

    /// <summary>The left vertical boundary of a 2-cell.</summary>
    /// <param name="cell">The 2-cell.</param>
    /// <returns>The left vertical morphism.</returns>
    static abstract TVertical CellLeft(TCell cell);

    /// <summary>The right vertical boundary of a 2-cell.</summary>
    /// <param name="cell">The 2-cell.</param>
    /// <returns>The right vertical morphism.</returns>
    static abstract TVertical CellRight(TCell cell);

    /// <summary>Composes two horizontally adjacent 2-cells.</summary>
    /// <param name="left">The left 2-cell.</param>
    /// <param name="right">The right 2-cell.</param>
    /// <returns>The horizontal composite square.</returns>
    static abstract TCell HorizontalCellCompose(TCell left, TCell right);

    /// <summary>Composes two vertically adjacent 2-cells.</summary>
    /// <param name="top">The top 2-cell.</param>
    /// <param name="bottom">The bottom 2-cell.</param>
    /// <returns>The vertical composite square.</returns>
    static abstract TCell VerticalCellCompose(TCell top, TCell bottom);
}

/// <summary>A commuting square of finite functions in the square double category of finite sets.</summary>
/// <param name="Top">The top horizontal function.</param>
/// <param name="Bottom">The bottom horizontal function.</param>
/// <param name="Left">The left vertical function.</param>
/// <param name="Right">The right vertical function.</param>
public readonly record struct DoubleSquare(FiniteFunction Top, FiniteFunction Bottom, FiniteFunction Left, FiniteFunction Right);

/// <summary>The double category of finite sets with functions in both directions and commuting squares.</summary>
public readonly struct FiniteFunctionDoubleCategory : IDoubleCategory<int, FiniteFunction, FiniteFunction, DoubleSquare>
{
    /// <inheritdoc/>
    public static int HorizontalSource(FiniteFunction morphism) => morphism.SourceSize;

    /// <inheritdoc/>
    public static int HorizontalTarget(FiniteFunction morphism) => morphism.TargetSize;

    /// <inheritdoc/>
    public static FiniteFunction HorizontalIdentity(int value) => new(value, value, element => element);

    /// <inheritdoc/>
    public static FiniteFunction HorizontalCompose(FiniteFunction after, FiniteFunction before) =>
        FiniteSetCategory.Compose(after, before);

    /// <inheritdoc/>
    public static int VerticalSource(FiniteFunction morphism) => morphism.SourceSize;

    /// <inheritdoc/>
    public static int VerticalTarget(FiniteFunction morphism) => morphism.TargetSize;

    /// <inheritdoc/>
    public static FiniteFunction VerticalIdentity(int value) => new(value, value, element => element);

    /// <inheritdoc/>
    public static FiniteFunction VerticalCompose(FiniteFunction after, FiniteFunction before) =>
        FiniteSetCategory.Compose(after, before);

    /// <inheritdoc/>
    public static FiniteFunction CellTop(DoubleSquare cell) => cell.Top;

    /// <inheritdoc/>
    public static FiniteFunction CellBottom(DoubleSquare cell) => cell.Bottom;

    /// <inheritdoc/>
    public static FiniteFunction CellLeft(DoubleSquare cell) => cell.Left;

    /// <inheritdoc/>
    public static FiniteFunction CellRight(DoubleSquare cell) => cell.Right;

    /// <inheritdoc/>
    public static DoubleSquare HorizontalCellCompose(DoubleSquare left, DoubleSquare right)
    {
        if (!SameFunction(left.Right, right.Left))
        {
            throw new ArgumentException("The squares are not horizontally composable.");
        }

        return new(
            HorizontalCompose(right.Top, left.Top),
            HorizontalCompose(right.Bottom, left.Bottom),
            left.Left,
            right.Right);
    }

    /// <inheritdoc/>
    public static DoubleSquare VerticalCellCompose(DoubleSquare top, DoubleSquare bottom)
    {
        if (!SameFunction(top.Bottom, bottom.Top))
        {
            throw new ArgumentException("The squares are not vertically composable.");
        }

        return new(
            top.Top,
            bottom.Bottom,
            VerticalCompose(bottom.Left, top.Left),
            VerticalCompose(bottom.Right, top.Right));
    }

    /// <summary>Builds and validates a commuting square of finite functions.</summary>
    /// <param name="top">The top horizontal function.</param>
    /// <param name="bottom">The bottom horizontal function.</param>
    /// <param name="left">The left vertical function.</param>
    /// <param name="right">The right vertical function.</param>
    /// <returns>The square.</returns>
    public static DoubleSquare Square(FiniteFunction top, FiniteFunction bottom, FiniteFunction left, FiniteFunction right)
    {
        ArgumentNullException.ThrowIfNull(top);
        ArgumentNullException.ThrowIfNull(bottom);
        ArgumentNullException.ThrowIfNull(left);
        ArgumentNullException.ThrowIfNull(right);

        if (top.SourceSize != left.SourceSize
            || top.TargetSize != right.SourceSize
            || bottom.SourceSize != left.TargetSize
            || bottom.TargetSize != right.TargetSize)
        {
            throw new ArgumentException("The square boundary dimensions do not match.");
        }

        for (var element = 0; element < top.SourceSize; element++)
        {
            if (right.Apply(top.Apply(element)) != bottom.Apply(left.Apply(element)))
            {
                throw new ArgumentException("The square does not commute.");
            }
        }

        return new DoubleSquare(top, bottom, left, right);
    }

    /// <summary>Compares two finite functions pointwise.</summary>
    /// <param name="left">The first function.</param>
    /// <param name="right">The second function.</param>
    /// <returns>True when both functions have the same endpoints and values.</returns>
    public static bool SameFunction(FiniteFunction left, FiniteFunction right) => left.Equals(right);

    /// <summary>Compares two squares by their four boundary functions.</summary>
    /// <param name="left">The first square.</param>
    /// <param name="right">The second square.</param>
    /// <returns>True when all four boundaries agree pointwise.</returns>
    public static bool SameSquare(DoubleSquare left, DoubleSquare right) =>
        SameFunction(left.Top, right.Top)
        && SameFunction(left.Bottom, right.Bottom)
        && SameFunction(left.Left, right.Left)
        && SameFunction(left.Right, right.Right);
}
